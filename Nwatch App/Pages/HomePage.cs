using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Nwatch_App
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();

            loadPage(new UC_Home());
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            

            //Cusomisation 
            panelNav.BackColor = Color.White;

            btnHome.BackColor = Color.FromArgb(45, 45, 48);
            btnHome.ForeColor = Color.White;
            btnHome.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnVoting.BackColor = Color.FromArgb(45, 45, 48);
            btnVoting.ForeColor = Color.White;
            btnVoting.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnEvents.BackColor = Color.FromArgb(45, 45, 48);
            btnEvents.ForeColor = Color.White;
            btnEvents.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnFund.BackColor = Color.FromArgb(45, 45, 48);
            btnFund.ForeColor = Color.White;
            btnFund.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnAnn.BackColor = Color.FromArgb(45, 45, 48);
            btnAnn.ForeColor = Color.White;
            btnAnn.Font = new Font("Segoe UI", 12, FontStyle.Bold);

        }

        private void HomePage_Load(object sender, EventArgs e)
        {

        }

        private void loadPage(UserControl page)
        {
            // Clear whatever page is currently showing
            panelDisplay.Controls.Clear();

            // Make the new page fill the entire container panel
            page.Dock = DockStyle.Fill;

            // Add it to the container and bring it to the front
            panelDisplay.Controls.Add(page);
            page.BringToFront();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            loadPage(new UC_Events());
        }

        private void btnAnn_Click(object sender, EventArgs e)
        {
            loadPage(new UC_Anounce());
        }

        private void btnFund_Click(object sender, EventArgs e)
        {
            loadPage(new UC_Fund());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            loadPage(new UC_Home());
        }

        private void btnVoting_Click(object sender, EventArgs e)
        {
            loadPage(new UC_Voting());
        }

        private void HomePage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
