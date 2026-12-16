using System.ComponentModel;
using System.Data;
using BusinessLayer;

namespace CarRental.Vehicles;

public partial class frmVehicleDetails : Form
{
private int _VehicleID;

        

        public frmVehicleDetails(int vehicleID)
        {
            InitializeComponent();
            _VehicleID = vehicleID;
        }

        private void LoadVehicleData()
        {
            try
            {
                DataTable dt = clsVehicle.GetVehicleDetails(_VehicleID);

                if (dt == null || dt.Rows.Count == 0)
                {
                    if (!this.DesignMode)
                    {
                        MessageBox.Show("Vehicle not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                    return;
                }

                DataRow row = dt.Rows[0];

                lblMakeValue.Text = row["MakeName"]?.ToString() ?? "-";
                lblModelValue.Text = row["ModelName"]?.ToString() ?? "-";
                lblYearValue.Text = row["Year"]?.ToString() ?? "-";
                lblFuelTypeValue.Text = row["FuelTypeName"]?.ToString() ?? "-";
                lblCategoryValue.Text = row["CategoryName"]?.ToString() ?? "-";
                lblLicensePlateValue.Text = row["PlateNumber"]?.ToString() ?? "-";

                if (decimal.TryParse(row["Mileage"]?.ToString(), out decimal mileage))
                    lblMileageValue.Text = mileage.ToString("N0") + " km";
                else
                    lblMileageValue.Text = row["Mileage"]?.ToString() ?? "-";

                if (decimal.TryParse(row["RentalPricePerDay"]?.ToString(), out decimal price))
                    lblDailyPriceValue.Text = price.ToString("C2") + " / day";
                else
                    lblDailyPriceValue.Text = row["RentalPricePerDay"]?.ToString() ?? "-";

                bool isAvailable = row["IsAvailableForRent"] != DBNull.Value && (bool)row["IsAvailableForRent"];
                lblAvailabilityValue.Text = isAvailable ? "✔  Available for Rent" : "✖  Not Available";
                lblAvailabilityValue.ForeColor = isAvailable ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);

                LoadImage(row["ImagePath"]?.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading vehicle data:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadImage(string imagePath)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                {
                    picVehicleImage.Image = null;
                    return;
                }

                using (var tempImage = Image.FromFile(imagePath))
                {
                    picVehicleImage.Image?.Dispose();
                    picVehicleImage.Image = new Bitmap(tempImage);
                }
            }
            catch
            {
                picVehicleImage.Image = null;
            }
        }



        public event Action OnVehicleUpdated;

        private bool _isUpdated = false;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            using (frmAddEditVehicle frm = new frmAddEditVehicle(_VehicleID))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadVehicleData();
                    _isUpdated = true;
                }
            }
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            if (_isUpdated)
                OnVehicleUpdated?.Invoke();

            this.Close();
            

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picVehicleImage.Image?.Dispose();
            base.OnFormClosed(e);
        }

   
        private void frmVehicleDetails_Load_1(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            LoadVehicleData();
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