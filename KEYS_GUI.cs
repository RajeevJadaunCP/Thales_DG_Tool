using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Card_Perso_Data_Processing_Tool
{
    public partial class KEYS_GUI : Form
    {
        public KEYS_GUI()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reset();
            string key_type_entered ="";
            if (DES1.Checked)
            {
                key_type_entered = "DES";
            }
            else if (AES.Checked)
            {
                key_type_entered = "AES";
            }
            else if (DES3.Checked)
            {
                key_type_entered = "3DES";
            }
            else if (PSK.Checked)
            {
                key_type_entered = "PSK";
            }

            else
            {
                MessageBox.Show("Please select a key type (DES, AES, 3DES, or PSK).",
                                "Validation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                reset();
                return;
            }


            switch (key_type_entered)
            {
                case "DES":
                    if (!IsValidLength(kc1, 16) ||
                        !IsValidLength(kc2, 16) ||
                        !IsValidLength(kc3, 16))
                    {
                        MessageBox.Show("Length of DES key must be 16 characters.");
                        return;
                    }
                    break;

                case "3DES":
                    if (!IsValidLength(kc1, 32, 48) ||
                        !IsValidLength(kc2, 32, 48) ||
                        !IsValidLength(kc3, 32, 48))
                    {
                        MessageBox.Show("Length of 2DES/3DES key must be 32 or 48 characters.");
                        return;
                    }
                    break;

                case "AES":
                    if (!IsValidLength(kc1, 32) ||
                        !IsValidLength(kc2, 32) ||
                        !IsValidLength(kc3, 32))
                    {
                        MessageBox.Show("Length of AES key must be 32 characters.");
                        return;
                    }
                    break;

                case "PSK":
                    if (!IsValidLength(kc1, 32) ||
                        !IsValidLength(kc2, 32) ||
                        !IsValidLength(kc3, 32))
                    {
                        MessageBox.Show("Length of PSK must be 32 characters.");
                        return;
                    }
                    break;


                    //case "DES":

                    //    if ((!string.IsNullOrWhiteSpace(kc1.Text) && kc1.Text.Trim().Length != 16) ||
                    //        (!string.IsNullOrWhiteSpace(kc2.Text) && kc2.Text.Trim().Length != 16) ||
                    //        (!string.IsNullOrWhiteSpace(kc3.Text) && kc3.Text.Trim().Length != 16))
                    //    {
                    //        MessageBox.Show("Length of DES key must be 16 characters.",
                    //                        "Validation",
                    //                        MessageBoxButtons.OK,
                    //                        MessageBoxIcon.Warning);
                    //        reset();
                    //        return;
                    //    }
                    //    break;

                    //case "3DES":

                    //    if ((!string.IsNullOrWhiteSpace(kc1.Text) &&
                    //         kc1.Text.Trim().Length != 32 &&
                    //         kc1.Text.Trim().Length != 48) ||

                    //        (!string.IsNullOrWhiteSpace(kc2.Text) &&
                    //         kc2.Text.Trim().Length != 32 &&
                    //         kc2.Text.Trim().Length != 48) ||

                    //        (!string.IsNullOrWhiteSpace(kc3.Text) &&
                    //         kc3.Text.Trim().Length != 32 &&
                    //         kc3.Text.Trim().Length != 48))
                    //    {
                    //        MessageBox.Show("Length of 2DES/3DES key must be 32 or 48 characters.",
                    //                        "Validation",
                    //                        MessageBoxButtons.OK,
                    //                        MessageBoxIcon.Warning);
                    //        reset();
                    //        return;
                    //    }
                    //    break;

                    //case "AES":

                    //    if ((!string.IsNullOrWhiteSpace(kc1.Text) && kc1.Text.Trim().Length != 32) ||
                    //        (!string.IsNullOrWhiteSpace(kc2.Text) && kc2.Text.Trim().Length != 32) ||
                    //        (!string.IsNullOrWhiteSpace(kc3.Text) && kc3.Text.Trim().Length != 32))
                    //    {
                    //        MessageBox.Show("Length of AES key must be 32 characters.",
                    //                        "Validation",
                    //                        MessageBoxButtons.OK,
                    //                        MessageBoxIcon.Warning);
                    //        reset();
                    //        return;
                    //    }
                    //    break;
            }


            kc1_kcv.Text = string.IsNullOrWhiteSpace(kc1.Text)? "": CalculateKCV_live(kc1.Text.ToString(), key_type_entered);
            kc2_kcv.Text = string.IsNullOrWhiteSpace(kc2.Text)? "": CalculateKCV_live(kc2.Text.ToString(), key_type_entered);
            kc3_kcv.Text = string.IsNullOrWhiteSpace(kc3.Text)? "": CalculateKCV_live(kc3.Text.ToString(), key_type_entered);


            


            if (kc1.Text.Trim()!= "" && kc2.Text.Trim() != "" && kc3.Text.Trim() != "")
            {
                final_kc.Text = BitConverter.ToString(XORKeys(HexStringToByteArray(kc1.Text), HexStringToByteArray(kc2.Text), HexStringToByteArray(kc3.Text))).Replace("-", "");
                final_kc_kcv.Text = CalculateKCV_live(final_kc.Text.ToString(), key_type_entered);
            }
            else
            {
                final_kc.Text = "";
                final_kc_kcv.Text = "";
               
            }
          
        }
        bool IsValidLength(TextBox txt, params int[] lengths)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                return true; // Skip empty fields

            return lengths.Contains(txt.Text.Trim().Length);
        }
        static byte[] XORKeys(byte[] key1, byte[] key2, byte[] key3)
        {
            byte[] xorResult = new byte[key1.Length];

            for (int i = 0; i < key1.Length; i++)
            {
                xorResult[i] = (byte)(key1[i] ^ key2[i] ^ key3[i]);
            }

            return xorResult;
        }

        public static string CalculateKCV_live(string key_value, string keytype_entered)
        {
            byte[] keyBytes = HexStringToByteArray(key_value);
            // Ensure the key length is either 16 bytes (2 keys) or 24 bytes (3 keys) for Triple DES
            if (keyBytes.Length%8!=0)
            {
                throw new ArgumentException("Key must be 16 or 24 bytes for Triple DES.");
            }


            if (keytype_entered.ToUpper() == "DES"  )
            {// 8-byte block of zeros for KCV calculation
                byte[] key = HexStringToByteArray(key_value);
                byte[] zeroBlock = new byte[8];

                using (DES des = DES.Create())
                {
                    des.Key = key;
                    des.Mode = CipherMode.ECB;
                    des.Padding = PaddingMode.None;

                    using (ICryptoTransform encryptor = des.CreateEncryptor())
                    {
                        byte[] encrypted = encryptor.TransformFinalBlock(
                            zeroBlock, 0, zeroBlock.Length);

                        return BitConverter.ToString(encrypted, 0, 3).Replace("-", "");
                    }
                }
            }
            else if (keytype_entered.ToUpper() == "3DES")
            {
                byte[] key = HexStringToByteArray(key_value);
                byte[] zeroBlock = new byte[8];

                using (TripleDES tdes = TripleDES.Create())
                {
                    tdes.Key = key;
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.None;

                    using (ICryptoTransform encryptor = tdes.CreateEncryptor())
                    {
                        byte[] encrypted = encryptor.TransformFinalBlock(
                            zeroBlock, 0, zeroBlock.Length);

                        return BitConverter.ToString(encrypted, 0, 3)
                                           .Replace("-", "");
                    }
                }
            }
            else if (keytype_entered.ToUpper() == "AES")
            {
                byte[] key = HexStringToByteArray(key_value);
                byte[] zeroBlock = new byte[16];

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.Mode = CipherMode.ECB;
                    aes.Padding = PaddingMode.None;

                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    {
                        byte[] encrypted = encryptor.TransformFinalBlock(
                            zeroBlock, 0, zeroBlock.Length);

                        // First 4 bytes = 8 hex characters
                        return BitConverter.ToString(encrypted, 0, 3)
                            .Replace("-", "");
                    }
                }
            }
            else if (keytype_entered.ToUpper() == "PSK")
            {
                string test = ComputeSha1FromHexInput(key_value);
                // Convert HEX PSK into byte array
                byte[] key = HexStringToByteArray(key_value);

                // Calculate SHA-256 hash
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hash = sha256.ComputeHash(key);

                    // Take first 3 bytes (6 HEX characters)
                    byte[] kcvBytes = new byte[3];
                    Array.Copy(hash, kcvBytes, 3);

                    return BitConverter.ToString(kcvBytes).Replace("-", "").Substring(0, 6);
                }
                
                
            }
            
            return "";
        }

        public void reset()
        {
            final_kc.Text = ""; 
            final_kc_kcv.Text = "";
            kc1_kcv.Text = "";
            kc2_kcv.Text = "";
            kc3_kcv.Text = "";
        }

        public static string ComputeSha1FromHexInput(string hexInput)
        {
            byte[] inputBytes = HexStringToByteArray(hexInput);

            using (System.Security.Cryptography.SHA1 sha1 = System.Security.Cryptography.SHA1.Create())
            {
                byte[] hashBytes = sha1.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").Substring(0, 6).ToUpper().Substring(0, 6); // hex format
            }
        }

        public static byte[] HexStringToByteArray(string hex)
        {
            int length = hex.Length;
            byte[] bytes = new byte[length / 2];

            for (int i = 0; i < length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }

            return bytes;
        }

    }
}
