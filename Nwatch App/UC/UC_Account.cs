using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nwatch_App
{
    public partial class UC_Events : UserControl
    {
        private bool isPasswordVisible = false;
        public UC_Events()
        {
            InitializeComponent();

            //Account Info
            labelFNData.Text = LoginPage.UserFN;
            labelLNData.Text = LoginPage.UserLN;
            labelEData.Text = LoginPage.UserEmail;
            labelPData.Text = new string('●', LoginPage.UserPass.Length);

            //Title Cusomisation 
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 70;
            panelTitle.Width = 100;
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            btnShow.BackColor = Color.FromArgb(45, 45, 48);
            btnShow.ForeColor = Color.White;
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnChngPass.BackColor = Color.FromArgb(45, 45, 48);
            btnChngPass.ForeColor = Color.White;
            btnChngPass.FlatStyle = FlatStyle.Flat;
            btnChngPass.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnLogOut.BackColor = Color.FromArgb(45, 45, 48);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            tableAccount.Padding = new Padding(20);

            labelFNData.Font = new Font("Segoe UI", 15, FontStyle.Regular);
            labelFNData.ForeColor = Color.FromArgb(45, 45, 48);
            labelFNData.Dock = DockStyle.Fill;
            labelFNData.TextAlign = ContentAlignment.MiddleLeft;

            labelLNData.Font = new Font("Segoe UI", 15, FontStyle.Regular);
            labelLNData.ForeColor = Color.FromArgb(45, 45, 48);
            labelLNData.Dock = DockStyle.Fill;
            labelLNData.TextAlign = ContentAlignment.MiddleLeft;

            labelEData.Font = new Font("Segoe UI", 15, FontStyle.Regular);
            labelEData.ForeColor = Color.FromArgb(45, 45, 48);
            labelEData.Dock = DockStyle.Fill;
            labelEData.TextAlign = ContentAlignment.MiddleLeft;

            labelPData.Font = new Font("Segoe UI", 15, FontStyle.Regular);
            labelPData.ForeColor = Color.FromArgb(45, 45, 48);
            labelPData.Dock = DockStyle.Fill;
            labelPData.TextAlign = ContentAlignment.MiddleLeft;

            labelFName.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelFName.ForeColor = Color.FromArgb(45, 45, 48);
            labelFName.Dock = DockStyle.Fill;
            labelFName.TextAlign = ContentAlignment.MiddleLeft;

            labelLName.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelLName.ForeColor = Color.FromArgb(45, 45, 48);
            labelLName.Dock = DockStyle.Fill;
            labelLName.TextAlign = ContentAlignment.MiddleLeft;

            labelEmail.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelEmail.ForeColor = Color.FromArgb(45, 45, 48);
            labelEmail.Dock = DockStyle.Fill;
            labelEmail.TextAlign = ContentAlignment.MiddleLeft;

            labelPass.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelPass.ForeColor = Color.FromArgb(45, 45, 48);
            labelPass.Dock = DockStyle.Fill;
            labelPass.TextAlign = ContentAlignment.MiddleLeft;

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                labelPData.Text = LoginPage.UserPass;
                btnShow.Text = "Hide";
            }
            else
            {
                labelPData.Text = new string('●', LoginPage.UserPass.Length);
                btnShow.Text = "Show";
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage.UserEmail = "";
            LoginPage.UserFN = "";
            LoginPage.UserLN = "";
            LoginPage.UserPass = "";

            LoginPage newForm = new LoginPage();
            newForm.Show();

            Form mainForm = this.FindForm();
            if (mainForm != null)
            {
                mainForm.Hide();
            }
        }
    }
}
