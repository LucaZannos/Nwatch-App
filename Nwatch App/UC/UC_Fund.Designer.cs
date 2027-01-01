namespace Nwatch_App
{
    partial class UC_Fund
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
            this.components = new System.ComponentModel.Container();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.PBGoal = new System.Windows.Forms.ProgressBar();
            this.donatedBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.nwatchDataSet1 = new Nwatch_App.NwatchDataSet1();
            this.panelData = new System.Windows.Forms.Panel();
            this.listBoxDonors = new System.Windows.Forms.ListBox();
            this.nwatchDataSet = new Nwatch_App.NwatchDataSet();
            this.nwatchDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.donatedTableAdapter = new Nwatch_App.NwatchDataSet1TableAdapters.DonatedTableAdapter();
            this.panelDonLogTitle = new System.Windows.Forms.Panel();
            this.labelDonLog = new System.Windows.Forms.Label();
            this.labelEndDate = new System.Windows.Forms.Label();
            this.panelGoalTitle = new System.Windows.Forms.Panel();
            this.labelGoalTitle = new System.Windows.Forms.Label();
            this.labelAmount = new System.Windows.Forms.Label();
            this.btnDonate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.labelDesc = new System.Windows.Forms.Label();
            this.panelProgBack = new System.Windows.Forms.Panel();
            this.panelProgBar = new System.Windows.Forms.Panel();
            this.panelDonorLog = new System.Windows.Forms.Panel();
            this.panelProgress = new System.Windows.Forms.Panel();
            this.panelMainBody = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelDescTitle = new System.Windows.Forms.Label();
            this.panelDescTitle = new System.Windows.Forms.Panel();
            this.panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.donatedBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSet1)).BeginInit();
            this.panelData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSetBindingSource)).BeginInit();
            this.panelDonLogTitle.SuspendLayout();
            this.panelGoalTitle.SuspendLayout();
            this.panelProgBack.SuspendLayout();
            this.panelDonorLog.SuspendLayout();
            this.panelProgress.SuspendLayout();
            this.panelMainBody.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelDescTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(568, 44);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(64, 13);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Fund Raiser";
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.labelTitle);
            this.panelTitle.Controls.Add(this.PBGoal);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(1209, 100);
            this.panelTitle.TabIndex = 1;
            // 
            // PBGoal
            // 
            this.PBGoal.Location = new System.Drawing.Point(978, 44);
            this.PBGoal.MarqueeAnimationSpeed = 0;
            this.PBGoal.Name = "PBGoal";
            this.PBGoal.Size = new System.Drawing.Size(23, 21);
            this.PBGoal.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.PBGoal.TabIndex = 4;
            this.PBGoal.Visible = false;
            // 
            // donatedBindingSource
            // 
            this.donatedBindingSource.DataMember = "Donated";
            this.donatedBindingSource.DataSource = this.nwatchDataSet1;
            // 
            // nwatchDataSet1
            // 
            this.nwatchDataSet1.DataSetName = "NwatchDataSet1";
            this.nwatchDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panelData
            // 
            this.panelData.BackColor = System.Drawing.Color.CadetBlue;
            this.panelData.Controls.Add(this.listBoxDonors);
            this.panelData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelData.Location = new System.Drawing.Point(0, 53);
            this.panelData.Name = "panelData";
            this.panelData.Size = new System.Drawing.Size(406, 166);
            this.panelData.TabIndex = 7;
            // 
            // listBoxDonors
            // 
            this.listBoxDonors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxDonors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxDonors.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.listBoxDonors.FormattingEnabled = true;
            this.listBoxDonors.ItemHeight = 20;
            this.listBoxDonors.Location = new System.Drawing.Point(0, 0);
            this.listBoxDonors.Name = "listBoxDonors";
            this.listBoxDonors.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxDonors.Size = new System.Drawing.Size(406, 166);
            this.listBoxDonors.TabIndex = 2;
            // 
            // nwatchDataSet
            // 
            this.nwatchDataSet.DataSetName = "NwatchDataSet";
            this.nwatchDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // nwatchDataSetBindingSource
            // 
            this.nwatchDataSetBindingSource.DataSource = this.nwatchDataSet;
            this.nwatchDataSetBindingSource.Position = 0;
            // 
            // donatedTableAdapter
            // 
            this.donatedTableAdapter.ClearBeforeFill = true;
            // 
            // panelDonLogTitle
            // 
            this.panelDonLogTitle.Controls.Add(this.labelDonLog);
            this.panelDonLogTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDonLogTitle.Location = new System.Drawing.Point(0, 0);
            this.panelDonLogTitle.Name = "panelDonLogTitle";
            this.panelDonLogTitle.Size = new System.Drawing.Size(406, 56);
            this.panelDonLogTitle.TabIndex = 13;
            // 
            // labelDonLog
            // 
            this.labelDonLog.AutoSize = true;
            this.labelDonLog.Location = new System.Drawing.Point(77, 21);
            this.labelDonLog.Name = "labelDonLog";
            this.labelDonLog.Size = new System.Drawing.Size(71, 13);
            this.labelDonLog.TabIndex = 0;
            this.labelDonLog.Text = "Donation Log";
            // 
            // labelEndDate
            // 
            this.labelEndDate.AutoSize = true;
            this.labelEndDate.Location = new System.Drawing.Point(312, 23);
            this.labelEndDate.Name = "labelEndDate";
            this.labelEndDate.Size = new System.Drawing.Size(65, 13);
            this.labelEndDate.TabIndex = 12;
            this.labelEndDate.Text = "Runs Until - ";
            // 
            // panelGoalTitle
            // 
            this.panelGoalTitle.Controls.Add(this.labelGoalTitle);
            this.panelGoalTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGoalTitle.Location = new System.Drawing.Point(0, 0);
            this.panelGoalTitle.Name = "panelGoalTitle";
            this.panelGoalTitle.Size = new System.Drawing.Size(754, 78);
            this.panelGoalTitle.TabIndex = 11;
            // 
            // labelGoalTitle
            // 
            this.labelGoalTitle.AutoSize = true;
            this.labelGoalTitle.Location = new System.Drawing.Point(331, 32);
            this.labelGoalTitle.Name = "labelGoalTitle";
            this.labelGoalTitle.Size = new System.Drawing.Size(29, 13);
            this.labelGoalTitle.TabIndex = 5;
            this.labelGoalTitle.Text = "Goal";
            // 
            // labelAmount
            // 
            this.labelAmount.AutoSize = true;
            this.labelAmount.Location = new System.Drawing.Point(312, 173);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(72, 13);
            this.labelAmount.TabIndex = 10;
            this.labelAmount.Text = "Amount/Total";
            // 
            // btnDonate
            // 
            this.btnDonate.Location = new System.Drawing.Point(276, 271);
            this.btnDonate.Name = "btnDonate";
            this.btnDonate.Size = new System.Drawing.Size(157, 45);
            this.btnDonate.TabIndex = 3;
            this.btnDonate.Text = "Donate";
            this.btnDonate.UseVisualStyleBackColor = true;
            this.btnDonate.Click += new System.EventHandler(this.btnDonate_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(3, 384);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(138, 65);
            this.btnEdit.TabIndex = 9;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // labelDesc
            // 
            this.labelDesc.AutoSize = true;
            this.labelDesc.Location = new System.Drawing.Point(178, 153);
            this.labelDesc.Name = "labelDesc";
            this.labelDesc.Size = new System.Drawing.Size(32, 13);
            this.labelDesc.TabIndex = 14;
            this.labelDesc.Text = "Desc";
            // 
            // panelProgBack
            // 
            this.panelProgBack.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panelProgBack.Controls.Add(this.panelProgBar);
            this.panelProgBack.Location = new System.Drawing.Point(164, 205);
            this.panelProgBack.Name = "panelProgBack";
            this.panelProgBack.Size = new System.Drawing.Size(380, 51);
            this.panelProgBack.TabIndex = 8;
            // 
            // panelProgBar
            // 
            this.panelProgBar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panelProgBar.Location = new System.Drawing.Point(3, 3);
            this.panelProgBar.MaximumSize = new System.Drawing.Size(374, 45);
            this.panelProgBar.Name = "panelProgBar";
            this.panelProgBar.Size = new System.Drawing.Size(374, 45);
            this.panelProgBar.TabIndex = 0;
            // 
            // panelDonorLog
            // 
            this.panelDonorLog.Controls.Add(this.panelDonLogTitle);
            this.panelDonorLog.Controls.Add(this.panelData);
            this.panelDonorLog.Location = new System.Drawing.Point(791, 419);
            this.panelDonorLog.Name = "panelDonorLog";
            this.panelDonorLog.Size = new System.Drawing.Size(406, 219);
            this.panelDonorLog.TabIndex = 15;
            // 
            // panelProgress
            // 
            this.panelProgress.Controls.Add(this.panelGoalTitle);
            this.panelProgress.Controls.Add(this.panel1);
            this.panelProgress.Controls.Add(this.btnEdit);
            this.panelProgress.Controls.Add(this.panelProgBack);
            this.panelProgress.Controls.Add(this.labelAmount);
            this.panelProgress.Controls.Add(this.btnDonate);
            this.panelProgress.Location = new System.Drawing.Point(18, 124);
            this.panelProgress.Name = "panelProgress";
            this.panelProgress.Size = new System.Drawing.Size(754, 514);
            this.panelProgress.TabIndex = 16;
            // 
            // panelMainBody
            // 
            this.panelMainBody.Controls.Add(this.panelDescTitle);
            this.panelMainBody.Controls.Add(this.labelDesc);
            this.panelMainBody.Location = new System.Drawing.Point(791, 124);
            this.panelMainBody.Name = "panelMainBody";
            this.panelMainBody.Size = new System.Drawing.Size(406, 289);
            this.panelMainBody.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelEndDate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 455);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(754, 59);
            this.panel1.TabIndex = 13;
            // 
            // labelDescTitle
            // 
            this.labelDescTitle.AutoSize = true;
            this.labelDescTitle.Location = new System.Drawing.Point(184, 32);
            this.labelDescTitle.Name = "labelDescTitle";
            this.labelDescTitle.Size = new System.Drawing.Size(35, 13);
            this.labelDescTitle.TabIndex = 15;
            this.labelDescTitle.Text = "About";
            // 
            // panelDescTitle
            // 
            this.panelDescTitle.Controls.Add(this.labelDescTitle);
            this.panelDescTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDescTitle.Location = new System.Drawing.Point(0, 0);
            this.panelDescTitle.Name = "panelDescTitle";
            this.panelDescTitle.Size = new System.Drawing.Size(406, 78);
            this.panelDescTitle.TabIndex = 16;
            // 
            // UC_Fund
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelMainBody);
            this.Controls.Add(this.panelProgress);
            this.Controls.Add(this.panelDonorLog);
            this.Controls.Add(this.panelTitle);
            this.Name = "UC_Fund";
            this.Size = new System.Drawing.Size(1209, 658);
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.donatedBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSet1)).EndInit();
            this.panelData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nwatchDataSetBindingSource)).EndInit();
            this.panelDonLogTitle.ResumeLayout(false);
            this.panelDonLogTitle.PerformLayout();
            this.panelGoalTitle.ResumeLayout(false);
            this.panelGoalTitle.PerformLayout();
            this.panelProgBack.ResumeLayout(false);
            this.panelDonorLog.ResumeLayout(false);
            this.panelProgress.ResumeLayout(false);
            this.panelProgress.PerformLayout();
            this.panelMainBody.ResumeLayout(false);
            this.panelMainBody.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelDescTitle.ResumeLayout(false);
            this.panelDescTitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.ProgressBar PBGoal;
        private System.Windows.Forms.Panel panelData;
        private System.Windows.Forms.BindingSource donatedBindingSource;
        private NwatchDataSet1 nwatchDataSet1;
        private NwatchDataSet nwatchDataSet;
        private System.Windows.Forms.BindingSource nwatchDataSetBindingSource;
        private NwatchDataSet1TableAdapters.DonatedTableAdapter donatedTableAdapter;
        private System.Windows.Forms.Panel panelDonLogTitle;
        private System.Windows.Forms.Label labelDonLog;
        private System.Windows.Forms.ListBox listBoxDonors;
        private System.Windows.Forms.Label labelEndDate;
        private System.Windows.Forms.Panel panelGoalTitle;
        private System.Windows.Forms.Label labelGoalTitle;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.Button btnDonate;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label labelDesc;
        private System.Windows.Forms.Panel panelProgBack;
        private System.Windows.Forms.Panel panelProgBar;
        private System.Windows.Forms.Panel panelDonorLog;
        private System.Windows.Forms.Panel panelProgress;
        private System.Windows.Forms.Panel panelMainBody;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelDescTitle;
        private System.Windows.Forms.Label labelDescTitle;
    }
}
