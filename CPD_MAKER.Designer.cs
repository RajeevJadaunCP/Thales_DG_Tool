namespace Card_Perso_Data_Processing_Tool
{
    partial class CPD_MAKER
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
            this.process = new System.Windows.Forms.Button();
            this.mca_fille_select = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.mca_file = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // process
            // 
            this.process.Location = new System.Drawing.Point(353, 265);
            this.process.Name = "process";
            this.process.Size = new System.Drawing.Size(75, 23);
            this.process.TabIndex = 17;
            this.process.Text = "Process ";
            this.process.UseVisualStyleBackColor = true;
            this.process.Click += new System.EventHandler(this.process_Click);
            // 
            // mca_fille_select
            // 
            this.mca_fille_select.Location = new System.Drawing.Point(642, 115);
            this.mca_fille_select.Name = "mca_fille_select";
            this.mca_fille_select.Size = new System.Drawing.Size(75, 23);
            this.mca_fille_select.TabIndex = 13;
            this.mca_fille_select.Text = "Browse";
            this.mca_fille_select.UseVisualStyleBackColor = true;
            this.mca_fille_select.Click += new System.EventHandler(this.mca_fille_select_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(195, 115);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(400, 22);
            this.textBox1.TabIndex = 12;
            // 
            // mca_file
            // 
            this.mca_file.AutoSize = true;
            this.mca_file.Location = new System.Drawing.Point(84, 115);
            this.mca_file.Name = "mca_file";
            this.mca_file.Size = new System.Drawing.Size(106, 16);
            this.mca_file.TabIndex = 11;
            this.mca_file.Text = "Select MCA file : ";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(475, 206);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(120, 22);
            this.textBox4.TabIndex = 21;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(321, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 20;
            this.label2.Text = "ICCID";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(222, 203);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(109, 22);
            this.textBox2.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 206);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 16);
            this.label1.TabIndex = 23;
            this.label1.Text = "Start Position : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(366, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 16);
            this.label3.TabIndex = 24;
            this.label3.Text = "ICCID Length";
            // 
            // CPD_MAKER
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.process);
            this.Controls.Add(this.mca_fille_select);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.mca_file);
            this.Name = "CPD_MAKER";
            this.Text = "CPD_MAKER";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button process;
        private System.Windows.Forms.Button mca_fille_select;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label mca_file;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
    }
}