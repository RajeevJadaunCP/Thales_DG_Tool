namespace Card_Perso_Data_Processing_Tool
{
    partial class Label_Maker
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
            this.label1 = new System.Windows.Forms.Label();
            this.Ullian_qty = new System.Windows.Forms.TextBox();
            this.process = new System.Windows.Forms.Button();
            this.File_select = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.mca_file = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 187);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 16);
            this.label1.TabIndex = 32;
            this.label1.Text = "Ullian QTY : ";
            // 
            // Ullian_qty
            // 
            this.Ullian_qty.Location = new System.Drawing.Point(167, 181);
            this.Ullian_qty.Name = "Ullian_qty";
            this.Ullian_qty.Size = new System.Drawing.Size(109, 22);
            this.Ullian_qty.TabIndex = 31;
            // 
            // process
            // 
            this.process.Location = new System.Drawing.Point(325, 246);
            this.process.Name = "process";
            this.process.Size = new System.Drawing.Size(75, 23);
            this.process.TabIndex = 28;
            this.process.Text = "Process ";
            this.process.UseVisualStyleBackColor = true;
            this.process.Click += new System.EventHandler(this.process_Click);
            // 
            // File_select
            // 
            this.File_select.Location = new System.Drawing.Point(614, 96);
            this.File_select.Name = "File_select";
            this.File_select.Size = new System.Drawing.Size(75, 23);
            this.File_select.TabIndex = 27;
            this.File_select.Text = "Browse";
            this.File_select.UseVisualStyleBackColor = true;
            this.File_select.Click += new System.EventHandler(this.File_select_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(167, 96);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(400, 22);
            this.textBox1.TabIndex = 26;
            // 
            // mca_file
            // 
            this.mca_file.AutoSize = true;
            this.mca_file.Location = new System.Drawing.Point(56, 96);
            this.mca_file.Name = "mca_file";
            this.mca_file.Size = new System.Drawing.Size(106, 16);
            this.mca_file.TabIndex = 25;
            this.mca_file.Text = "Select MCA file : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(714, 425);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 33;
            this.label2.Text = "Ver : 1.0.0.1";
            // 
            // Label_Maker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Ullian_qty);
            this.Controls.Add(this.process);
            this.Controls.Add(this.File_select);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.mca_file);
            this.Name = "Label_Maker";
            this.Text = "Label_Maker";
            this.Load += new System.EventHandler(this.Label_Maker_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Ullian_qty;
        private System.Windows.Forms.Button process;
        private System.Windows.Forms.Button File_select;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label mca_file;
        private System.Windows.Forms.Label label2;
    }
}