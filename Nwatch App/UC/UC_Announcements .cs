using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Nwatch_App
{
    public partial class UC_Anounce : UserControl
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";

        public UC_Anounce()
        {
            InitializeComponent();

            //Customisation
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 70;
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            
            if (LoginPage.UserRank != "Admin")
            {
                BtnEdit.Visible = false;
            }

            LoadAnnouncements();
        }

        private void LoadAnnouncements()
        {
            flowPanelAnnouncements.Controls.Clear();
            flowPanelAnnouncements.HorizontalScroll.Maximum = 0;
            flowPanelAnnouncements.AutoScroll = false;
            flowPanelAnnouncements.VerticalScroll.Visible = false;
            flowPanelAnnouncements.AutoScroll = true;

            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT Title, Body, [Date] FROM Announcements ORDER BY ID ASC;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            Panel lastCard = null;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];

                Panel card = new Panel();
                card.Width = flowPanelAnnouncements.ClientSize.Width - 35;
                card.AutoSize = true;
                card.BackColor = Color.White;
                card.Padding = new Padding(12);
                card.Margin = new Padding(5, 5, 5, 5);

                int contentWidth = card.Width - 24;

                Label lblTitle = new Label();
                lblTitle.Text = row["Title"].ToString();
                lblTitle.Font = new Font("Segoe UI", 25, FontStyle.Bold);
                lblTitle.AutoSize = true;
                lblTitle.MinimumSize = new Size(contentWidth, 0);
                lblTitle.MaximumSize = new Size(contentWidth, 0);
                lblTitle.TextAlign = ContentAlignment.TopCenter;
                lblTitle.Location = new Point(12, 10);
                card.Controls.Add(lblTitle);

                Label lblDate = new Label();
                if (row["Date"] != DBNull.Value)
                {
                    lblDate.Text = Convert.ToDateTime(row["Date"]).ToString("dd MMM yyyy HH:mm");
                }
                lblDate.Font = new Font("Segoe UI", 10, FontStyle.Italic);
                lblDate.ForeColor = Color.Gray;
                lblDate.AutoSize = true;
                lblDate.MinimumSize = new Size(contentWidth, 0);
                lblDate.MaximumSize = new Size(contentWidth, 0);
                lblDate.TextAlign = ContentAlignment.TopCenter;
                lblDate.Location = new Point(12, lblTitle.Bottom + 4);
                card.Controls.Add(lblDate);

                Label lblBody = new Label();
                lblBody.Text = row["Body"].ToString();
                lblBody.Font = new Font("Segoe UI", 15, FontStyle.Regular);
                lblBody.AutoSize = true;
                lblBody.MinimumSize = new Size(contentWidth, 0);
                lblBody.MaximumSize = new Size(contentWidth, 0);
                lblBody.TextAlign = ContentAlignment.TopCenter;
                lblBody.Location = new Point(12, lblDate.Bottom + 10);
                card.Controls.Add(lblBody);

                flowPanelAnnouncements.Controls.Add(card);
                lastCard = card;

                if (i < dt.Rows.Count - 1)
                {
                    Panel divider = new Panel();
                    divider.Height = 1;
                    divider.Width = card.Width - 40;
                    divider.BackColor = Color.FromArgb(215, 215, 215);
                    divider.Margin = new Padding(25, 8, 25, 8);

                    flowPanelAnnouncements.Controls.Add(divider);
                }
            }

            if (lastCard != null)
            {
                flowPanelAnnouncements.ScrollControlIntoView(lastCard);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            EditingAnn editForm = new EditingAnn();

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadAnnouncements();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
