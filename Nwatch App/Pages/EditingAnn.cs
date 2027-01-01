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
    public partial class EditingAnn : Form
    {

        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";

        public string SavedTitle = string.Empty;


        public EditingAnn()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            //Customisation
            panelTitleB.BackColor = Color.FromArgb(45, 45, 48);
            panelTitleT.BackColor = Color.FromArgb(45, 45, 48);

            BackColor = Color.FromArgb(45, 45, 48);

            labelTitle.AutoSize = false;
            labelTitle.ForeColor = Color.White;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelBody.AutoSize = false;
            labelBody.ForeColor = Color.White;
            labelBody.Dock = DockStyle.Fill;
            labelBody.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelBody.TextAlign = ContentAlignment.MiddleCenter;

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
            if (textBoxEditTitle.Text.Trim() == "" | textBoxEditBody.Text.Trim() == "")
            {
                MessageBox.Show("Empty Fields", "Error");
            }
            else
            {
                SqlConnection conn = new SqlConnection(connectionString);
                string query = "INSERT INTO Announcements  (Title, Body, [Date]) VALUES (@title, @body, @date);";
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", textBoxEditTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@body", textBoxEditBody.Text.Trim());
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.ExecuteNonQuery();
                conn.Close();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
