namespace Nwatch_App
{
    partial class UC_Home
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
            this.panelTitle = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelWelcomeTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.labelwelcomeBody = new System.Windows.Forms.Label();
            this.panelTitle.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.labelTitle);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(1209, 100);
            this.panelTitle.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(582, 45);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(35, 13);
            this.labelTitle.TabIndex = 2;
            this.labelTitle.Text = "Home";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);
            // 
            // labelWelcomeTitle
            // 
            this.labelWelcomeTitle.AutoSize = true;
            this.labelWelcomeTitle.Location = new System.Drawing.Point(484, 27);
            this.labelWelcomeTitle.Name = "labelWelcomeTitle";
            this.labelWelcomeTitle.Size = new System.Drawing.Size(228, 13);
            this.labelWelcomeTitle.TabIndex = 2;
            this.labelWelcomeTitle.Text = "Welcome To Neighborhood Watch Connected";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.labelwelcomeBody);
            this.panelBody.Controls.Add(this.labelWelcomeTitle);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 100);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1209, 1078);
            this.panelBody.TabIndex = 3;
            // 
            // labelwelcomeBody
            // 
            this.labelwelcomeBody.AutoSize = true;
            this.labelwelcomeBody.Location = new System.Drawing.Point(474, 157);
            this.labelwelcomeBody.Name = "labelwelcomeBody";
            this.labelwelcomeBody.Size = new System.Drawing.Size(350, 91);
            this.labelwelcomeBody.TabIndex = 3;
            this.labelwelcomeBody.Text = "Be sure to contact us via our email for any help or message a local admin\r\n\r\n- be" +
    " kind\r\n\r\n-be respectfull\r\n\r\n- dont do drugs";
            // 
            // UC_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTitle);
            this.Name = "UC_Home";
            this.Size = new System.Drawing.Size(1209, 1178);
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelWelcomeTitle;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label labelwelcomeBody;
    }
}
