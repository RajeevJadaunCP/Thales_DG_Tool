using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Path = System.IO.Path;

namespace Card_Perso_Data_Processing_Tool
{
    public partial class Label_Maker : Form
    {
        private string lastFolder = @"B:\DATA-FILES\DATATOOL\Telco_Customers\LABEL_TOOL\Input\";//@"C:\";
        public Label_Maker()
        {
            InitializeComponent();
        }

        private void Label_Maker_Load(object sender, EventArgs e)
        {

        }

        private void File_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select file";
            fdlg.InitialDirectory = lastFolder;
            fdlg.Filter = "TXT Files( *.txt)|*.txt";
            fdlg.FilterIndex = 1;
            fdlg.RestoreDirectory = true;
            
            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fdlg.FileName;

            }

            if (!string.IsNullOrEmpty(fdlg.FileName))
            {

                lastFolder = Path.GetDirectoryName(fdlg.FileName);
                
            }
        }

        private void process_Click(object sender, EventArgs e)
        {
            string filePath = textBox1.Text; // Get the file path from the textbox
            int ullian_qty =0;
            if (string.IsNullOrEmpty(Ullian_qty.Text) || Ullian_qty.Text == null)
            {
                MessageBox.Show("Please enter the quantity for Ullian.");
                return;
            }
            ullian_qty = int.Parse(Ullian_qty.Text);
            string ullian_total_qty = ullian_qty >= 1000 && ullian_qty % 100 == 0 ? $"{(ullian_qty / 1000.0):0.#}K" : $"{ullian_qty}";
            string folderPath = Path.GetDirectoryName(filePath); // Extract folder path from file path
            if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
            {
                string[] fileNames = Directory.GetFiles(folderPath, "*.txt"); // Get file names with ".txt" extension in the folder

                string INNERoutputFile = "";
                string OUTTERoutputFile = "";
                string PELLEToutputFile = "";
                string UllianoutputFile = "";

                INNERoutputFile = Path.Combine(Path.GetDirectoryName(fileNames[0]), "SORACOM_LABEL_Inner.csv");
                OUTTERoutputFile = Path.Combine(Path.GetDirectoryName(fileNames[0]), "SORACOM_LABEL_Outter.csv");
                PELLEToutputFile = Path.Combine(Path.GetDirectoryName(fileNames[0]), "SORACOM_LABEL_Pallet.csv");
                UllianoutputFile = Path.Combine(Path.GetDirectoryName(fileNames[0]), $"SORACOM_LABEL_Ullian.csv");
                if (fileNames.Length > 0)
                {

                    try
                    {
                        string allFiles = string.Join(Environment.NewLine, fileNames); // Concatenate all file names with new lines

                        // Display all file names in a message box
                        //MessageBox.Show(allFiles, "File Names in Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        using (StreamWriter inner_sw = new StreamWriter(INNERoutputFile, false, Encoding.UTF8))
                        using (StreamWriter outter_sw = new StreamWriter(OUTTERoutputFile, false, Encoding.UTF8))
                        using (StreamWriter pellet_sw = new StreamWriter(PELLEToutputFile, false, Encoding.UTF8))
                        using (StreamWriter ullian_sw = new StreamWriter(UllianoutputFile, false, Encoding.UTF8))
                        {



                            inner_sw.WriteLine("SNO,BOX NO.,QUANTITY,DATAFILE_NAME,START ICCID,LAST ICCID,PRODUCT,CUSTOMER,BATCH,COO,ICCIDBARCODE_INNER");
                            outter_sw.WriteLine("SNO,BOX NO.,QUANTITY,DATAFILE_NAME,START ICCID,LAST ICCID,PRODUCT,CUSTOMER,BATCH,COO,ICCIDBARCODE_OUTTER");
                            pellet_sw.WriteLine("SNO,BOX NO.,QUANTITY,DATAFILE_NAME,START ICCID,LAST ICCID,PRODUCT,CUSTOMER,BATCH,COO,ICCIDBARCODE_PELLET");
                            ullian_sw.WriteLine("SNO,BOX NO.,QUANTITY,DATAFILE_NAME,START ICCID,LAST ICCID,PRODUCT,CUSTOMER,BATCH,COO");

                            foreach (string fileName in fileNames)
                            {

                                try
                                {
                                    string[] lines = File.ReadAllLines(fileName);

                                    if (lines.Length <= 1)
                                    {
                                        Console.WriteLine("No data found.");
                                        return;
                                    }

                                    // Remove header
                                    var dataLines = lines.Skip(1).ToList();
                                    int totalCount = dataLines.Count;




                                    int serial = 1;
                                    int inner_serial = 1, pellet_serial = 1, outter_serial = 1, ullian_serial = 1;
                                    int inner_count = 0, pellet_count = 0, outter_count = 0, ullian_count = 0;
                                    int inner_box = 0, outter_box = 0, pellet_box = 0, ullian_box = 0;
                                    int inner_box_count = 0, outter_box_count = 0, pellet_box_count = 0, ullian_box_count = 0;
                                    //sw.WriteLine(dataheader);
                                    string first_iccid = "";
                                    string outter_first_iccid = "";
                                    string pellet_first_iccid = "";
                                    string ullian_first_iccid = "";

                                    foreach (var line in dataLines)
                                    {
                                        try
                                        {
                                            string last_iccid = "", ICCIDBARCODE_INNER = "", ICCIDBARCODE_OUTTER = "", ICCIDBARCODE_PELLET = "", ICCIDBARCODE_Ullian = "", inner_data = "", outter_data = "", pellet_data = "", ullian_data = "", datfilename = "",
                                               ProductName = "", customer = "", batch = "", coo = "";

                                            var parts = line.Split(';');
                                            if (inner_serial == 1) first_iccid = parts[3].Trim();
                                            if (outter_serial == 1) outter_first_iccid = parts[3].Trim();
                                            if (pellet_serial == 1) pellet_first_iccid = parts[3].Trim();
                                            if (ullian_serial == 1) ullian_first_iccid = parts[3].Trim();


                                            //if (inner_serial == dataLines.Count) last_iccid = parts[3].Trim();

                                            if (parts.Length < 2)
                                            {
                                                MessageBox.Show($"Invalid line skipped: {line}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                continue;
                                            }
                                            datfilename = parts[2].Trim();
                                            ProductName = parts[4].Trim();
                                            customer = parts[5].Trim();
                                            batch = parts[6].Trim();
                                            coo = parts[7].Trim();

                                            if (parts[8].Trim().Contains("-"))
                                            {
                                                last_iccid = parts[3].Trim();
                                                ICCIDBARCODE_INNER = parts[8].Trim();

                                                inner_count = inner_serial;
                                                inner_box_count = dataLines.Count / inner_serial;
                                                inner_serial = 0;
                                                inner_box++;

                                                inner_data = $"{inner_box},{inner_box}/{inner_box_count},{inner_count},{datfilename},{first_iccid},{last_iccid},{ProductName},{customer},{batch},{coo},{ICCIDBARCODE_INNER}";

                                                inner_sw.WriteLine(inner_data);
                                            }

                                            if (parts[9].Trim().Contains("-"))
                                            {

                                                last_iccid = parts[3].Trim();
                                                ICCIDBARCODE_OUTTER = parts[9].Trim();
                                                outter_count = outter_serial;
                                                outter_box_count = dataLines.Count / outter_serial;
                                                outter_serial = 0;
                                                outter_box++;

                                                outter_data = $"{outter_box},{outter_box}/{outter_box_count},{outter_count},{datfilename},{outter_first_iccid},{last_iccid},{ProductName},{customer},{batch},{coo},{ICCIDBARCODE_OUTTER}";
                                                outter_sw.WriteLine(outter_data);
                                            }

                                            if (parts[10].Trim().Contains("-"))
                                            {
                                                last_iccid = parts[3].Trim();
                                                ICCIDBARCODE_PELLET = parts[10].Trim();

                                                pellet_count = pellet_serial;
                                                pellet_box_count = dataLines.Count / pellet_serial;
                                                pellet_serial = 0;
                                                pellet_box++;

                                                pellet_data = $"{pellet_box},{pellet_box}/{pellet_box_count},{pellet_count},{datfilename},{pellet_first_iccid},{last_iccid},{ProductName},{customer},{batch},{coo},{ICCIDBARCODE_PELLET}";
                                                pellet_sw.WriteLine(pellet_data);
                                            }


                                            if (serial % ullian_qty == 0 || serial == dataLines.Count)
                                            {
                                                last_iccid = parts[3].Trim();
                                                //ICCIDBARCODE_Ullian = parts[11].Trim();

                                                ullian_count = ullian_serial;
                                                ullian_box_count = (dataLines.Count % ullian_serial == 0) ? dataLines.Count / ullian_serial : (dataLines.Count / ullian_serial) + 1;
                                                ullian_serial = 0;
                                                ullian_box++;

                                                ullian_data = $"{ullian_box},{ullian_box}/{ullian_box_count},{ullian_count},{datfilename},{ullian_first_iccid},{last_iccid},{ProductName},{customer},{batch},{coo}";
                                                ullian_sw.WriteLine(ullian_data);
                                            }


                                            inner_serial++;
                                            outter_serial++;
                                            pellet_serial++;
                                            ullian_serial++;
                                            serial++;
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show($"Error processing line: {line}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }


                                    // MessageBox.Show("CPD file generated successfully.");





                                }
                                catch (Exception ex)
                                {
                                    // Handle the exception, for example, display an error message
                                    MessageBox.Show($"Error making cpd file: {fileName}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                finally
                                {
                                    //MessageBox.Show($"{dec_filename}");
                                    // File.Delete(dec_filename);
                                }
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
                        DataTable dataTable = ConvertCsvToDataTable(INNERoutputFile);
                        SaveDataTableToExcel(dataTable, INNERoutputFile.Replace(".csv", ".xlsx"));
                        dataTable = ConvertCsvToDataTable(OUTTERoutputFile);
                        SaveDataTableToExcel(dataTable, OUTTERoutputFile.Replace(".csv", ".xlsx"));
                        dataTable = ConvertCsvToDataTable(PELLEToutputFile);
                        SaveDataTableToExcel(dataTable, PELLEToutputFile.Replace(".csv", ".xlsx"));
                        dataTable = ConvertCsvToDataTable(UllianoutputFile);
                        SaveDataTableToExcel(dataTable, UllianoutputFile.Replace(".csv", ".xlsx"));

                        MessageBox.Show("Labels file generated successfully.");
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
        public static DataTable ConvertCsvToDataTable(string csvFilePath)
        {
            DataTable dt = new DataTable();

            using (StreamReader sr = new StreamReader(csvFilePath))
            {
                // Read headers
                string headerLine = sr.ReadLine();

                if (string.IsNullOrWhiteSpace(headerLine))
                    return dt;

                string[] headers = headerLine.Split(',');

                foreach (string header in headers)
                {
                    dt.Columns.Add(header.Trim());
                }

                // Read data
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] rows = line.Split(',');

                    dt.Rows.Add(rows);
                }
            }

            // -------------------------------------------------------
            // Make SNO and BOX NO. continuous
            // -------------------------------------------------------

            int totalBoxes = dt.Rows.Count;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int serialNo = i + 1;

                // SNO
                dt.Rows[i]["SNO"] = serialNo;

                // BOX NO.
                dt.Rows[i]["BOX NO."] = $"{serialNo}/{totalBoxes}";
            }

            return dt;
        }
        public static DataTable ConvertCsvToDataTable_originals(string csvFilePath)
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

                    File.Delete(excelFilePath.Replace(".xlsx", ".csv")); // Delete the CSV file after creating the Excel file

                }
            }
            catch (Exception ex)
            {
                Logger.WriteError($"Error while converting into excel: {ex.Message}");
                MessageBox.Show($"Error while converting into excel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }
    }
}