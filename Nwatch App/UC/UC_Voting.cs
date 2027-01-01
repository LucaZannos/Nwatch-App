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
    public partial class UC_Voting : UserControl
    {
        public string connectionString = "Data Source=DESKTOP-JPS6OIO\\SQL;Initial Catalog=Nwatch;Integrated Security=True;";
        public UC_Voting()
        {
            InitializeComponent();

            panelVoteArea.Visible = true;
            panelResultsArea.Visible = false;

            LoadOption();
            CheckifVoted();

            //Title Cusomisation 
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 70;
            panelTitle.Width = 100;
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            if (LoginPage.UserRank != "Admin")
            {
                btnEdit.Visible = false;
            }

            labelQuestion.AutoSize = false;
            labelQuestion.Dock = DockStyle.Fill;
            labelQuestion.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelQuestion.TextAlign = ContentAlignment.MiddleCenter;
            panelQuestion.BackColor = Color.FromArgb(240, 240, 240);

            rbOpt1.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            rbOpt2.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            rbOpt3.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            rbOpt4.Font = new Font("Segoe UI", 15, FontStyle.Bold);

            labelRes1.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelRes1.Dock = DockStyle.Fill;
            labelRes1.TextAlign = ContentAlignment.TopRight;

            labelRes2.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelRes2.Dock = DockStyle.Fill;
            labelRes2.TextAlign = ContentAlignment.TopRight;

            labelRes3.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelRes3.Dock = DockStyle.Fill;
            labelRes3.TextAlign = ContentAlignment.TopRight;

            labelRes4.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            labelRes4.Dock = DockStyle.Fill;
            labelRes4.TextAlign = ContentAlignment.TopRight;

            labelStats1.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelStats2.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelStats3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelStats4.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            panelBack1.BackColor = Color.FromArgb(45, 45, 48);
            panelBack2.BackColor = Color.FromArgb(45, 45, 48);
            panelBack3.BackColor = Color.FromArgb(45, 45, 48);
            panelBack4.BackColor = Color.FromArgb(45, 45, 48);

        }

        public void LoadOption()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT * FROM Polls WHERE ID = 1;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            cmd.ExecuteNonQuery();
            da.Fill(dt);

            if (dt != null)
            {
                labelQuestion.Text = dt.Rows[0]["Question"].ToString();
                rbOpt1.Text = dt.Rows[0]["Option1"].ToString();
                rbOpt2.Text = dt.Rows[0]["Option2"].ToString();
                rbOpt3.Text = dt.Rows[0]["Option3"].ToString();
                rbOpt4.Text = dt.Rows[0]["Option4"].ToString();
            }
            else 
            {
                MessageBox.Show("Something went wrong", "Error Loading");
            }
        }

        public void CheckifVoted()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT COUNT(*) FROM PollVotes WHERE UserEmail = @email;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", LoginPage.UserEmail);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            cmd.ExecuteNonQuery();
            da.Fill(dt);

            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                panelVoteArea.Visible = false;
                panelResultsArea.Visible = true;
                btnSubmitVote.Visible = false;
                loadVotes();
            }
        }

        public void loadVotes()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT SelectedOption, COUNT(*) AS VoteCount FROM PollVotes WHERE PollID = 1 GROUP BY SelectedOption;";
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            cmd.ExecuteNonQuery();
            da.Fill(dt);

            int[] counts = new int[5];
            int totalVotes = 0;

            foreach (DataRow row in dt.Rows)
            {
                int opt = Convert.ToInt32(row["SelectedOption"]);
                int count = Convert.ToInt32(row["VoteCount"]);
                if (opt >= 1 && opt <= 4)
                {
                    counts[opt] = count;
                    totalVotes += count;
                }
            }

            UpdateBar(labelRes1, labelStats1, panelBar1, panelBack1, rbOpt1.Text, counts[1], totalVotes);
            UpdateBar(labelRes2, labelStats2, panelBar2, panelBack2, rbOpt2.Text, counts[2], totalVotes);
            UpdateBar(labelRes3, labelStats3, panelBar3, panelBack3, rbOpt3.Text, counts[3], totalVotes);
            UpdateBar(labelRes4, labelStats4, panelBar4, panelBack4, rbOpt4.Text, counts[4], totalVotes);
        }

        private void UpdateBar(Label label1, Label label2, Panel fillBar, Panel backBar, string optionText, int votes, int total)
        {
            double pct = (total > 0) ? ((double)votes / total) : 0;
            label1.Text = $"{optionText}";
            fillBar.Width = (int)(backBar.Width * pct);
            label2.Text = $"{pct * 100:0}% ({votes} votes)";
            if (fillBar.Width > 256)
            {
                fillBar.Width = 256;
            }
        }

        private void btnSubmitVote_Click(object sender, EventArgs e)
        {
            int SelectedOption = 0;

            if (rbOpt1.Checked) SelectedOption = 1;
            else if (rbOpt2.Checked) SelectedOption = 2;
            else if (rbOpt3.Checked) SelectedOption = 3;
            else if (rbOpt4.Checked) SelectedOption = 4;

            if (SelectedOption != 0) 
            {
                SqlConnection conn = new SqlConnection(connectionString);
                string query = "INSERT INTO PollVotes (PollID, UserEmail, SelectedOption) VALUES(1, @email, @selected);";
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", LoginPage.UserEmail.ToString());
                cmd.Parameters.AddWithValue("@selected", SelectedOption);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Vote Submited!", "Success");

                LoadOption();
                CheckifVoted();
            }
            else
            {
                MessageBox.Show("Submission Failed", "Error");
            }
        }
    }
}
