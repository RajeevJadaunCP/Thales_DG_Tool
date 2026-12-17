namespace Card_Perso_Data_Processing_Tool
{
    partial class Thales_DG_Tool_1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtScriptValue = new System.Windows.Forms.TextBox();
            this.process = new System.Windows.Forms.Button();
            this.script_select = new System.Windows.Forms.Label();
            this.mca_fille_select = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.mca_file = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblPercent = new System.Windows.Forms.Label();
            this.pictureBoxDestination = new System.Windows.Forms.PictureBox();
            this.pictureBoxFile = new System.Windows.Forms.PictureBox();
            this.pictureBoxSource = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCustomerValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDestination)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSource)).BeginInit();
            this.SuspendLayout();
            // 
            // txtScriptValue (Changed from Label to editable TextBox)
            // 
            this.txtScriptValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScriptValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScriptValue.Location = new System.Drawing.Point(203, 281);
            this.txtScriptValue.Name = "txtScriptValue";
            this.txtScriptValue.Size = new System.Drawing.Size(1054, 24);
            this.txtScriptValue.TabIndex = 21;
            // 
            // process
            // 
            this.process.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.process.Location = new System.Drawing.Point(315, 453);
            this.process.Name = "process";
            this.process.Size = new System.Drawing.Size(729, 23);
            this.process.TabIndex = 20;
            this.process.Text = "Process ";
            this.process.UseVisualStyleBackColor = true;
            this.process.Click += new System.EventHandler(this.process_Click);
            // 
            // script_select
            // 
            this.script_select.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.script_select.AutoSize = true;
            this.script_select.Location = new System.Drawing.Point(73, 284);
            this.script_select.Name = "script_select";
            this.script_select.Size = new System.Drawing.Size(90, 16);
            this.script_select.TabIndex = 19;
            this.script_select.Text = "Script name  : ";
            // 
            // mca_fille_select
            // 
            this.mca_fille_select.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mca_fille_select.Location = new System.Drawing.Point(1293, 239);
            this.mca_fille_select.Name = "mca_fille_select";
            this.mca_fille_select.Size = new System.Drawing.Size(75, 23);
            this.mca_fille_select.TabIndex = 18;
            this.mca_fille_select.Text = "Browse";
            this.mca_fille_select.UseVisualStyleBackColor = true;
            this.mca_fille_select.Click += new System.EventHandler(this.mca_fille_select_Click);
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(203, 237);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(1054, 22);
            this.textBox1.TabIndex = 17;
            // 
            // mca_file
            // 
            this.mca_file.AutoSize = true;
            this.mca_file.Location = new System.Drawing.Point(77, 239);
            this.mca_file.Name = "mca_file";
            this.mca_file.Size = new System.Drawing.Size(118, 16);
            this.mca_file.TabIndex = 16;
            this.mca_file.Text = "Select INPUT file : ";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(80, 323);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1177, 23);
            this.progressBar1.TabIndex = 22;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(633, 391);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(48, 16);
            this.lblStatus.TabIndex = 23;
            this.lblStatus.Text = "Ready";
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(1316, 330);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(26, 16);
            this.lblPercent.TabIndex = 24;
            this.lblPercent.Text = "0%";
            // 
            // pictureBoxDestination
            // 
            this.pictureBoxDestination.Image = global::Card_Perso_Data_Processing_Tool.Properties.Resources.folder;
            this.pictureBoxDestination.Location = new System.Drawing.Point(1241, 22);
            this.pictureBoxDestination.Name = "pictureBoxDestination";
            this.pictureBoxDestination.Size = new System.Drawing.Size(146, 114);
            this.pictureBoxDestination.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxDestination.TabIndex = 27;
            this.pictureBoxDestination.TabStop = false;
            // 
            // pictureBoxFile
            // 
            this.pictureBoxFile.Image = global::Card_Perso_Data_Processing_Tool.Properties.Resources.files;
            this.pictureBoxFile.Location = new System.Drawing.Point(158, 49);
            this.pictureBoxFile.Name = "pictureBoxFile";
            this.pictureBoxFile.Size = new System.Drawing.Size(69, 56);
            this.pictureBoxFile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFile.TabIndex = 26;
            this.pictureBoxFile.TabStop = false;
            // 
            // pictureBoxSource
            // 
            this.pictureBoxSource.Image = global::Card_Perso_Data_Processing_Tool.Properties.Resources.pgp;
            this.pictureBoxSource.Location = new System.Drawing.Point(23, 22);
            this.pictureBoxSource.Name = "pictureBoxSource";
            this.pictureBoxSource.Size = new System.Drawing.Size(112, 114);
            this.pictureBoxSource.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxSource.TabIndex = 25;
            this.pictureBoxSource.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(426, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 28;
            this.label1.Text = "Customer : ";
            // 
            // lblCustomerValue
            // 
            this.lblCustomerValue.BackColor = System.Drawing.SystemColors.Control;
            this.lblCustomerValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCustomerValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCustomerValue.Location = new System.Drawing.Point(580, 191);
            this.lblCustomerValue.Name = "lblCustomerValue";
            this.lblCustomerValue.Size = new System.Drawing.Size(348, 24);
            this.lblCustomerValue.TabIndex = 29;
            this.lblCustomerValue.Text = "(select a PGP file)";
            this.lblCustomerValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Thales_DG_Tool_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1454, 524);
            this.Controls.Add(this.lblCustomerValue);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBoxDestination);
            this.Controls.Add(this.pictureBoxFile);
            this.Controls.Add(this.pictureBoxSource);
            this.Controls.Add(this.lblPercent);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.txtScriptValue);
            this.Controls.Add(this.process);
            this.Controls.Add(this.script_select);
            this.Controls.Add(this.mca_fille_select);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.mca_file);
            this.Name = "Thales_DG_Tool_1";
            this.Text = "Thales DG Tool";
            this.Load += new System.EventHandler(this.Thales_DG_Tool_1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDestination)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtScriptValue;
        private System.Windows.Forms.Button process;
        private System.Windows.Forms.Label script_select;
        private System.Windows.Forms.Button mca_fille_select;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label mca_file;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.PictureBox pictureBoxSource;
        private System.Windows.Forms.PictureBox pictureBoxFile;
        private System.Windows.Forms.PictureBox pictureBoxDestination;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCustomerValue;
    }
}