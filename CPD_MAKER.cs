using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Card_Perso_Data_Processing_Tool
{
    public partial class CPD_MAKER : Form
    {

        OpenFileDialog dlg2 = new OpenFileDialog();
        string filePath = "", filePath_sciprt = "", Repalce_header = "", mca_value = "";
        string file_enc = "XCgMNAvzSA3q+OkIEDf+8Q==";
        string dataheader = "CPDv2\r\nERP_DATAGENCENTER_SITE;ERP_DATAGENCENTER_NAME;ERP_PROD_SITE;ERP_PROD_NAME;ERP_WO_ID;ERP_WO_NBR;ERP_DGR_ID;ERP_DGR_DATE;ERP_DGR_TIME;ERP_PART;ERP_PART_TYPE;ERP_PART_DESC;ERP_PART_REV;ERP_SO;ERP_SO_LINE;ERP_SO_REQ_DATE;ERP_SO_PART;ERP_SO_PART_TYPE;ERP_SO_PART_DESC;ERP_SO_PART_REV;ERP_PERSO_APPLI;ERP_PERSO_APPLI_DESC;ERP_GRAPH_APPLI;ERP_GRAPH_APPLI_DESC;ERP_LABEL_APPLI;ERP_LABEL_APPLI_DESC;ERP_CARRIER_APPLI;ERP_CARRIER_APPLI_DESC;ERP_ARTWORK_CODE;ERP_ARTWORK_DESC;ERP_ARTWORK_REV;ERP_ARTWORK_STATUS;ERP_ARTSIM_CODE;ERP_ARTSIM_REV;ERP_ARTSIM_STATUS;ERP_CI_CODE;ERP_CI_REVISION;ERP_CI_STATUS;ERP_PACK_CODE;ERP_PACK_DESC;ERP_PACK_REV;ERP_PACK_STATUS;ERP_RANGE;ERP_SUPITEM;ERP_MKGPROD;ERP_MKGPROD_DESC;ERP_CUSTOMER_PO;ERP_CUSTOMER_NAME;ERP_SHIPTO_CODE;ERP_SHIPTO_NAME;ERP_SHIPTO_AD1;ERP_SHIPTO_AD2;ERP_SHIPTO_AD3;ERP_SHIPTO_CITY;ERP_SHIPTO_ZIP;ERP_SHIPTO_STATE;ERP_SHIPTO_CTRY_CODE;ERP_SHIPTO_CTRY_NAME;ERP_ARTWORK_DESC1;ERP_ARTWORK_DESC2;ERP_CUST_ITEM_CMMT;ERP_CUST_ITEM_DISPLAY;ERP_CUST_ITEM_ECO;ERP_CUST_ITEM_REF;ERP_EXT_PACKAGING_SITE;ERP_HLR;ERP_PT_PART_CEMB;ERP_SHIPTO_CTRY;ERP_SO_BILL;ERP_SO_CR_TERMS;ERP_SO_CUST;ERP_SO_FOB;ERP_SO_FR_TERMS;ERP_SO_REMARKS;ERP_SO_SHIPTO_CTRY;ERP_SOD_CMMT_LABEL1;ERP_SOD_CMMT_LABEL2;ERP_SOD_CMMT_LABEL3;ERP_SOD_CMMT_LABEL4;ERP_SOD_CMMT_LABEL5;ERP_SOD_CMMT_LABEL6;ERP_SOD_CMMT_LABEL7;ERP_SOD_CMMT_OEM_NAME;ERP_SOD_CMMT_OUTPUT_NAME;ERP_SOD_DUE_DATE;ERP_SOD_EXE_DATE;ERP_SOD_LINE;ERP_SOD_NBR;ERP_SOD_PART_DESC1;ERP_SOD_PART_DESC2;ERP_SOD_QTY_ORD;ERP_SOD_QTY_SHIP;ERP_SOD_REQ_DATE;ERP_SOD1_INIT_PONBR;ERP_TAG_CARD_TYPE;ERP_TAG_CPF_NAME;ERP_TAG_CRM_ACCOUNT;ERP_TAG_CUSREF;ERP_TAG_CUST_CTRY;ERP_TAG_CUSTOM_NAME;ERP_TAG_GPF_NAME;ERP_WO_REL_DATE;ERP_WO_RMKS;ERP_WOD_PART_EMB;ERP_DATAGEN_REQ_DATE;ERP_WO_REQ_DATE;ERP_ELEC_PERSO_SPEC;ERP_ELEC_PERSO_SPEC_REVISION;ERP_SO_UNIT_PRICE;ERP_CUST_LABEL_NAME;ERP_CUST_PRODUCT_REF;ERP_SUBCONTRACT_PACK_SITE;ERP_MERGE_DP_SITE;ERP_MERGE_DP_NAME;ERP_MOISTURE_LEVEL;ERP_CI_CUSTOMER_NAME;ERP_DELIVERTO_AD1;ERP_DELIVERTO_AD2;ERP_DELIVERTO_AD3;ERP_DELIVERTO_AD4;ERP_DELIVERTO_CITY;ERP_DELIVERTO_CODE;ERP_DELIVERTO_CTRY_CODE;ERP_DELIVERTO_CTRY_NAME;ERP_DELIVERTO_NAME;ERP_DELIVERTO_STATE;ERP_DELIVERTO_ZIP;ERP_xDGR_ID;ERP_xDGR_DGR_NBR;ERP_xDGR_LAST_DGR_NBR;ERP_ORIGIN_COUNTRY;ERP_SHIPTO_AD4;STARTDATEHOUR;STARTWEEKDAY;INPUTFILE;TRIGRAM;CUSTOMER;BATCH;QUANTITY;PROFILE;GRAPH_REF;PACKAGE_REF;TYPE;SIM_REFERENCE;ARTWORK_REF\r\nIN02;Noida;COLORPLAST;COLORPLAST;XXXX;;TP01.10505625.1.1.356054;2026-02-23;10:41:45.57424;;;;;10505625;1.1;2026-03-02T00:00:00.000+01:00;O1215704;CARD_PAK;CARD_ Vodafone M2M Robust Plastic 105 HC Trio;;S1291227A;GSM_HES_E03.03_D03.04_GTO007_D1537838C_D1577015E_OUT;S1252067;D1512439;;;;;V1195686;LOGO Vi_Commercial_M2M_4FF_Half_IoT;A;Released;U1224503;A;Waiver Released;C1146786;C;Released;A3241915;PACK_SIM STD Half 500_2k_56k naked D1080633;B;Released;;GTO007;;;3200017319;Vodafone;Y1448773;VODAFONE IDEA LIMITED;VIL-KOL-NON NSS-Marketing WH;Mouza: Islampur, J.L. No.: 076, R.S. &amp L.R.;Dag No.: 3400 &amp 3404 Islampur Gram Panchayat, PS: Jagatballavpur;HOWRAH;711401;West Bengal;IN;India;;;;;;M2M Robust 105 Trio Cut 2FF 3FF 4FF SP;;ELEC_ID=05.10 | GRAPH_ID=01.00 | CUSTOMER=VODAFONE IDEA LIMITED(KOLKATA);;;Y1448773;45NET;Y1448773;DDP;;;;;;;;;;;;;;;0;;;;10000;0;;3200017319;;;;;;;;;;;2026-02-23;0001-01-01;D1537838;C;32.95;;107100027;;;;1;Vodafone;VIL-KOL-NON NSS-Marketing WH;Mouza: Islampur, J.L. No.: 076, R.S. &amp L.R.;Dag No.: 3400 &amp 3404 Islampur Gram Panchayat, PS: Jagatballavpur;;HOWRAH;Y1448773;IN;India;VODAFONE IDEA LIMITED;West Bengal;711401;999999999;1;1;INDIA;;2026.02.23 15:22:07;1;HESH1371.INP;HES;Hutchison Essar South LTD;H1371;10000;03.03;22.92;01.00;M2M ROBUST PLASTI;;\r\nNUMCARD;MAXCARD;DATAFILE;ICCID;IMSI;MSISDN;EID";

        public CPD_MAKER()
        {
            InitializeComponent();
        }

        private void mca_fille_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select file";
            fdlg.InitialDirectory = @"C:\";
            fdlg.Filter = "Haes Files( *.Haes)|*.Haes";
            fdlg.FilterIndex = 1;
            fdlg.RestoreDirectory = true;

            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fdlg.FileName;
            }
        }
        public static string AESDecrypt_file(string fileName, string password)
        {
            //foreach (string inputFile in inputFiles)
            //{




            string encryptionKey = password;
            string lastValue = fileName.Split('_').Last();
            using (Aes aesAlg = Aes.Create())
            {


                aesAlg.Padding = PaddingMode.PKCS7;
                aesAlg.Key = Encoding.UTF8.GetBytes(encryptionKey);
                using (FileStream fsInput = new FileStream(fileName, FileMode.Open))
                {
                    // Read the IV from the beginning of the encrypted file
                    byte[] iv = new byte[16]; // IV is 16 bytes for AES
                    fsInput.Read(iv, 0, iv.Length);
                    aesAlg.IV = iv;
                    using (CryptoStream csDecrypt = new CryptoStream(fsInput, aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Read))
                    using (FileStream fsOutput = new FileStream(fileName.Replace("_" + lastValue, "." + lastValue.Substring(0, lastValue.Length - 4)), FileMode.Create))
                    {
                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        while ((bytesRead = csDecrypt.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fsOutput.Write(buffer, 0, bytesRead);
                        }

                        //File.Delete(fileName);
                        return fsOutput.Name;
                    }
                }
            }


        }

        private void process_Click(object sender, EventArgs e)
        {
            string encryptionKey = "XCgMNAvzSA3q+OkIEDf+8Q==";

            string filePath = textBox1.Text; // Get the file path from the textbox

            string folderPath = Path.GetDirectoryName(filePath); // Extract folder path from file path

            if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
            {
                string[] fileNames = Directory.GetFiles(folderPath, "*.haes"); // Get file names with ".mca" extension in the folder

                if (fileNames.Length > 0)
                {
                    try
                    {
                        string allFiles = string.Join(Environment.NewLine, fileNames); // Concatenate all file names with new lines

                        // Display all file names in a message box
                        //MessageBox.Show(allFiles, "File Names in Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        string dec_filename = "";
                        foreach (string fileName in fileNames)
                        {
                            try
                            {
                                string lastValue = fileName.Split('_').Last();
                                dec_filename = fileName.Replace("_" + lastValue, "." + lastValue.Substring(0, lastValue.Length - 5));
                                using (Aes aesAlg = Aes.Create())
                                {


                                    aesAlg.Padding = PaddingMode.PKCS7;
                                    aesAlg.Key = Encoding.UTF8.GetBytes(encryptionKey);
                                    using (FileStream fsInput = new FileStream(fileName, FileMode.Open))
                                    {
                                        // Read the IV from the beginning of the encrypted file
                                        byte[] iv = new byte[16]; // IV is 16 bytes for AES
                                        fsInput.Read(iv, 0, iv.Length);
                                        aesAlg.IV = iv;
                                        using (CryptoStream csDecrypt = new CryptoStream(fsInput, aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Read))

                                        using (FileStream fsOutput = new FileStream(fileName.Replace("_" + lastValue, "." + lastValue.Substring(0, lastValue.Length - 4)), FileMode.Create))
                                        {
                                            byte[] buffer = new byte[4096];
                                            int bytesRead;
                                            while ((bytesRead = csDecrypt.Read(buffer, 0, buffer.Length)) > 0)
                                            {
                                                fsOutput.Write(buffer, 0, bytesRead);
                                            }

                                            //return fsOutput.Name;
                                            //return inputFile;
                                        }
                                    }


                                }



                                string[] lines = File.ReadAllLines(dec_filename);

                                if (lines.Length <= 1)
                                {
                                    Console.WriteLine("No data found.");
                                    return;
                                }

                                // Remove header
                                var dataLines = lines.Skip(1).ToList();
                                int totalCount = dataLines.Count;

                                string outputFile = Path.Combine(Path.GetDirectoryName(dec_filename),Path.GetFileNameWithoutExtension(dec_filename) + ".cpd");

                                using (StreamWriter sw = new StreamWriter(outputFile, false, Encoding.UTF8))
                                {
                                    int serial = 1;
                                    sw.WriteLine(dataheader);
                                    foreach (var line in dataLines)
                                    {
                                        try
                                        {
                                            var parts = line.Split(',');

                                            if (parts.Length < 2)
                                            {
                                                Console.WriteLine($"Invalid line skipped: {line}");
                                                continue;
                                            }

                                            string iccid = parts[0].Trim();
                                            string imsi = parts[1].Trim();

                                            string nibbleSwapped = NibbleSwap(iccid);

                                            
                                            if (int.TryParse(textBox4.Text, out int len) && int.TryParse(textBox2.Text, out int startpos) && len > 0 && nibbleSwapped.Length >= len+ startpos-1)
                                            {
                                                nibbleSwapped = nibbleSwapped.Substring(startpos-1, len);
                                            }
                                            string outputLine = $"{serial};{totalCount};{Path.GetFileNameWithoutExtension( dec_filename)};{nibbleSwapped};{imsi};;";
                                            sw.WriteLine(outputLine);

                                            serial++;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error processing line: {line}");
                                            Console.WriteLine(ex.Message);
                                        }
                                    }
                                }

                                Console.WriteLine("CPD file generated successfully.");





                            }
                            catch (Exception ex)
                            {
                                // Handle the exception, for example, display an error message
                                MessageBox.Show($"Error making cpd file: {fileName}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            finally
                            {
                                //MessageBox.Show($"{dec_filename}");
                                File.Delete(dec_filename);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle the exception, for example, display an error message
                        MessageBox.Show($"Error decrypting files on folder: {folderPath}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // Code in the finally block will execute after each iteration of the loop, regardless of whether an exception occurred
                        // For example, you can dispose resources or perform cleanup here
                        MessageBox.Show("CPD file generated successfully.");
                    }

                }
                else
                {
                    MessageBox.Show("No files with '.mca' extension found in the specified folder.", "No Matching Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("The specified folder does not exist.", "Folder Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        // Nibble Swap Function
        public static string NibbleSwap(string input)
        {
            if (input.Length % 2 != 0)
                input = input + "F"; // padding if odd length

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < input.Length; i += 2)
            {
                sb.Append(input[i + 1]);
                sb.Append(input[i]);
            }

            return sb.ToString();
        }

    }
}
