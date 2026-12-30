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
    public partial class LoginPage : Form
    {
        public static string UserEmail = "";
        public static string UserFN = "";
        public static string UserLN = "";
        public static string UserPass = "";
        public static string UserRank = "";
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";
        public LoginPage()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            //Button Styles
            btnLogin.BackColor = Color.FromArgb(45, 45, 48);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnBack.BackColor = Color.FromArgb(45, 45, 48);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnSignUp.BackColor = Color.FromArgb(45, 45, 48);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            //Title Customisation
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 130;
            panelTitle.Width = 100;
            labelLogin.AutoSize = false;
            labelLogin.Dock = DockStyle.Fill;
            labelLogin.ForeColor = Color.White;
            labelLogin.Font = new Font("Segoe UI", 40, FontStyle.Bold);
            labelLogin.TextAlign = ContentAlignment.MiddleCenter;

            labelNoAcc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {
            textBoxEmail.Text = "Email";
            textBoxEmail.ForeColor = Color.LightGray;

            textBoxPassword.Text = "Password";
            textBoxPassword.ForeColor = Color.LightGray;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            WelcomePage Form = new WelcomePage();
            Form.Show();
            this.Hide();
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "Email" && textBoxPassword.Text.Trim() == "Password")
            {
                MessageBox.Show("Empty Fields", "Error");
            }
            else 
            {
                SqlConnection conn = new SqlConnection(connectionString);
                string query = "SELECT * FROM Accounts WHERE Email= @email and Password = @pass;";
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                cmd.Parameters.AddWithValue("@pass", textBoxPassword.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    UserEmail = dt.Rows[0]["Email"].ToString();
                    UserFN = dt.Rows[0]["FirstName"].ToString();
                    UserLN = dt.Rows[0]["LastName"].ToString();
                    UserPass = dt.Rows[0]["Password"].ToString();
                    UserRank = dt.Rows[0]["Rank"].ToString();

                    HomePage newForm2 = new HomePage();
                    newForm2.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login Faild", "Please try again");
                }
            }

        }

        //PlacHolder Text
        private void textBoxEmail_Enter(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "Email")
            {
                textBoxEmail.Text = "";
                textBoxEmail.ForeColor = Color.Black;
            }
        }
        private void textBoxEmail_Leave(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "")
            {
                textBoxEmail.Text = "Email";
                textBoxEmail.ForeColor=Color.LightGray;
            }
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            if (textBoxPassword.Text.Trim() == "Password")
            {
                textBoxPassword.Text = "";
                textBoxPassword.ForeColor = Color.Black;
                textBoxPassword.UseSystemPasswordChar = true;
            }
        }

        private void textBoxPassword_Leave(object sender, EventArgs e)
        {
            if (textBoxPassword.Text.Trim() == "")
            {
                textBoxPassword.UseSystemPasswordChar = false;
                textBoxPassword.Text = "Password";
                textBoxPassword.ForeColor = Color.LightGray;
            }
        }


        //Pressing Enter Clicks Login Button
        private void textBoxEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        private void textBoxPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        private void LoginPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignupPage Form = new SignupPage();
            Form.Show();
            this.Hide();
        }
    }
}
