namespace Gui_Tools
{
    partial class Form1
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
            this.mca_file = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.mca_fille_select = new System.Windows.Forms.Button();
            this.script_file_select = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.script_select = new System.Windows.Forms.Label();
            this.process = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // mca_file
            // 
            this.mca_file.AutoSize = true;
            this.mca_file.Location = new System.Drawing.Point(55, 73);
            this.mca_file.Name = "mca_file";
            this.mca_file.Size = new System.Drawing.Size(106, 16);
            this.mca_file.TabIndex = 0;
            this.mca_file.Text = "Select MCA file : ";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(166, 73);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(400, 22);
            this.textBox1.TabIndex = 1;
            // 
            // mca_fille_select
            // 
            this.mca_fille_select.Location = new System.Drawing.Point(613, 73);
            this.mca_fille_select.Name = "mca_fille_select";
            this.mca_fille_select.Size = new System.Drawing.Size(75, 23);
            this.mca_fille_select.TabIndex = 2;
            this.mca_fille_select.Text = "Browse";
            this.mca_fille_select.UseVisualStyleBackColor = true;
            this.mca_fille_select.Click += new System.EventHandler(this.mca_fille_select_Click);
            // 
            // script_file_select
            // 
            this.script_file_select.Location = new System.Drawing.Point(613, 119);
            this.script_file_select.Name = "script_file_select";
            this.script_file_select.Size = new System.Drawing.Size(75, 23);
            this.script_file_select.TabIndex = 5;
            this.script_file_select.Text = "Browse";
            this.script_file_select.UseVisualStyleBackColor = true;
            this.script_file_select.Click += new System.EventHandler(this.script_file_select_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(166, 119);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(400, 22);
            this.textBox2.TabIndex = 4;
            // 
            // script_select
            // 
            this.script_select.AutoSize = true;
            this.script_select.Location = new System.Drawing.Point(55, 119);
            this.script_select.Name = "script_select";
            this.script_select.Size = new System.Drawing.Size(111, 16);
            this.script_select.TabIndex = 3;
            this.script_select.Text = "Select Script file : ";
            // 
            // process
            // 
            this.process.Location = new System.Drawing.Point(326, 270);
            this.process.Name = "process";
            this.process.Size = new System.Drawing.Size(75, 23);
            this.process.TabIndex = 6;
            this.process.Text = "Process ";
            this.process.UseVisualStyleBackColor = true;
            this.process.Click += new System.EventHandler(this.process_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(58, 233);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(630, 22);
            this.textBox3.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(239, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Enter additional header value : ";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(374, 163);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(192, 22);
            this.textBox4.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(281, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Enter Value to be enetered in output filename : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(646, 408);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Ver: 1.0.0.3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.process);
            this.Controls.Add(this.script_file_select);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.script_select);
            this.Controls.Add(this.mca_fille_select);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.mca_file);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label mca_file;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button mca_fille_select;
        private System.Windows.Forms.Button script_file_select;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label script_select;
        private System.Windows.Forms.Button process;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

