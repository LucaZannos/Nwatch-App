namespace Nwatch_App
{
    partial class Transaction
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDonate = new System.Windows.Forms.Button();
            this.panelBtns = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.RB50 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.numUD = new System.Windows.Forms.NumericUpDown();
            this.labelR = new System.Windows.Forms.Label();
            this.panelOwn = new System.Windows.Forms.Panel();
            this.panelOwnBody = new System.Windows.Forms.Panel();
            this.panelOwnTitle = new System.Windows.Forms.Panel();
            this.RBOwn = new System.Windows.Forms.RadioButton();
            this.panelPre = new System.Windows.Forms.Panel();
            this.panelPreBody = new System.Windows.Forms.Panel();
            this.RB2000 = new System.Windows.Forms.RadioButton();
            this.RB200 = new System.Windows.Forms.RadioButton();
            this.panelPreTitle = new System.Windows.Forms.Panel();
            this.RBPre = new System.Windows.Forms.RadioButton();
            this.panelBtns.SuspendLayout();
            this.panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD)).BeginInit();
            this.panelOwn.SuspendLayout();
            this.panelOwnBody.SuspendLayout();
            this.panelOwnTitle.SuspendLayout();
            this.panelPre.SuspendLayout();
            this.panelPreBody.SuspendLayout();
            this.panelPreTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(12, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(159, 43);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Cancel";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDonate
            // 
            this.btnDonate.Location = new System.Drawing.Point(629, 8);
            this.btnDonate.Name = "btnDonate";
            this.btnDonate.Size = new System.Drawing.Size(159, 43);
            this.btnDonate.TabIndex = 1;
            this.btnDonate.Text = "Donate";
            this.btnDonate.UseVisualStyleBackColor = true;
            this.btnDonate.Click += new System.EventHandler(this.btnDonate_Click);
            // 
            // panelBtns
            // 
            this.panelBtns.Controls.Add(this.btnClose);
            this.panelBtns.Controls.Add(this.btnDonate);
            this.panelBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBtns.Location = new System.Drawing.Point(0, 387);
            this.panelBtns.Name = "panelBtns";
            this.panelBtns.Size = new System.Drawing.Size(800, 63);
            this.panelBtns.TabIndex = 2;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(369, 35);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(76, 13);
            this.labelTitle.TabIndex = 7;
            this.labelTitle.Text = "Select Amount";
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.labelTitle);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(800, 74);
            this.panelTitle.TabIndex = 8;
            // 
            // RB50
            // 
            this.RB50.AutoSize = true;
            this.RB50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB50.Location = new System.Drawing.Point(20, 54);
            this.RB50.Name = "RB50";
            this.RB50.Size = new System.Drawing.Size(60, 24);
            this.RB50.TabIndex = 9;
            this.RB50.TabStop = true;
            this.RB50.Tag = "50";
            this.RB50.Text = "R50";
            this.RB50.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton2.Location = new System.Drawing.Point(139, 54);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(70, 24);
            this.radioButton2.TabIndex = 10;
            this.radioButton2.TabStop = true;
            this.radioButton2.Tag = "100";
            this.radioButton2.Text = "R100";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton3.Location = new System.Drawing.Point(20, 101);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(70, 24);
            this.radioButton3.TabIndex = 11;
            this.radioButton3.TabStop = true;
            this.radioButton3.Tag = "500";
            this.radioButton3.Text = "R500";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton4.Location = new System.Drawing.Point(139, 102);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(80, 24);
            this.radioButton4.TabIndex = 12;
            this.radioButton4.TabStop = true;
            this.radioButton4.Tag = "1000";
            this.radioButton4.Text = "R1000";
            this.radioButton4.UseVisualStyleBackColor = true;
            // 
            // numUD
            // 
            this.numUD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numUD.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numUD.Location = new System.Drawing.Point(138, 81);
            this.numUD.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numUD.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numUD.Name = "numUD";
            this.numUD.Size = new System.Drawing.Size(120, 26);
            this.numUD.TabIndex = 15;
            this.numUD.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // labelR
            // 
            this.labelR.AutoSize = true;
            this.labelR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelR.Location = new System.Drawing.Point(110, 83);
            this.labelR.Name = "labelR";
            this.labelR.Size = new System.Drawing.Size(22, 20);
            this.labelR.TabIndex = 16;
            this.labelR.Text = "R";
            // 
            // panelOwn
            // 
            this.panelOwn.Controls.Add(this.panelOwnBody);
            this.panelOwn.Controls.Add(this.panelOwnTitle);
            this.panelOwn.Location = new System.Drawing.Point(404, 96);
            this.panelOwn.Name = "panelOwn";
            this.panelOwn.Size = new System.Drawing.Size(384, 276);
            this.panelOwn.TabIndex = 17;
            // 
            // panelOwnBody
            // 
            this.panelOwnBody.Controls.Add(this.numUD);
            this.panelOwnBody.Controls.Add(this.labelR);
            this.panelOwnBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOwnBody.Location = new System.Drawing.Point(0, 52);
            this.panelOwnBody.Name = "panelOwnBody";
            this.panelOwnBody.Size = new System.Drawing.Size(384, 224);
            this.panelOwnBody.TabIndex = 18;
            // 
            // panelOwnTitle
            // 
            this.panelOwnTitle.Controls.Add(this.RBOwn);
            this.panelOwnTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOwnTitle.Location = new System.Drawing.Point(0, 0);
            this.panelOwnTitle.Name = "panelOwnTitle";
            this.panelOwnTitle.Size = new System.Drawing.Size(384, 52);
            this.panelOwnTitle.TabIndex = 17;
            // 
            // RBOwn
            // 
            this.RBOwn.AutoSize = true;
            this.RBOwn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBOwn.Location = new System.Drawing.Point(124, 12);
            this.RBOwn.Name = "RBOwn";
            this.RBOwn.Size = new System.Drawing.Size(119, 24);
            this.RBOwn.TabIndex = 0;
            this.RBOwn.TabStop = true;
            this.RBOwn.Text = "Own Amount";
            this.RBOwn.UseVisualStyleBackColor = true;
            this.RBOwn.CheckedChanged += new System.EventHandler(this.RBOwn_CheckedChanged);
            // 
            // panelPre
            // 
            this.panelPre.Controls.Add(this.panelPreBody);
            this.panelPre.Controls.Add(this.panelPreTitle);
            this.panelPre.Location = new System.Drawing.Point(12, 96);
            this.panelPre.Name = "panelPre";
            this.panelPre.Size = new System.Drawing.Size(386, 275);
            this.panelPre.TabIndex = 18;
            // 
            // panelPreBody
            // 
            this.panelPreBody.Controls.Add(this.RB2000);
            this.panelPreBody.Controls.Add(this.radioButton4);
            this.panelPreBody.Controls.Add(this.radioButton2);
            this.panelPreBody.Controls.Add(this.RB200);
            this.panelPreBody.Controls.Add(this.RB50);
            this.panelPreBody.Controls.Add(this.radioButton3);
            this.panelPreBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPreBody.Location = new System.Drawing.Point(0, 52);
            this.panelPreBody.Name = "panelPreBody";
            this.panelPreBody.Size = new System.Drawing.Size(386, 223);
            this.panelPreBody.TabIndex = 17;
            // 
            // RB2000
            // 
            this.RB2000.AutoSize = true;
            this.RB2000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB2000.Location = new System.Drawing.Point(260, 102);
            this.RB2000.Name = "RB2000";
            this.RB2000.Size = new System.Drawing.Size(80, 24);
            this.RB2000.TabIndex = 16;
            this.RB2000.TabStop = true;
            this.RB2000.Tag = "2000";
            this.RB2000.Text = "R2000";
            this.RB2000.UseVisualStyleBackColor = true;
            // 
            // RB200
            // 
            this.RB200.AutoSize = true;
            this.RB200.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB200.Location = new System.Drawing.Point(260, 54);
            this.RB200.Name = "RB200";
            this.RB200.Size = new System.Drawing.Size(70, 24);
            this.RB200.TabIndex = 15;
            this.RB200.TabStop = true;
            this.RB200.Tag = "200";
            this.RB200.Text = "R200";
            this.RB200.UseVisualStyleBackColor = true;
            // 
            // panelPreTitle
            // 
            this.panelPreTitle.Controls.Add(this.RBPre);
            this.panelPreTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPreTitle.Location = new System.Drawing.Point(0, 0);
            this.panelPreTitle.Name = "panelPreTitle";
            this.panelPreTitle.Size = new System.Drawing.Size(386, 52);
            this.panelPreTitle.TabIndex = 14;
            // 
            // RBPre
            // 
            this.RBPre.AutoSize = true;
            this.RBPre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBPre.Location = new System.Drawing.Point(122, 12);
            this.RBPre.Name = "RBPre";
            this.RBPre.Size = new System.Drawing.Size(133, 24);
            this.RBPre.TabIndex = 1;
            this.RBPre.TabStop = true;
            this.RBPre.Text = "Preset Amount";
            this.RBPre.UseVisualStyleBackColor = true;
            this.RBPre.CheckedChanged += new System.EventHandler(this.RBPre_CheckedChanged);
            // 
            // Transaction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelPre);
            this.Controls.Add(this.panelOwn);
            this.Controls.Add(this.panelTitle);
            this.Controls.Add(this.panelBtns);
            this.Name = "Transaction";
            this.Text = "Transaction";
            this.panelBtns.ResumeLayout(false);
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD)).EndInit();
            this.panelOwn.ResumeLayout(false);
            this.panelOwnBody.ResumeLayout(false);
            this.panelOwnBody.PerformLayout();
            this.panelOwnTitle.ResumeLayout(false);
            this.panelOwnTitle.PerformLayout();
            this.panelPre.ResumeLayout(false);
            this.panelPreBody.ResumeLayout(false);
            this.panelPreBody.PerformLayout();
            this.panelPreTitle.ResumeLayout(false);
            this.panelPreTitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDonate;
        private System.Windows.Forms.Panel panelBtns;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.RadioButton RB50;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.NumericUpDown numUD;
        private System.Windows.Forms.Label labelR;
        private System.Windows.Forms.Panel panelOwn;
        private System.Windows.Forms.Panel panelPre;
        private System.Windows.Forms.Panel panelOwnTitle;
        private System.Windows.Forms.Panel panelPreTitle;
        private System.Windows.Forms.RadioButton RB2000;
        private System.Windows.Forms.RadioButton RB200;
        private System.Windows.Forms.Panel panelPreBody;
        private System.Windows.Forms.Panel panelOwnBody;
        private System.Windows.Forms.RadioButton RBOwn;
        private System.Windows.Forms.RadioButton RBPre;
    }
}