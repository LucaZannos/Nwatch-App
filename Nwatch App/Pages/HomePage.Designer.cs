namespace Nwatch_App
{
    partial class HomePage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnAnn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnFund = new System.Windows.Forms.Button();
            this.btnVoting = new System.Windows.Forms.Button();
            this.btnEvents = new System.Windows.Forms.Button();
            this.panelDisplay = new System.Windows.Forms.Panel();
            this.panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelNav
            // 
            this.panelNav.BackColor = System.Drawing.Color.DimGray;
            this.panelNav.Controls.Add(this.btnHome);
            this.panelNav.Controls.Add(this.btnAnn);
            this.panelNav.Controls.Add(this.pictureBox1);
            this.panelNav.Controls.Add(this.btnFund);
            this.panelNav.Controls.Add(this.btnVoting);
            this.panelNav.Controls.Add(this.btnEvents);
            this.panelNav.Location = new System.Drawing.Point(0, -1);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(164, 658);
            this.panelNav.TabIndex = 0;
            // 
            // btnHome
            // 
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnHome.Location = new System.Drawing.Point(0, 138);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(164, 104);
            this.btnHome.TabIndex = 5;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnAnn
            // 
            this.btnAnn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAnn.Location = new System.Drawing.Point(0, 242);
            this.btnAnn.Name = "btnAnn";
            this.btnAnn.Size = new System.Drawing.Size(164, 104);
            this.btnAnn.TabIndex = 4;
            this.btnAnn.Text = "Announcements";
            this.btnAnn.UseVisualStyleBackColor = true;
            this.btnAnn.Click += new System.EventHandler(this.btnAnn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImage = global::Nwatch_App.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(164, 132);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnFund
            // 
            this.btnFund.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnFund.Location = new System.Drawing.Point(0, 346);
            this.btnFund.Name = "btnFund";
            this.btnFund.Size = new System.Drawing.Size(164, 104);
            this.btnFund.TabIndex = 2;
            this.btnFund.Text = "Fund Raisers";
            this.btnFund.UseVisualStyleBackColor = true;
            this.btnFund.Click += new System.EventHandler(this.btnFund_Click);
            // 
            // btnVoting
            // 
            this.btnVoting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnVoting.Location = new System.Drawing.Point(0, 450);
            this.btnVoting.Name = "btnVoting";
            this.btnVoting.Size = new System.Drawing.Size(164, 104);
            this.btnVoting.TabIndex = 1;
            this.btnVoting.Text = "Voting";
            this.btnVoting.UseVisualStyleBackColor = true;
            this.btnVoting.Click += new System.EventHandler(this.btnVoting_Click);
            // 
            // btnEvents
            // 
            this.btnEvents.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnEvents.Location = new System.Drawing.Point(0, 554);
            this.btnEvents.Name = "btnEvents";
            this.btnEvents.Size = new System.Drawing.Size(164, 104);
            this.btnEvents.TabIndex = 0;
            this.btnEvents.Text = "Account";
            this.btnEvents.UseVisualStyleBackColor = true;
            this.btnEvents.Click += new System.EventHandler(this.btnEvents_Click);
            // 
            // panelDisplay
            // 
            this.panelDisplay.Location = new System.Drawing.Point(164, -1);
            this.panelDisplay.Name = "panelDisplay";
            this.panelDisplay.Size = new System.Drawing.Size(1209, 658);
            this.panelDisplay.TabIndex = 1;
            // 
            // HomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1373, 657);
            this.Controls.Add(this.panelDisplay);
            this.Controls.Add(this.panelNav);
            this.Name = "HomePage";
            this.Text = "HomePage";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HomePage_FormClosed);
            this.Load += new System.EventHandler(this.HomePage_Load);
            this.panelNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Button btnVoting;
        private System.Windows.Forms.Panel panelDisplay;
        private System.Windows.Forms.Button btnFund;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAnn;
    }
}