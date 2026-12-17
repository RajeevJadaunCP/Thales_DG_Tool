using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gui_Tools
{
    public partial class Form1 : Form
    {
        OpenFileDialog dlg2 = new OpenFileDialog();
        string filePath = "", filePath_sciprt = "", Repalce_header = "", mca_value = "";
        OpenFileDialog dlg2_sciprt = new OpenFileDialog();
       
        public Form1()
        {
            InitializeComponent();
            
        }

        private void process_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime now = DateTime.Now;
                process.Visible = false;
                Repalce_header = textBox3.Text;
                mca_value = textBox4.Text;
                if (filePath != "" && filePath_sciprt != "" && Repalce_header != "" && mca_value != "")
                {
                    int mca_value_int = Int32.Parse(mca_value);

                    string script = filePath_sciprt;//@"B:\DATA-FILES\DATATOOL\MCA SCRIPT READING\AE_AS_GALAXY_DUMMY_01_TSS02_64K_Prod_MSISDN_07-04-2025.txt"; // file with <PLACEHOLDERS>
                    string mca_file = filePath;//@"B:\DATA-FILES\DATATOOL\MCA SCRIPT READING\test.mca";        // file with headers and data
                                               //string outputFolder = Path.GetDirectoryName(script) +"\\";
                                               //MessageBox.Show(outputFolder);

                    string outputFolder = Path.Combine(Path.GetDirectoryName(script), $"Output_{now.ToString("MMddyy_hhmm")}");

                    
                    // Ensure output directory exists
                    //Directory.CreateDirectory(outputFolder);

                    string templateContent = File.ReadAllText(script);

                    // Read CSV lines
                    string[] lines = File.ReadAllLines(mca_file);
                    if (lines.Length < 2)
                    {
                        MessageBox.Show("CSV does not have data rows.");
                        process.Visible = true;
                        return;
                    }

                    // Extract headers
                    string header_data = lines[0].Replace(Repalce_header, "");
                    string[] headers = header_data.Split(',');

                    // Extract all placeholders from the template
                    var matches = Regex.Matches(templateContent, @"<([^<>]+)>");
                    List<string> placeholdersInTemplate = matches.Cast<Match>().Select(m => m.Groups[1].Value.Trim()).Distinct().ToList();

                    // Trimmed headers from CSV
                    List<string> csvHeaders = headers.Select(h => h.Trim()).ToList();

                    // Find unmatched placeholders
                    List<string> unmatched = placeholdersInTemplate.Where(ph => !csvHeaders.Contains(ph)).ToList();

                    // Show error if any placeholder is not found in headers
                    if (unmatched.Any())
                    {
                        string message = "The following placeholders are not present in the CSV headers:\n" + string.Join("\n", unmatched);
                        MessageBox.Show(message, "Template/Header Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        process.Visible = true;
                        return; // Stop execution
                    }

                    if (!Directory.Exists(outputFolder))
                    {
                        Directory.CreateDirectory(outputFolder);
                    }

                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] values = lines[i].Split(',');
                        string output = templateContent;
                        List<string> unmatchedPlaceholders = new List<string>();

                        // Replace placeholders
                        for (int j = 0; j < headers.Length; j++)
                        {
                            string placeholder = $"<{headers[j].Trim()}>";
                            string value = values.Length > j ? values[j].Trim() : "";
                            output = output.Replace(placeholder, value);
                            //if (templateContent.Contains(placeholder))
                            //{
                            //    output = output.Replace(placeholder, value);
                            //}
                            //else
                            //{
                            //    unmatchedPlaceholders.Add(placeholder);
                            //}
                        }
                        //if (unmatchedPlaceholders.Count > 0)
                        //{
                        //    string message = "Unmatched placeholders in template:\n" + string.Join("\n", unmatchedPlaceholders);
                        //    MessageBox.Show(message, "Header Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    //break; // Stop further processing
                        //}

                        // Write to new file
                        string outputFilePath = Path.Combine(outputFolder, $"{Path.GetFileNameWithoutExtension(script)}_{values[mca_value_int - 1]}{Path.GetExtension(script)}");
                        File.WriteAllText(outputFilePath, output);
                    }

                    MessageBox.Show($"Replacement complete count {lines.Length - 1}. Files created in: " + outputFolder);
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    textBox4.Text = "";
                    process.Visible = true;
                }
                else
                {
                    MessageBox.Show("Please select the file first or enter the header");
                    process.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error msg { ex.Message}");
                process.Visible = true;
            }

            //string filePath = @"B:\DATA-FILES\DATATOOL\MCA SCRIPT READING\AE_AS_GALAXY_DUMMY_01_TSS02_64K_Prod_MSISDN_07-04-2025.txt"; // replace with your actual file path
            ////string filePath = @"B:\DATA-FILES\DATATOOL\MCA SCRIPT READING\AE_AS_RJIO_V9.1_DL_02_S3FW9FV_256K_ODA_Consumer_Prod 2.txt";
            //string fileContent = File.ReadAllText(filePath);

            //// Regex to match content between angle brackets
            //Regex regex = new Regex(@"<([^>]+)>");

            //MatchCollection matches = regex.Matches(fileContent);
            //List<string> extractedValues = new List<string>();

            //foreach (Match match in matches)
            //{
            //    extractedValues.Add(match.Groups[1].Value);
            //}

            //// Output the extracted values
            //Console.WriteLine("Extracted Values:");
            //foreach (var value in extractedValues)
            //{
            //    Console.WriteLine(value);
            //}
        }
        //OpenFileDialog dlg2 = new OpenFileDialog();
        //string filePath = "";
        private string lastFolder = @"C:\", lastFolder1 = @"C:\";
        private void mca_fille_select_Click(object sender, EventArgs e)
        {
            
            dlg2.Filter = "MCA File (*.mca;*.MCA)|*.mca;*.MCA";
            dlg2.Multiselect = false;
            dlg2.Title = "Select FF Excel File";
            dlg2.InitialDirectory = lastFolder;
            dlg2.FileOk += dlg2_FileOk;
            dlg2.ShowDialog();

            lastFolder = Path.GetDirectoryName(dlg2.FileName);
        }

        private void dlg2_FileOk(object sender, CancelEventArgs e)
        {
            filePath = dlg2.FileName;
            string extension = Path.GetExtension(filePath);
            //Label6.Visible = true;
            //lblFilePath.Visible = true;
            textBox1.Text = Path.GetFileName(filePath);
        }


        
        private void script_file_select_Click(object sender, EventArgs e)
        {
            dlg2_sciprt.Filter = "ALL File (*.*;*.*)|*.*;*.*";
            dlg2_sciprt.Multiselect = false;
            dlg2_sciprt.Title = "Select Script File";
            dlg2_sciprt.InitialDirectory = lastFolder1;
            dlg2_sciprt.FileOk += dlg2_FileOk_script;
            dlg2_sciprt.ShowDialog();

            lastFolder1 = Path.GetDirectoryName(dlg2_sciprt.FileName);

        }

        private void dlg2_FileOk_script(object sender, CancelEventArgs e)
        {
            filePath_sciprt = dlg2_sciprt.FileName;
            string extension = Path.GetExtension(filePath_sciprt);
            //Label6.Visible = true;
            //lblFilePath.Visible = true;
            textBox2.Text = Path.GetFileName(filePath_sciprt);
        }
    }
}
