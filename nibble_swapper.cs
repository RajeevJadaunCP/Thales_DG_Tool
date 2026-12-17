using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Card_Perso_Data_Processing_Tool
{
    public partial class nibble_swapper : Form
    {
        public nibble_swapper()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string data = textBox1.Text;
            textBox2.Text =  nibble_swapped_1(data);
        }

        public string nibble_swapped_1(string s)
        {
            string revs = "";
            if (s.Length > 0)
            {
                if (s.Length % 2 == 0)
                {
                    for (int i = 0; i < s.Length; i = i + 2) //String Reverse  
                    {
                        revs += s[i + 1].ToString();
                        revs += s[i].ToString();
                    }
                }
                else
                {
                    revs = "INVALID";
                }
            }
            else
                revs = "INVALID";

            return revs;
        }
    }
}
