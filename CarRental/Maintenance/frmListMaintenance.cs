using System.Data;
using BusinessLayer;

namespace CarRental.Maintenance;

public partial class frmListMaintenance : Form
{
private bool _isProcessing = false;

        public frmListMaintenance()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            dgvMaintenanceList.DataSource = clsMaintenance.ListMaintenance();
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            if (dgvMaintenanceList.DataSource != null)
            {
                DataTable dt = (DataTable)dgvMaintenanceList.DataSource;
                tsslRecordCount.Text = $"Pending Maintenance: {dt.Rows.Count}";
                tsslLastUpdated.Text = $"Last Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            }
        }

        private void frmListMaintenance_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNewMaintenance_Click(object sender, EventArgs e)
        {
            new frmMaintenance().ShowDialog();
            LoadData();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            new frmMaintenanceHistory().ShowDialog();
        }

        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMaintenanceList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isProcessing) return;
            if (e.RowIndex < 0) return;

            if (dgvMaintenanceList.Columns[e.ColumnIndex].Name == "IsCompleted")
            {
                int id = Convert.ToInt32(
                    dgvMaintenanceList.Rows[e.RowIndex].Cells["MaintenanceID"].Value);

                object val = dgvMaintenanceList.Rows[e.RowIndex].Cells["IsCompleted"].Value;

                bool isChecked = false;

                if (val != DBNull.Value)
                    isChecked = Convert.ToBoolean(val);

                if (isChecked)
                {
                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to complete this maintenance?\n\n" +
                        "This will mark the maintenance as completed and make the vehicle available again.",
                        "Confirm Completion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (clsMaintenance.Complete(id))
                        {
                            MessageBox.Show("Maintenance Completed and Archived", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.BeginInvoke(new Action(() =>
                            {
                                LoadData();
                            }));
                        }
                        else
                        {
                            MessageBox.Show("Failed to complete maintenance. Please try again.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                            this.BeginInvoke(new Action(() =>
                            {
                                LoadData();
                            }));
                        }
                    }
                    else
                    {
                        _isProcessing = true;
                        this.BeginInvoke(new Action(() =>
                        {
                            LoadData();
                            _isProcessing = false;
                        }));
                    }
                }
            }
        }

        private void dgvMaintenanceList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvMaintenanceList.IsCurrentCellDirty && !_isProcessing)
            {
                dgvMaintenanceList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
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