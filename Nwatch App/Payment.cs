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
    public partial class Payment : Form
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";
        public Payment()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //Get Account info

            //Custimisation
            BackColor = Color.FromArgb(250, 250, 250);
            panelTitle.BackColor = Color.FromArgb(44, 88, 163);
            panelTitle.Height = 70;
            panelTitle.Width = 100;
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            panelBtns.BackColor = Color.FromArgb(44, 88, 163);
            panelBtns.Height = 123;
            panelBtns.Width = 100;

            int halfHeight = panelBody.Height / 2;

            labelTotal.AutoSize = false;
            labelTotal.Dock = DockStyle.Top;
            labelTotal.Height = halfHeight - 20;
            labelTotal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTotal.TextAlign = ContentAlignment.BottomCenter;

            labelAmount.AutoSize = false;
            labelAmount.Dock = DockStyle.Fill;
            labelAmount.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelAmount.TextAlign = ContentAlignment.TopCenter;


            //Show Transaction Total
            labelAmount.Text = "R" + Transaction.TransactAmount.ToString();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "INSERT INTO Donations(DonorFName, DonorLName, Amount, DateDonated) VALUES (@fname, @lname, @amount, @date);";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@fname", LoginPage.UserFN);
            cmd.Parameters.AddWithValue("@lname", LoginPage.UserLN);
            cmd.Parameters.AddWithValue("@amount", (int)Transaction.TransactAmount);
            cmd.Parameters.AddWithValue("@date", DateTime.Today);

            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Trasaction Successful", "Thank You");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else 
            {
                MessageBox.Show("Something Went Wrong", "Transaction Canceled");
            }

        }
    }
}
