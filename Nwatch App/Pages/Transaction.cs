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
    public partial class Transaction : Form
    {
        public static int TransactAmount = 0;
        private bool FocusOwn = false;
        private bool FocusPre = false;

        public Transaction()
        {
            InitializeComponent();

            TransactAmount = 0;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            panelPreBody.Enabled = false;
            panelOwnBody.Enabled = false;

            // Customisation
            panelOwnBody.BackColor = Color.FromArgb(250, 250, 250);
            panelPreBody.BackColor = Color.FromArgb(250, 250, 250);

            panelTitle.BackColor = Color.FromArgb(44, 88, 163);
            panelTitle.Height = 70;
            panelTitle.Width = 100;

            panelBtns.BackColor = Color.FromArgb(44, 88, 163);
            panelPre.BackColor = Color.FromArgb(255, 255, 255);
            panelOwn.BackColor = Color.FromArgb(255, 255, 255);
            BackColor = Color.FromArgb(240, 250, 255);

            panelPreTitle.Height = 60;
            RBPre.AutoSize = false;
            RBPre.Dock = DockStyle.None;
            RBPre.Size = new Size(220, 45);
            RBPre.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            RBPre.TextAlign = ContentAlignment.MiddleLeft;

            panelOwnTitle.Height = 60;
            RBOwn.AutoSize = false;
            RBOwn.Dock = DockStyle.None;
            RBOwn.Size = new Size(220, 45);
            RBOwn.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            RBOwn.TextAlign = ContentAlignment.MiddleLeft;

            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDonate.Font = new Font("Segoe UI", 10, FontStyle.Bold);


            foreach (Control ctrl in panelPreBody.Controls)
            {
                if (ctrl is RadioButton rb)
                {
                    rb.CheckedChanged += PresetRadio_CheckedChanged;
                }
            }

            numUD.ValueChanged += (s, e) =>
            {
                if (FocusOwn) TransactAmount = (int)numUD.Value;
            };
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RBOwn_CheckedChanged(object sender, EventArgs e)
        {
            if (RBOwn.Checked)
            {
                FocusOwn = true;
                FocusPre = false;
                RBPre.Checked = false;

                UncheckAllPresets();

                panelPreBody.Enabled = false;
                panelOwnBody.Enabled = true;

                TransactAmount = (int)numUD.Value;
                panelPreBody.BackColor = Color.FromArgb(250, 250, 250);
                panelOwnBody.BackColor = Color.FromArgb(255, 255, 255);

                panelOwn.BorderStyle = BorderStyle.FixedSingle;
                panelPre.BorderStyle = BorderStyle.None;
            }
        }

        private void RBPre_CheckedChanged(object sender, EventArgs e)
        {
            if (RBPre.Checked)
            {
                FocusPre = true;
                FocusOwn = false;
                RBOwn.Checked = false;
                TransactAmount = 0;

                panelOwnBody.Enabled = false;
                panelPreBody.Enabled = true;

                panelOwnBody.BackColor = Color.FromArgb(250, 250, 250);
                panelPreBody.BackColor = Color.FromArgb(255, 255, 255);

                panelPre.BorderStyle = BorderStyle.FixedSingle;
                panelOwn.BorderStyle = BorderStyle.None;
            }
        }

        private void PresetRadio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;

            if (rb != null && rb.Checked)
            {
                if (rb.Tag != null && rb.Tag.ToString() != "")
                {
                    TransactAmount = Convert.ToInt32(rb.Tag);
                }
                else
                {
                    string cleanNumber = rb.Text.Replace("R", "").Trim();
                    int.TryParse(cleanNumber, out TransactAmount);
                }
            }
        }

        private void UncheckAllPresets()
        {
            foreach (Control ctrl in panelPreBody.Controls)
            {
                if (ctrl is RadioButton rb)
                {
                    rb.Checked = false;
                }
            }
        }

        private void btnDonate_Click(object sender, EventArgs e)
        {
            if (FocusOwn)
            {
                TransactAmount = (int)numUD.Value;
            }

            if (TransactAmount > 0)
            {
                Payment payForm = new Payment();

                if (payForm.ShowDialog() == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Please input Valid Amount", "Error");
            }
        }
    }
}
