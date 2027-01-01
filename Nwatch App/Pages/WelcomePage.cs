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
    public partial class WelcomePage : Form
    {
        public WelcomePage()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //Button Styles
            btnLogin.BackColor = Color.FromArgb(45, 45, 48);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnSignup.BackColor = Color.FromArgb(45, 45, 48);
            btnSignup.ForeColor = Color.White;
            btnSignup.FlatStyle = FlatStyle.Flat;
            btnSignup.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginPage newForm = new LoginPage();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
            this.Hide();
        }
        private void btnSignup_Click(object sender, EventArgs e)
        {
            SignupPage newForm = new SignupPage();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
            this.Hide();
        }

        private void WelcomePage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
