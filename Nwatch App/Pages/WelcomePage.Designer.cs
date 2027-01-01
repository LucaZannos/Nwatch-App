namespace Nwatch_App
{
    partial class WelcomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WelcomePage));
            this.btnSignup = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pictureNwatch = new System.Windows.Forms.PictureBox();
            this.tableWelcome = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureNwatch)).BeginInit();
            this.tableWelcome.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSignup
            // 
            this.btnSignup.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnSignup.Location = new System.Drawing.Point(285, 391);
            this.btnSignup.Name = "btnSignup";
            this.btnSignup.Size = new System.Drawing.Size(233, 33);
            this.btnSignup.TabIndex = 0;
            this.btnSignup.Text = "Sign Up";
            this.btnSignup.UseVisualStyleBackColor = true;
            this.btnSignup.Click += new System.EventHandler(this.btnSignup_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLogin.Location = new System.Drawing.Point(285, 330);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(233, 33);
            this.btnLogin.TabIndex = 1;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // pictureNwatch
            // 
            this.pictureNwatch.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.pictureNwatch.Image = global::Nwatch_App.Properties.Resources.nwatch;
            this.pictureNwatch.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureNwatch.InitialImage")));
            this.pictureNwatch.Location = new System.Drawing.Point(299, 51);
            this.pictureNwatch.Name = "pictureNwatch";
            this.pictureNwatch.Size = new System.Drawing.Size(204, 225);
            this.pictureNwatch.TabIndex = 2;
            this.pictureNwatch.TabStop = false;
            // 
            // tableWelcome
            // 
            this.tableWelcome.ColumnCount = 3;
            this.tableWelcome.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.3898F));
            this.tableWelcome.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 79.61019F));
            this.tableWelcome.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.tableWelcome.Controls.Add(this.btnSignup, 1, 2);
            this.tableWelcome.Controls.Add(this.btnLogin, 1, 1);
            this.tableWelcome.Controls.Add(this.pictureNwatch, 1, 0);
            this.tableWelcome.Location = new System.Drawing.Point(1, 1);
            this.tableWelcome.Name = "tableWelcome";
            this.tableWelcome.RowCount = 4;
            this.tableWelcome.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 76.22951F));
            this.tableWelcome.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 23.77049F));
            this.tableWelcome.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tableWelcome.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tableWelcome.Size = new System.Drawing.Size(799, 562);
            this.tableWelcome.TabIndex = 3;
            // 
            // WelcomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(800, 563);
            this.Controls.Add(this.tableWelcome);
            this.Name = "WelcomePage";
            this.Text = "Welcome";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.WelcomePage_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.pictureNwatch)).EndInit();
            this.tableWelcome.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSignup;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.PictureBox pictureNwatch;
        private System.Windows.Forms.TableLayoutPanel tableWelcome;
    }
}

