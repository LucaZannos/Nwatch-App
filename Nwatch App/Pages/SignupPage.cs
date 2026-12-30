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
    public partial class SignupPage : Form
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";

        public SignupPage()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //Title Custimisation
            labelSignUp.ForeColor = Color.White;
            labelSignUp.AutoSize = false;
            labelSignUp.Font = new Font("Segoe UI", 40, FontStyle.Bold);
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 130;
            panelTitle.Width = 100;

            //Button Styles
            btnSignUp.BackColor = Color.FromArgb(45, 45, 48);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnLogin.BackColor = Color.FromArgb(45, 45, 48);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnBack.BackColor = Color.FromArgb(45, 45, 48);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);



            //PlaceHolder Text
            textBoxEmail.Text = "Email";
            textBoxEmail.ForeColor = Color.LightGray;

            textBoxFirstName.Text = "First Name";
            textBoxFirstName.ForeColor = Color.LightGray;

            textBoxLastName.Text = "Last Name";
            textBoxLastName.ForeColor = Color.LightGray;

            textBoxNewPass.Text = "Password";
            textBoxNewPass.ForeColor = Color.LightGray;

            textBoxConfirmPass.Text = "Confirm Password";
            textBoxConfirmPass.ForeColor = Color.LightGray;
        }

        //Focus title instead of textbox
        private void SignupPage_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = panelTitle;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "" && textBoxNewPass.Text.Trim() == "" && textBoxConfirmPass.Text.Trim() == "")
            {
                MessageBox.Show("Empty Fields", "Error");
            }
            else 
            {
                if (textBoxEmail.Text.Trim() != "" && textBoxNewPass.Text.Trim() == textBoxConfirmPass.Text.Trim())
                {
                    SqlConnection conn = new SqlConnection(connectionString);
                    string query = "INSERT INTO Accounts (Email, FirstName, LastName, Password, Rank) VALUES (@email,@fname, @lname, @pass, 'User');";
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@email", textBoxEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", textBoxLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", textBoxNewPass.Text.Trim());
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Account succesfully Created!", "Sign Up Succesful");
                        LoginPage newForm2 = new LoginPage();
                        newForm2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Please try again", "Sign Up Failed");
                    }
                }
                else
                {
                    MessageBox.Show("Please Fill All Fields", "Error");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            WelcomePage newForm = new WelcomePage();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            WelcomePage newForm = new WelcomePage();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
            this.Hide();
        }


        //Placeholder Text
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
                textBoxEmail.ForeColor = Color.LightGray;
            }
        }

        private void textBoxFirstName_Enter(object sender, EventArgs e)
        {
            if (textBoxFirstName.Text.Trim() == "First Name")
            {
                textBoxFirstName.Text = "";
                textBoxFirstName.ForeColor = Color.Black;
            }
        }

        private void textBoxFirstName_Leave(object sender, EventArgs e)
        {
            if (textBoxFirstName.Text.Trim() == "")
            {
                textBoxFirstName.Text = "First Name";
                textBoxFirstName.ForeColor = Color.LightGray;
            }
        }

        private void textBoxLastName_Enter(object sender, EventArgs e)
        {
            if (textBoxLastName.Text.Trim() == "Last Name")
            {
                textBoxLastName.Text = "";
                textBoxLastName.ForeColor = Color.Black;
            }
        }

        private void textBoxLastName_Leave(object sender, EventArgs e)
        {
            if (textBoxLastName.Text.Trim() == "")
            {
                textBoxLastName.Text = "Last Name";
                textBoxLastName.ForeColor = Color.LightGray;
            }
        }

        private void textBoxNewPass_Enter(object sender, EventArgs e)
        {
            if (textBoxNewPass.Text.Trim() == "Password")
            {
                textBoxNewPass.Text = "";
                textBoxNewPass.ForeColor = Color.Black;
                textBoxNewPass.UseSystemPasswordChar = true;
            }
        }

        private void textBoxNewPass_Leave(object sender, EventArgs e)
        {
            if (textBoxNewPass.Text.Trim() == "")
            {
                textBoxNewPass.UseSystemPasswordChar = false;
                textBoxNewPass.Text = "Password";
                textBoxNewPass.ForeColor = Color.LightGray;
            }
        }

        private void textBoxConfirmPass_Enter(object sender, EventArgs e)
        {
            if (textBoxConfirmPass.Text.Trim() == "Confirm Password")
            {
                textBoxConfirmPass.Text = "";
                textBoxConfirmPass.ForeColor = Color.Black;
                textBoxConfirmPass.UseSystemPasswordChar = true;
            }
        }

        private void textBoxConfirmPass_Leave(object sender, EventArgs e)
        {
            if (textBoxConfirmPass.Text.Trim() == "")
            {
                textBoxConfirmPass.UseSystemPasswordChar = false;
                textBoxConfirmPass.Text = "Confirm Password";
                textBoxConfirmPass.ForeColor = Color.LightGray;
            }
        }


        //Closing app
        private void SignupPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
