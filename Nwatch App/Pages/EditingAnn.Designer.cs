namespace Nwatch_App
{
    partial class EditingAnn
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
            this.btnSave = new System.Windows.Forms.Button();
            this.textBoxEditBody = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.textBoxEditTitle = new System.Windows.Forms.TextBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelBody = new System.Windows.Forms.Label();
            this.panelTitleB = new System.Windows.Forms.Panel();
            this.panelTitleT = new System.Windows.Forms.Panel();
            this.panelTitleB.SuspendLayout();
            this.panelTitleT.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 355);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(113, 53);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // textBoxEditBody
            // 
            this.textBoxEditBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEditBody.Location = new System.Drawing.Point(12, 155);
            this.textBoxEditBody.Multiline = true;
            this.textBoxEditBody.Name = "textBoxEditBody";
            this.textBoxEditBody.Size = new System.Drawing.Size(457, 176);
            this.textBoxEditBody.TabIndex = 4;
            this.textBoxEditBody.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(356, 355);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(113, 53);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // textBoxEditTitle
            // 
            this.textBoxEditTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEditTitle.Location = new System.Drawing.Point(12, 58);
            this.textBoxEditTitle.Multiline = true;
            this.textBoxEditTitle.Name = "textBoxEditTitle";
            this.textBoxEditTitle.Size = new System.Drawing.Size(457, 38);
            this.textBoxEditTitle.TabIndex = 3;
            this.textBoxEditTitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(213, 19);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(27, 13);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Title";
            // 
            // labelBody
            // 
            this.labelBody.AutoSize = true;
            this.labelBody.Location = new System.Drawing.Point(213, 18);
            this.labelBody.Name = "labelBody";
            this.labelBody.Size = new System.Drawing.Size(31, 13);
            this.labelBody.TabIndex = 0;
            this.labelBody.Text = "Body";
            // 
            // panelTitleB
            // 
            this.panelTitleB.Controls.Add(this.labelBody);
            this.panelTitleB.Location = new System.Drawing.Point(12, 102);
            this.panelTitleB.Name = "panelTitleB";
            this.panelTitleB.Size = new System.Drawing.Size(457, 47);
            this.panelTitleB.TabIndex = 6;
            // 
            // panelTitleT
            // 
            this.panelTitleT.Controls.Add(this.labelTitle);
            this.panelTitleT.Location = new System.Drawing.Point(12, 3);
            this.panelTitleT.Name = "panelTitleT";
            this.panelTitleT.Size = new System.Drawing.Size(457, 49);
            this.panelTitleT.TabIndex = 7;
            // 
            // EditingAnn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(481, 420);
            this.Controls.Add(this.panelTitleT);
            this.Controls.Add(this.panelTitleB);
            this.Controls.Add(this.textBoxEditTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.textBoxEditBody);
            this.Controls.Add(this.btnSave);
            this.Name = "EditingAnn";
            this.Text = "Editing";
            this.panelTitleB.ResumeLayout(false);
            this.panelTitleB.PerformLayout();
            this.panelTitleT.ResumeLayout(false);
            this.panelTitleT.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox textBoxEditBody;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox textBoxEditTitle;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelBody;
        private System.Windows.Forms.Panel panelTitleB;
        private System.Windows.Forms.Panel panelTitleT;
    }
}