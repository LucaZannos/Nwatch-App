namespace Nwatch_App
{
    partial class UC_Events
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.labelFName = new System.Windows.Forms.Label();
            this.labelLName = new System.Windows.Forms.Label();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.labelPass = new System.Windows.Forms.Label();
            this.btnChngPass = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.labelFNData = new System.Windows.Forms.Label();
            this.labelLNData = new System.Windows.Forms.Label();
            this.labelPData = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelEData = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableAccount = new System.Windows.Forms.TableLayoutPanel();
            this.panelTitle.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableAccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(555, 48);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(47, 13);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Account";
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.labelTitle);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(1209, 100);
            this.panelTitle.TabIndex = 1;
            // 
            // labelFName
            // 
            this.labelFName.AutoSize = true;
            this.labelFName.Location = new System.Drawing.Point(110, 0);
            this.labelFName.Name = "labelFName";
            this.labelFName.Size = new System.Drawing.Size(54, 13);
            this.labelFName.TabIndex = 2;
            this.labelFName.Text = "FirstName";
            // 
            // labelLName
            // 
            this.labelLName.AutoSize = true;
            this.labelLName.Location = new System.Drawing.Point(110, 71);
            this.labelLName.Name = "labelLName";
            this.labelLName.Size = new System.Drawing.Size(55, 13);
            this.labelLName.TabIndex = 3;
            this.labelLName.Text = "LastName";
            // 
            // btnLogOut
            // 
            this.btnLogOut.Location = new System.Drawing.Point(624, 542);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(151, 63);
            this.btnLogOut.TabIndex = 4;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Location = new System.Drawing.Point(110, 213);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(53, 13);
            this.labelPass.TabIndex = 5;
            this.labelPass.Text = "Password";
            // 
            // btnChngPass
            // 
            this.btnChngPass.Location = new System.Drawing.Point(435, 542);
            this.btnChngPass.Name = "btnChngPass";
            this.btnChngPass.Size = new System.Drawing.Size(151, 63);
            this.btnChngPass.TabIndex = 6;
            this.btnChngPass.Text = "Change Password";
            this.btnChngPass.UseVisualStyleBackColor = true;
            // 
            // btnShow
            // 
            this.btnShow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnShow.Location = new System.Drawing.Point(3, 239);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(101, 42);
            this.btnShow.TabIndex = 7;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // labelFNData
            // 
            this.labelFNData.AutoSize = true;
            this.labelFNData.Location = new System.Drawing.Point(257, 0);
            this.labelFNData.Name = "labelFNData";
            this.labelFNData.Size = new System.Drawing.Size(44, 13);
            this.labelFNData.TabIndex = 8;
            this.labelFNData.Text = "FNData";
            // 
            // labelLNData
            // 
            this.labelLNData.AutoSize = true;
            this.labelLNData.Location = new System.Drawing.Point(257, 71);
            this.labelLNData.Name = "labelLNData";
            this.labelLNData.Size = new System.Drawing.Size(44, 13);
            this.labelLNData.TabIndex = 9;
            this.labelLNData.Text = "LNData";
            // 
            // labelPData
            // 
            this.labelPData.AutoSize = true;
            this.labelPData.Location = new System.Drawing.Point(257, 213);
            this.labelPData.Name = "labelPData";
            this.labelPData.Size = new System.Drawing.Size(37, 13);
            this.labelPData.TabIndex = 10;
            this.labelPData.Text = "PData";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(110, 142);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(32, 13);
            this.labelEmail.TabIndex = 11;
            this.labelEmail.Text = "Email";
            // 
            // labelEData
            // 
            this.labelEData.AutoSize = true;
            this.labelEData.Location = new System.Drawing.Point(257, 142);
            this.labelEData.Name = "labelEData";
            this.labelEData.Size = new System.Drawing.Size(37, 13);
            this.labelEData.TabIndex = 12;
            this.labelEData.Text = "EData";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableAccount);
            this.panel1.Location = new System.Drawing.Point(331, 122);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(580, 284);
            this.panel1.TabIndex = 13;
            // 
            // tableAccount
            // 
            this.tableAccount.ColumnCount = 3;
            this.tableAccount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.12598F));
            this.tableAccount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57.87402F));
            this.tableAccount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 325F));
            this.tableAccount.Controls.Add(this.labelFNData, 2, 0);
            this.tableAccount.Controls.Add(this.btnShow, 0, 3);
            this.tableAccount.Controls.Add(this.labelLNData, 2, 1);
            this.tableAccount.Controls.Add(this.labelEData, 2, 2);
            this.tableAccount.Controls.Add(this.labelPData, 2, 3);
            this.tableAccount.Controls.Add(this.labelPass, 1, 3);
            this.tableAccount.Controls.Add(this.labelEmail, 1, 2);
            this.tableAccount.Controls.Add(this.labelLName, 1, 1);
            this.tableAccount.Controls.Add(this.labelFName, 1, 0);
            this.tableAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAccount.Location = new System.Drawing.Point(0, 0);
            this.tableAccount.Name = "tableAccount";
            this.tableAccount.RowCount = 4;
            this.tableAccount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableAccount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableAccount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableAccount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableAccount.Size = new System.Drawing.Size(580, 284);
            this.tableAccount.TabIndex = 0;
            // 
            // UC_Events
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnChngPass);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.panelTitle);
            this.Name = "UC_Events";
            this.Size = new System.Drawing.Size(1209, 658);
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tableAccount.ResumeLayout(false);
            this.tableAccount.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label labelFName;
        private System.Windows.Forms.Label labelLName;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.Button btnChngPass;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label labelFNData;
        private System.Windows.Forms.Label labelLNData;
        private System.Windows.Forms.Label labelPData;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelEData;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableAccount;
    }
}
