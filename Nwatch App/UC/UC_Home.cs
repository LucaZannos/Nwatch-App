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
    public partial class UC_Home : UserControl
    {
        public UC_Home()
        {
            InitializeComponent();

            //Title Cusomisation 
            panelTitle.BackColor = Color.FromArgb(45, 45, 48);
            panelTitle.Height = 70;
            panelTitle.Width = 100;
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelWelcomeTitle.Dock = DockStyle.Fill;
            labelWelcomeTitle.Font = new Font("Segoe UI", 20, FontStyle.Underline);
            labelWelcomeTitle.AutoSize = false;
            labelWelcomeTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelwelcomeBody.Dock = DockStyle.Fill;
            labelwelcomeBody.Font = new Font("Segoe UI", 20, FontStyle.Regular);
            labelwelcomeBody.AutoSize = false;
            labelwelcomeBody.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
