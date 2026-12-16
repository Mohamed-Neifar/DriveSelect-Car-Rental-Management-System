using System.Data;
using BusinessLayer;

namespace CarRental.Booking;

public partial class frmAddBooking : Form
{
        private DataTable _dtCustomers;
        private DataTable _dtVehicles;
        private decimal _rentalPricePerDay = 0m;
        private decimal _totalCost = 0m;
        private int _rentalDays = 0;

        public frmAddBooking()
        {
            InitializeComponent();
        }

        private void frmAddBooking_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadAvailableVehicles();
            SetDefaultDates();
            SetupEventHandlers();
            CalculateRentalSummary();
        }

        private void SetupEventHandlers()
        {
            dtpStartDate.ValueChanged += (s, ev) => CalculateRentalSummary();
            dtpEndDate.ValueChanged += (s, ev) => CalculateRentalSummary();
            cboVehicle.SelectedIndexChanged += (s, ev) => CalculateRentalSummary();
        }

        private void SetDefaultDates()
        {
            dtpStartDate.Value = DateTime.Now.Date;

            dtpEndDate.Value = DateTime.Now.Date.AddDays(1);
        }

        private void LoadCustomers()
        {
            try
            {
                _dtCustomers = clsCustomer.ListCustomers();
                cboCustomer.DataSource = _dtCustomers;
                cboCustomer.DisplayMember = "Name";
                cboCustomer.ValueMember = "CustomerID";

                if (_dtCustomers.Rows.Count > 0)
                    cboCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading customers: {ex.Message}",
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAvailableVehicles()
        {
            try
            {
                _dtVehicles = clsVehicle.GetAvailableVehicles();
                cboVehicle.DataSource = _dtVehicles;
                cboVehicle.DisplayMember = "VehicleName";
                cboVehicle.ValueMember = "VehicleID";

                if (_dtVehicles.Rows.Count > 0)
                    cboVehicle.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading available vehicles: {ex.Message}",
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateRentalSummary()
        {
            try
            {
                if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
                {
                    _rentalDays = 0;
                    _rentalPricePerDay = 0m;
                    _totalCost = 0m;
                    lblRentalDaysValue.Text = "0";
                    lblTotalCostValue.Text = $"{_totalCost:N2} €";
                    return;
                }

                int rentalDays = (dtpEndDate.Value.Date - dtpStartDate.Value.Date).Days;
                if (rentalDays <= 0) rentalDays = 1;

                _rentalDays = rentalDays;
                _rentalPricePerDay = GetVehiclePricePerDay();
                _totalCost = _rentalDays * _rentalPricePerDay;

                lblRentalDaysValue.Text = _rentalDays.ToString();
                lblTotalCostValue.Text = $"{_totalCost:N2} €";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error calculating rental summary: {ex.Message}");
                _rentalDays = 0;
                _rentalPricePerDay = 0m;
                _totalCost = 0m;
                lblRentalDaysValue.Text = "0";
                lblTotalCostValue.Text = $"{_totalCost:N2} €";
            }
        }

        private decimal GetVehiclePricePerDay()
        {
            if (cboVehicle.SelectedValue == null || cboVehicle.SelectedIndex == -1)
            {
                _rentalPricePerDay = 0m;
                return 0m;
            }

            try
            {
                int vehicleID = Convert.ToInt32(cboVehicle.SelectedValue);
                _rentalPricePerDay = clsVehicle.GetPrice(vehicleID);
                return _rentalPricePerDay;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting vehicle price: {ex.Message}");
                _rentalPricePerDay = 0m;
                return 0m;
            }
        }

        private bool ValidateForm()
        {
            if (cboCustomer.SelectedValue == null || cboCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a customer for this booking.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCustomer.Focus();
                return false;
            }

            if (cboVehicle.SelectedValue == null || cboVehicle.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a vehicle for this booking.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVehicle.Focus();
                return false;
            }

            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show("The end date must be after the start date.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpEndDate.Focus();
                return false;
            }

            if (dtpStartDate.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("The start date cannot be in the past.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPickupLocation.Text))
            {
                MessageBox.Show("Please enter the pickup location.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPickupLocation.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDropoffLocation.Text))
            {
                MessageBox.Show("Please enter the dropoff location.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDropoffLocation.Focus();
                return false;
            }

            int rentalDays = (dtpEndDate.Value.Date - dtpStartDate.Value.Date).Days;
            if (rentalDays <= 0)
            {
                MessageBox.Show("The rental period must be at least 1 day.",
                    "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpEndDate.Focus();
                return false;
            }

            return true;
        }

        private void CreateBooking()
        {
            if (!ValidateForm())
                return;

            try
            {
                CalculateRentalSummary();

                clsBooking booking = new clsBooking();

                booking.CustomerID = Convert.ToInt32(cboCustomer.SelectedValue);
                booking.VehicleID = Convert.ToInt32(cboVehicle.SelectedValue);
                booking.StartMileage = clsVehicle.GetMileage(booking.VehicleID);

                booking.StartDate = dtpStartDate.Value;
                booking.EndDate = dtpEndDate.Value;
                booking.Pickup = txtPickupLocation.Text.Trim();
                booking.Dropoff = txtDropoffLocation.Text.Trim();
                booking.Days = _rentalDays;
                booking.PricePerDay = _rentalPricePerDay;
                booking.Total = _totalCost;
                booking.Notes = txtNotes.Text.Trim();

                if (booking.Save())
                {
                    MessageBox.Show("Booking has been created successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("An error occurred while creating the booking. Please try again.",
                        "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveBooking_Click(object sender, EventArgs e)
        {
            CreateBooking();
        }

        private void btnCancelClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                pnlHeader.ClientRectangle,
                System.Drawing.Color.FromArgb(17, 24, 39),
                System.Drawing.Color.FromArgb(30, 41, 59),
                0F))
            {
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            }

            using (System.Drawing.SolidBrush lineBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(59, 130, 246)))
            {
                e.Graphics.FillRectangle(lineBrush, 0, pnlHeader.Height - 3, pnlHeader.Width, 3);
            }

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(8, 255, 255, 255), 1.5F))
            {
                e.Graphics.DrawEllipse(pen, pnlHeader.Width - 140, -60, 180, 180);
            }
        }
}