using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Card_Perso_Data_Processing_Tool
{
    public partial class Thales_Data_Tool : Form
    {
        OpenFileDialog dlg2 = new OpenFileDialog();
        string filePath = "", filePath_sciprt = "", Repalce_header = "", mca_value = "";
        OpenFileDialog dlg2_sciprt = new OpenFileDialog();
        public Thales_Data_Tool()
        {
            InitializeComponent();
            string fileName = "RILS3416";
            string fileextension = "00";
            richTextBox2.Text = $@"FILEMK\\ProductName=""MTF-032""JobDir=""D:\SYL\Gemalto\MTF-032\""CONFIG=""D:\SYL\ProductionData\ProductionSetup\{fileName}_COLORPLAST_DATA.{fileextension}.INI""VARIABLE=""{fileName}_COLORPLAST_FORMAT.{fileextension}.TXT""DATAINTERCEPTION=""RIL_RELIANCE_INDUSTRIES_LIMITED_3290.MDF""SCRIPT=""RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt""MASTERKEY=""GTODecryptData.dll""TESTERNUMBER=""002"",EQUIPMENTNUMBER=""003"",LOTNAME=""{fileName}_COLORPLAST_DATA.{fileextension}"",CHIPREF=""COLORPLAST"",NVMSIZE=""@"",SUPITEM=""@"",SITENAME=""COLORPLAST"",TESTER=""002""";

            textBox2.Text = "RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt";//" RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt";
        }
        private string lastFolder = @"C:\Users\rajeev.jadaun\Downloads\THALES DG TOOL\jio hales rajeev\RIL GJ QPIN2606145 Data QTY-300000 SO-10524683.1_INPUT\";//@"C:\";
        private void mca_fille_select_Click(object sender, EventArgs e)
        {

            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select file";
            fdlg.InitialDirectory = lastFolder;
            fdlg.Filter = "ALL Files( *.in)|*.IN";
            fdlg.FilterIndex = 1;
            fdlg.RestoreDirectory = true;

            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fdlg.FileName;
            }
            lastFolder = Path.GetDirectoryName(fdlg.FileName);
        }

        private void process_Click(object sender, EventArgs e)
        {

            DateTime now = DateTime.Now;
            process.Visible = false;

            string filePath = textBox1.Text; // Get the file path from the textbox

            string inputFolder = Path.GetDirectoryName(filePath); // Extract folder path from file path
            string parentFolder = Directory.GetParent(inputFolder).FullName;
            int test = 0;
            if (test == 1)
            {


                if (!string.IsNullOrEmpty(inputFolder) && Directory.Exists(inputFolder))
                {
                    string[] fileNames = Directory.GetFiles(inputFolder, "*.in"); // Get file names with ".mca" extension in the folder

                    if (fileNames.Length > 0)
                    {
                        try
                        {
                            // Input folder


                            // Parent directory
                           

                            // Replace "_INPUT" with "_MCA"
                            string outputFolderName = Path.GetFileName(inputFolder).Replace("_INPUT", "_MCA") + $" _{now.ToString("MMddyy_hhmm")}";
                            ;

                            // Final output folder
                            //string outputFolder = Path.Combine(folderPath, $"Output_{now.ToString("MMddyy_hhmm")}");
                            string outputFolder = Path.Combine(parentFolder, outputFolderName);


                            if (!Directory.Exists(outputFolder))
                            {
                                Directory.CreateDirectory(outputFolder);
                            }

                            string allFiles = string.Join(Environment.NewLine, fileNames); // Concatenate all file names with new lines
                            string headerTemplate = richTextBox2.Text;
                            string script_name = textBox2.Text.Trim();
                            headerTemplate = headerTemplate.Replace("RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt", script_name);
                            // Display all file names in a message box
                            //MessageBox.Show(allFiles, "File Names in Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //foreach (string fileName in fileNames)
                            //{
                            Parallel.ForEach(fileNames, fileName =>
                            {
                                try
                                {

                                    string[] lines = File.ReadAllLines(fileName);
                                    string outputFilePath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(fileName) + ".mca");


                                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName).Split('_')[0];
                                    string fileextension = Path.GetFileName(fileName).Split('.')[1]; ;
                                    string updatedHeader = headerTemplate.Replace("RILS3416", fileNameWithoutExt);
                                    updatedHeader = updatedHeader.Replace("COLORPLAST_DATA.00", "COLORPLAST_DATA." + fileextension);
                                    updatedHeader = updatedHeader.Replace("COLORPLAST_FORMAT.00", "COLORPLAST_FORMAT." + fileextension);


                                    using (StreamWriter writer = new StreamWriter(outputFilePath, false))
                                    {
                                        // Write customized header
                                        writer.WriteLine(updatedHeader);
                                        //writer.WriteLine(); // blank line after header

                                        // Write original lines with one blank line after each
                                        foreach (string line in lines)
                                        {
                                            writer.Write(line + "\r");
                                            writer.WriteLine(); // blank line
                                        }
                                    }

                                    Console.WriteLine($"Processed: {fileNameWithoutExt}");



                                }
                                catch (Exception ex)
                                {
                                    // Handle the exception, for example, display an error message
                                    MessageBox.Show($"Error creating Thales MCA file: {fileName}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                finally
                                {
                                    //richTextBox1.Text += $"{fileName}";
                                    //richTextBox1.Text += "\r\n";
                                    //richTextBox1.SelectionStart = richTextBox1.TextLength;
                                    //richTextBox1.ScrollToCaret();
                                    //richTextBox1.Refresh();
                                    //process.Visible = true;

                                }
                            });

                            //}


                            MessageBox.Show($"All Files Processed!!!!");
                        }
                        catch (Exception ex)
                        {
                            // Handle the exception, for example, display an error message
                            MessageBox.Show($"Error message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        finally
                        {
                            //richTextBox1.Text += $"{fileName}";
                            //richTextBox1.Text += "\r\n";
                            //richTextBox1.SelectionStart = richTextBox1.TextLength;
                            //richTextBox1.ScrollToCaret();
                            //richTextBox1.Refresh();
                            process.Visible = true;

                        }
                    }


                }
            }

            parentFolder = Directory.GetParent(inputFolder).FullName;

            // Replace "_INPUT" with "_MCA"
           

            // Final output folder
            //string outputFolder = Path.Combine(folderPath, $"Output_{now.ToString("MMddyy_hhmm")}");
          


            inputFolder = Path.Combine(parentFolder, Path.GetFileName(inputFolder).Replace("_INPUT", "_LABEL"));   ;
            //inputFolder = @"C:\Your\Input\Folder";

            // Folder name example:
            // RIL GJ QPIN2606145 Data QTY-300000 SO-10524683.1_INPUT
            string folderName = new DirectoryInfo(inputFolder).Name;
            string[] folderParts = folderName.Split(' ');

            string circleFromFolder = folderParts[1];      // GJ
            string poNumber = folderParts[2];              // QPIN2606145
            int qtyink = int.Parse(folderParts[4].Split('-')[1])/1000;

            string csvFile = Path.Combine(parentFolder, $"Thales_Batch List_PO_{poNumber}_{circleFromFolder}_{qtyink}K.csv");

            var sb = new StringBuilder();

            // Header
            sb.AppendLine("Serial_no,Input_File_Name,Start_ICCID,End_ICCID,Start_IMSI,End_IMSI,Quantity,Circle,PO_Number,SKU,BatchNumber");

            int serial = 1;

            foreach (string file in Directory.GetFiles(inputFolder, "*.CPD"))
            {
                string[] lines = File.ReadAllLines(file);

                // Skip invalid files
                if (lines.Length <= 4)
                    continue;

                // First and last data records
                string[] first = lines[4].Split(';');
                //string[] last = lines[^1].Split(';');  for grater languarge 8
                string[] last = lines[lines.Length - 1].Split(';');
                string inputFileName = Path.GetFileNameWithoutExtension(file);

                string startICCID = first[3].Length > 3 ? first[3].Substring(0, 19) : "";
                string endICCID = last[3].Length > 19 ? last[3].Substring(0, 19) : "";

                string startIMSI = first[4].Length > 3 ? first[4].Substring(3) : "";
                string endIMSI = last[4].Length > 3 ? last[4].Substring(3) : "";

                // Total data records
                int quantity = lines.Length - 4;

                // Circle from file (column 9)
                string circle = first[9];

                // SKU (column 7)
                string sku = first[7];

                string batchNumber = "";

                sb.AppendLine(string.Join(",",
                    serial.ToString("00000"),
                    inputFileName,
                    startICCID,
                    endICCID,
                    startIMSI,
                    endIMSI,
                    quantity,
                    circle,
                    poNumber,
                    sku,
                    batchNumber));

                serial++;
            }

            File.WriteAllText(csvFile, sb.ToString(), Encoding.UTF8);

            DataTable dataTable = ConvertCsvToDataTable(csvFile);
            SaveDataTableToExcel(dataTable, csvFile.Replace(".csv", ".xlsx"));


            MessageBox.Show("CSV created successfully.");
        }

        private void script_select_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void mca_file_Click(object sender, EventArgs e)
        {

        }

        private void dlg2_FileOk(object sender, CancelEventArgs e)
        {
            filePath = dlg2.FileName;
            string extension = Path.GetExtension(filePath);
            //Label6.Visible = true;
            //lblFilePath.Visible = true;
            textBox1.Text = Path.GetFileName(filePath);
        }


        public static DataTable ConvertCsvToDataTable(string csvFilePath)
        {
            DataTable dt = new DataTable();
            using (StreamReader sr = new StreamReader(csvFilePath))




            {
                string[] headers = sr.ReadLine().Split(','); // Read first row as headers
                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }

                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine().Split(',');
                    dt.Rows.Add(rows);

                }
            }
            return dt;
        }

        public static void SaveDataTableToExcel(DataTable dt, string excelFilePath)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Sheet1");

                    // Add headers
                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        worksheet.Cell(1, col + 1).Value = dt.Columns[col].ColumnName;
                    }

                    // Add rows
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            worksheet.Cell(row + 2, col + 1).SetValue(dt.Rows[row][col]?.ToString() ?? "");
                        }
                    }


                    var header = worksheet.Range(1, 1, 1, dt.Columns.Count);
                    header.Style.Font.Bold = true;
                    header.Style.Font.FontSize = 11;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                    // Get all data rows (starting from row 2)
                    var dataRange = worksheet.Range(2, 1, worksheet.LastRowUsed().RowNumber(), worksheet.LastColumnUsed().ColumnNumber());

                    dataRange.Style.Font.FontSize = 9;


                    // Get all used cells
                    var usedRange = worksheet.RangeUsed();
                    // Apply borders
                    usedRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    usedRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    //   worksheet.Columns().Style.Border.OutsideBorder = XLBorderStyleValues.Thin; // Add border to the entire worksheet
                    // Auto-fit columns (do this AFTER changing font size)
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(excelFilePath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while converting into excel: {ex.Message}");
            }
        }

    }
}
