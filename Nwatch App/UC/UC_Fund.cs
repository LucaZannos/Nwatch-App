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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Nwatch_App
{
    public partial class UC_Fund : UserControl
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";

        public static int TotalDonated = 0;

        public UC_Fund()
        {
            InitializeComponent();

            //Load info
            LoadDetails();
            LoadAmount();
            LoadDonors();

            //Title Cusomisation 
            BackColor = Color.FromArgb(240, 240, 240);

            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 70;
            panelTitle.Width = 100;

            if (LoginPage.UserRank != "Admin")
            {
                btnEdit.Visible = false;
            }

            panelDescTitle.BackColor = Color.FromArgb(44, 88, 163);
            panelProgress.BackColor = Color.White;
            panelGoalTitle.BackColor = Color.FromArgb(44, 88, 163);
            panelMainBody.BackColor = Color.White;
            panelDonLogTitle.BackColor = Color.FromArgb(44, 88, 163);
            panelDonorLog.BackColor = Color.White;

            labelDescTitle.AutoSize = false;
            labelDescTitle.Dock = DockStyle.Fill;
            labelDescTitle.ForeColor = Color.White;
            labelDescTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelDescTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelGoalTitle.AutoSize = false;
            labelGoalTitle.Dock = DockStyle.Fill;
            labelGoalTitle.ForeColor = Color.White;
            labelGoalTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelGoalTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelDonLog.AutoSize = false;
            labelDonLog.Dock = DockStyle.Fill;
            labelDonLog.ForeColor = Color.White;
            labelDonLog.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelDonLog.TextAlign = ContentAlignment.MiddleCenter;

            labelEndDate.AutoSize = false;
            labelEndDate.Dock = DockStyle.Fill;
            labelEndDate.ForeColor = Color.Gray;
            labelEndDate.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            labelEndDate.TextAlign = ContentAlignment.MiddleCenter;

            labelAmount.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            labelAmount.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void LoadDetails()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT Title, Description, Goal, EndDate FROM DonationDetails WHERE ID = 1;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            if (dt.Rows.Count > 0)
            {
                labelGoalTitle.Text = dt.Rows[0]["Title"].ToString();
                labelDesc.Text = dt.Rows[0]["Description"].ToString();
                PBGoal.Maximum = (int)dt.Rows[0]["goal"];
                labelEndDate.Text = $"Runs Until - {dt.Rows[0]["EndDate"].ToString()}";

            }
        }

        private void LoadDonors()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT DonorFName, DonorLName, DateDonated FROM Donations ORDER BY ID DESC;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            foreach (DataRow row in dt.Rows)
            {
                string fname = row["DonorFName"].ToString();
                string lname = row["DonorLName"].ToString();
                string date = "";

                if (row["DateDonated"] != DBNull.Value)
                {
                    date = "  •  " + Convert.ToDateTime(row["DateDonated"]).ToString("dd MMM yyyy");
                }

                listBoxDonors.Items.Add($"{fname} {lname} donated{date}");
            }
        }

        private void LoadAmount()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT SUM(Amount) FROM Donations";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                TotalDonated = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                TotalDonated = 0;
            }

            if (TotalDonated > 0 && TotalDonated < PBGoal.Maximum)
            {
                panelProgBar.Width = (int)(((double)TotalDonated / PBGoal.Maximum) * panelProgBack.Width);
            }
            else if (TotalDonated == 0)
            {
                panelProgBar.Width = 0;
            }
            else if (TotalDonated > PBGoal.Maximum)
            {
                panelProgBar.Width = 374;
            }

            labelAmount.Text = ($"{TotalDonated}/{PBGoal.Maximum}");
        }

        private void btnDonate_Click(object sender, EventArgs e)
        {
  
            Transaction TransactForm = new Transaction();

            if (TransactForm.ShowDialog() == DialogResult.OK)
            {
                LoadDetails();
                LoadDonors();
                LoadAmount();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditingFund EditForm = new EditingFund();

            if (EditForm.ShowDialog() == DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "TRUNCATE TABLE Donations;";
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                listBoxDonors.Items.Clear();

                LoadDetails();
                LoadDonors();
                LoadAmount();
            }
        }
    }
}
