using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nwatch_App
{
    public partial class EditingFund : Form
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";

        public EditingFund()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            //Custimisation
            BackColor = Color.FromArgb(45, 45, 48);

            monthCal.MinDate = DateTime.Today;

            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelDesc.AutoSize = false;
            labelDesc.Dock = DockStyle.Fill;
            labelDesc.ForeColor = Color.White;
            labelDesc.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelDesc.TextAlign = ContentAlignment.MiddleCenter;

            labelGoal.AutoSize = false;
            labelGoal.Dock = DockStyle.Fill;
            labelGoal.ForeColor = Color.White;
            labelGoal.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelGoal.TextAlign = ContentAlignment.MiddleCenter;

            labelDate.AutoSize = false;
            labelDate.Dock = DockStyle.Fill;
            labelDate.ForeColor = Color.White;
            labelDate.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelDate.TextAlign = ContentAlignment.MiddleCenter;

            btnClose.BackColor = Color.FromArgb(45, 45, 48);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnSave.BackColor = Color.FromArgb(45, 45, 48);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (textBoxTitle.Text.Trim() == "" || textBoxDesc.Text.Trim() == "" || numUpDown.Value <= 0)
            {
                MessageBox.Show("Empty Fields", "Error");
            }
            else
            {
                SqlConnection conn = new SqlConnection(connectionString);
                string query = "UPDATE DonationDetails SET Title = @title, Description = @desc, Goal = @goal, EndDate = @date WHERE ID = 1;";
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", textBoxTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", textBoxDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@goal", (int)numUpDown.Value);
                cmd.Parameters.AddWithValue("@date", monthCal.SelectionStart.Date);
                cmd.ExecuteNonQuery();
                conn.Close();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
