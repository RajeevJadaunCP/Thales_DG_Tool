namespace Card_Perso_Data_Processing_Tool
{
    partial class CONNECTIONSTRING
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
            this.Encryptor = new System.Windows.Forms.Button();
            this.mca_file = new System.Windows.Forms.Label();
            this.Decryptor = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // Encryptor
            // 
            this.Encryptor.Location = new System.Drawing.Point(148, 238);
            this.Encryptor.Name = "Encryptor";
            this.Encryptor.Size = new System.Drawing.Size(75, 23);
            this.Encryptor.TabIndex = 35;
            this.Encryptor.Text = "Encryptor";
            this.Encryptor.UseVisualStyleBackColor = true;
            this.Encryptor.Click += new System.EventHandler(this.Encryptor_Click);
            // 
            // mca_file
            // 
            this.mca_file.AutoSize = true;
            this.mca_file.Location = new System.Drawing.Point(289, 28);
            this.mca_file.Name = "mca_file";
            this.mca_file.Size = new System.Drawing.Size(111, 16);
            this.mca_file.TabIndex = 25;
            this.mca_file.Text = "Connection String";
            // 
            // Decryptor
            // 
            this.Decryptor.Location = new System.Drawing.Point(581, 238);
            this.Decryptor.Name = "Decryptor";
            this.Decryptor.Size = new System.Drawing.Size(75, 23);
            this.Decryptor.TabIndex = 36;
            this.Decryptor.Text = "Decryptor";
            this.Decryptor.UseVisualStyleBackColor = true;
            this.Decryptor.Click += new System.EventHandler(this.Decryptor_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(12, 70);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(729, 134);
            this.richTextBox1.TabIndex = 37;
            this.richTextBox1.Text = "";
            // 
            // richTextBox2
            // 
            this.richTextBox2.Location = new System.Drawing.Point(12, 275);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.Size = new System.Drawing.Size(729, 163);
            this.richTextBox2.TabIndex = 38;
            this.richTextBox2.Text = "";
            // 
            // CONNECTIONSTRING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.richTextBox2);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.Decryptor);
            this.Controls.Add(this.Encryptor);
            this.Controls.Add(this.mca_file);
            this.Name = "CONNECTIONSTRING";
            this.Text = "CONNECTIONSTRING";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Encryptor;
        private System.Windows.Forms.Label mca_file;
        private System.Windows.Forms.Button Decryptor;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.RichTextBox richTextBox2;
    }
}