using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Utilities.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;
using System.Text.RegularExpressions;
using Timer = System.Windows.Forms.Timer;
namespace Card_Perso_Data_Processing_Tool
{
    public partial class Thales_DG_Tool_1 : Form
    {
        OpenFileDialog dlg2 = new OpenFileDialog();
        string filePath = "", filePath_sciprt = "", Repalce_header = "", mca_value = "";
        OpenFileDialog dlg2_sciprt = new OpenFileDialog();
        
        private static string keyfolder, Customer;
        private static string keypassword;
        private static string scriptPath;
        private static string scriptname;
        public static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public static int inCount = 0;
        public static int txtCount = 0;
        public static int cpdCount = 0;
        public static int totalfilecount_pgp;
        public static int batch_qty_Folder = 0, batch_qty_MCA = 0, batch_qty_CPD = 0;

        public string header = "";
        private string lastFolder = @"A:\THALES DG TOOL\vodafone quarter\Vodafone MP Postpaid GTO007 Data WRF- QPIN2609001-01 Data QTY-50000 SO-10534944.2_PGP\";//@"C:\";
        private Timer animationTimer = new Timer();
        //private System.Windows.Forms.Timer animationTimer = new System.Windows.Forms.Timer();
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            pictureBoxFile.Left += 5;

            if (pictureBoxFile.Left >= pictureBoxDestination.Left)
            {
                pictureBoxFile.Left = pictureBoxSource.Right + 10;
            }
        }
        public Thales_DG_Tool_1() 
        {
            InitializeComponent();

            System.Timers.Timer timer = new System.Timers.Timer();
            timer.Interval = 20;
            animationTimer.Interval = 20;
            animationTimer.Tick += AnimationTimer_Tick;


            pictureBoxSource.Visible = true;
            pictureBoxFile.Visible = true;
            pictureBoxDestination.Visible = true;

            pictureBoxFile.Left = pictureBoxSource.Right + 10;

           // animationTimer.Start();
            //pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            //pictureBox1.Image = Properties.Resources.FileTransfer;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            

            keyfolder = ConfigurationManager.AppSettings["keyfolder"];
            keypassword =ConfigurationManager.AppSettings["keypassword"];
            scriptPath = ConfigurationManager.AppSettings["ScriptPath"];
            lblStatus.Text = "Ready";

            lblPercent.Text = "0%";

            string fileName = "RILS3416";
            string fileextension = "00";
            header = $@"FILEMK\\ProductName=""MTF-032""JobDir=""D:\SYL\Gemalto\MTF-032\""CONFIG=""D:\SYL\ProductionData\ProductionSetup\{fileName}_COLORPLAST_DATA.{fileextension}.INI""VARIABLE=""{fileName}_COLORPLAST_FORMAT.{fileextension}.TXT""DATAINTERCEPTION=""RIL_RELIANCE_INDUSTRIES_LIMITED_3290.MDF""SCRIPT=""RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt""MASTERKEY=""GTODecryptData.dll""TESTERNUMBER=""002"",EQUIPMENTNUMBER=""003"",LOTNAME=""{fileName}_COLORPLAST_DATA.{fileextension}"",CHIPREF=""COLORPLAST"",NVMSIZE=""@"",SUPITEM=""@"",SITENAME=""COLORPLAST"",TESTER=""002""";

            //textBox2.Text = "RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt";//" RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt";
            textBox2.Text = "Script_C1138885B_S1286594C.zip";
        }

       
        private void UpdateProgress(int value, string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateProgress(value, status)));
                return;
            }

            value = Math.Max(0, Math.Min(100, value));

            progressBar1.Value = value;
            lblPercent.Text = value + "%";
            lblStatus.Text = status;

            lblPercent.Refresh();
            lblStatus.Refresh();
            progressBar1.Refresh();
        }
        private void mca_fille_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select file";
            fdlg.InitialDirectory = lastFolder;
            fdlg.Filter = "ALL Files( *.pgp)|*.pgp";
            fdlg.FilterIndex = 1;
            fdlg.RestoreDirectory = true;

            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fdlg.FileName;
            }
            if (!string.IsNullOrEmpty(fdlg.FileName))
            {
                
                lastFolder = Path.GetDirectoryName(fdlg.FileName);
                string foldername = Path.GetFileName(lastFolder);
                if (foldername.Contains("RIL"))
                {
                    string filevalidation = ValidatePgpFiles(lastFolder);
                    if (filevalidation != "1")
                    {
                        MessageBox.Show(filevalidation, "File Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox1.Text = "";
                        return;
                    }
                }

            }
        }
        public static string ValidatePgpFiles(string folderPath)
        {
            string[] files = Directory.GetFiles(folderPath, "*.pgp");

            if (files.Length == 0)
                return "No PGP files found.";
            string firstFileName = Path.GetFileName(files[0]);

            Regex regex = new Regex(
    @"(?:RIL_U|HES_H|IDC_)(?<start>\d+)_(?:U|H)?(?<end>\d+)_(?<seq>\d{2})\.zip\.pgp$",
    RegexOptions.IgnoreCase);




            int startRange = -1;
            int endRange = -1;

            List<int> sequenceNumbers = new List<int>();

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);

                Match match = regex.Match(fileName);

                if (!match.Success  ||  fileName.ToLower().Contains("copy"))
                    return $"Invalid file name format: {fileName}";

                int start = int.Parse(match.Groups["start"].Value);
                int end = int.Parse(match.Groups["end"].Value);
                int seq = int.Parse(match.Groups["seq"].Value);

                // Store first file's range
                if (startRange == -1)
                {
                    startRange = start;
                    endRange = end;
                }
                else
                {
                    // Validate all files have same range
                    if (start != startRange || end != endRange)
                    {
                        return $"Range mismatch in file: {fileName}";
                    }
                }

                sequenceNumbers.Add(seq);
            }

            sequenceNumbers.Sort();

            // Expected last sequence
            totalfilecount_pgp = endRange - startRange + 1;

            //// Validate total files
            //if (sequenceNumbers.Count != expectedLastSequence)
            //{
            //    return $"Expected {expectedLastSequence} files but found {sequenceNumbers.Count}.";
            //}

            // Validate sequence
            for (int i = 1; i <= sequenceNumbers.Count; i++)
            {
                if (!sequenceNumbers.Contains(i))
                {
                    return $"Missing file sequence: {i:00}";
                }
            }

            return "1";    // Validation successful
        }
        private void process_Click(object sender, EventArgs e)
        {
            // Option 2: Gets the underlying selected object as a string
            Customer = comboBox1.SelectedItem?.ToString();
            animationTimer.Start();

            Task.Run(() =>
            {
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Please select both the PGP file and the script file.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Invoke(new Action(() =>
                    {
                        animationTimer.Stop();
                    }));
                    return;
                }

                
                data_process_1();

                this.Invoke(new Action(() =>
                {
                    animationTimer.Stop();
                }));
            });
        }

        private void data_process_1()
        {
            string pgpFolder = textBox1.Text;
            pgpFolder = Path.GetDirectoryName(pgpFolder);
            string inputFolder = pgpFolder.Replace("_PGP", "_INPUT");
            string labelFolder = pgpFolder.Replace("_PGP", "_LABEL");

            Logger_1.Initialize();

            Logger_1.WriteInfo("Input Folder : " + pgpFolder);
            Logger_1.WriteInfo("Script : " + textBox2.Text);

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(labelFolder);
            inCount = 0;
            txtCount = 0;
            cpdCount = 0;


            batch_qty_MCA = 0;
            batch_qty_CPD = 0;
            //batch_qty_Folder = int.Parse(pgpFolder.Split(new[] { "QTY-" }, StringSplitOptions.None)[1].Split(' ')[0]);
            string[] pgpFiles = Directory.GetFiles(pgpFolder, "*.pgp");
            int totalPgp = pgpFiles.Length;
            int processed = 0;


            //code to move script file in input folder
            scriptname = "";
            scriptPath = Path.Combine(scriptPath, textBox2.Text);
            string extractFolder1 = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(extractFolder1);
            ZipFile.ExtractToDirectory(scriptPath, extractFolder1);
            foreach (string file in Directory.GetFiles(extractFolder1, "*.*", SearchOption.AllDirectories))
            {
                string ext = Path.GetExtension(file).ToLower();
                string dest = Path.Combine(inputFolder, Path.GetFileName(file));
                if (File.Exists(dest))
                    File.Delete(dest);

                if (file.ToUpper().Contains("PERSO.TXT"))
                {
                    scriptname = Path.GetFileName(file);
                }
                File.Move(file, dest);
                Logger_1.WriteInfo("Moving script file : " + Path.GetFileName(file));
            }
            // cleanup
            Directory.Delete(extractFolder1, true);//Deleting extracting folder

            string pgp_filename = "";
            foreach (string pgpFile in pgpFiles)
            {
                try
                {
                    // decrypted zip
                    pgp_filename = Path.GetFileNameWithoutExtension(pgpFile);
                    string zipFile = Path.Combine(pgpFolder, pgp_filename);

                    // decrypt
                    //DecryptFile(pgpFile, zipFile);
                    Logger_1.WriteInfo("Decrypting : " + Path.GetFileName(pgpFile));
                    DecryptFile(pgpFile, zipFile, keyfolder, keypassword);
                    // temp extraction folder
                    Logger_1.WriteInfo("Extracting : " + Path.GetFileName(zipFile));
                    string extractFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

                    Directory.CreateDirectory(extractFolder);

                    // unzip
                    ZipFile.ExtractToDirectory(zipFile, extractFolder);

                    // move files
                    foreach (string file in Directory.GetFiles(extractFolder, "*.*", SearchOption.AllDirectories))
                    {
                        string ext = Path.GetExtension(file).ToLower();

                        if (ext == ".in" || ext == ".txt")
                        {
                            string dest = Path.Combine(inputFolder, Path.GetFileName(file));

                            if (File.Exists(dest))
                                File.Delete(dest);

                            File.Move(file, dest);
                            Logger_1.WriteInfo("Moving : " + Path.GetFileName(file));
                            if (ext == ".in")
                            {
                                inCount++;
                            }
                            else if (ext == ".txt")
                            {
                                txtCount++;
                            }
                        }
                        else if (ext == ".cpd")
                        {
                            string dest = Path.Combine(labelFolder, Path.GetFileName(file));

                            if (File.Exists(dest))
                                File.Delete(dest);

                            File.Move(file, dest);
                            cpdCount++;
                        }
                    }

                    // cleanup
                    Directory.Delete(extractFolder, true);
                    File.Delete(zipFile);


                    Console.WriteLine($"Processed {Path.GetFileName(pgpFile)}");

                }
                catch (Exception ex)
                {
                    Logger_1.WriteError($"Error while decrypting the pgp file: {ex.Message}");
                    MessageBox.Show($"Error while decrypting the pgp file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Environment.Exit(0);

                }
                processed++;
                int progress = (processed * 40) / totalPgp;
                UpdateProgress(progress, $"Decrypting {processed}/{totalPgp}");
            }


            string foldername = Path.GetFileName(lastFolder);
            if (foldername.Contains("RIL"))
            {
                // Validation
                if (inCount != txtCount || inCount != cpdCount || inCount != totalfilecount_pgp)
                {
                    MessageBox.Show(
                        $"File count mismatch after extraction.\n" +
                        $".IN Files  : {inCount}\n" +
                        $".TXT Files : {txtCount}\n" +
                        $".CPD Files : {cpdCount}\n" +
                        $".PGP Files naming count : {totalfilecount_pgp}");
                    Logger_1.WriteError($"File count mismatch after extraction. .IN Files: {inCount}, .TXT Files: {txtCount}, .CPD Files: {cpdCount}, .PGP Files naming count: {totalfilecount_pgp}");
                    Environment.Exit(0);
                }

            }

            //else { 
            //    MessageBox.Show($"File count validation successful.\n\n" +
            //        $".IN Files  : {inCount}\n" +
            //        $".TXT Files : {txtCount}\n" +
            //        $".CPD Files : {cpdCount}");

            //}
            //MessageBox.Show($"Processed {Path.GetFileName(pgpFolder)}");



            switch (Customer.Trim())
            {
                case "THALES JIO":
                    data_process();
                    // specific logic for Thales Jio if needed
                    break;

                case "THALES VODA M2M":
                    data_process();
                    // specific logic for Thales Voda M2M if needed
                    break;

                case "THALES VODA QUARTER":
                    data_process_THALES_VODA_QUARTER();
                    // specific logic for Thales Voda Quarter if needed
                    break;

                default:
                    MessageBox.Show("Please select a valid customer option.");
                    break;
            }
                  //  data_process();

        }

        private void data_process_THALES_VODA_QUARTER()
        {
            DateTime now = DateTime.Now;

            string inputFolder = "";
            string parentFolder = "";

            try
            {
                string rawDir = Path.GetDirectoryName(textBox1.Text);
                inputFolder = !string.IsNullOrEmpty(rawDir) ? rawDir.Replace("_PGP", "_INPUT") : "";
                parentFolder = !string.IsNullOrEmpty(inputFolder) && Directory.GetParent(inputFolder) != null
                    ? Directory.GetParent(inputFolder).FullName
                    : "";
            }
            catch (Exception ex)
            {
                inputFolder = "";
                parentFolder = "";
                Logger_1.WriteError($"Error resolving input/parent folder from textBox1: {ex.Message}");
            }

            int test = 1;
            int total = 0;

            // --- STEP 1: MCA Generation ---
            if (test == 1)
            {
                if (!string.IsNullOrEmpty(inputFolder) && Directory.Exists(inputFolder))
                {
                    string[] fileNames = new string[0];
                    try
                    {
                        fileNames = Directory.GetFiles(inputFolder, "*.in");
                    }
                    catch (Exception ex)
                    {
                        Logger_1.WriteError($"Error reading *.in files from '{inputFolder}': {ex.Message}");
                    }

                    if (fileNames.Length > 0)
                    {
                        try
                        {
                            string outputFolderName = "";
                            try
                            {
                                outputFolderName = Path.GetFileName(inputFolder).Replace("_INPUT", "_MCA");
                            }
                            catch (Exception ex)
                            {
                                outputFolderName = "DEFAULT_MCA";
                                Logger_1.WriteError($"Error creating output folder name: {ex.Message}");
                            }

                            Logger_1.WriteInfo("Creating .mca files in folder: " + outputFolderName);
                            string outputFolder = !string.IsNullOrEmpty(parentFolder) ? Path.Combine(parentFolder, outputFolderName) : "";

                            if (!string.IsNullOrEmpty(outputFolder) && !Directory.Exists(outputFolder))
                            {
                                Directory.CreateDirectory(outputFolder);
                            }

                            string headerTemplate = header ?? "";
                            string script_name = scriptname ?? "";
                            try
                            {
                                headerTemplate = headerTemplate.Replace("RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt", script_name);
                            }
                            catch (Exception ex)
                            {
                                Logger_1.WriteError($"Error updating header template script name: {ex.Message}");
                            }

                            total = fileNames.Length;
                            int done = 0;

                            foreach (string fileName in fileNames)
                            {
                                string outputFilePath = "";
                                string fileNameWithoutExt = "";
                                string fileextension = "";
                                string updatedHeader = "";

                                try
                                {
                                    IEnumerable<string> lines = File.ReadLines(fileName);
                                    batch_qty_MCA += lines.Count();

                                    outputFilePath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(fileName) + ".mca");

                                    try
                                    {
                                        string baseName = Path.GetFileNameWithoutExtension(fileName);
                                        fileNameWithoutExt = baseName.Contains("_") ? baseName.Split('_')[0] : baseName;
                                    }
                                    catch (Exception ex)
                                    {
                                        fileNameWithoutExt = "";
                                        Logger_1.WriteError($"Error extracting base name from '{fileName}': {ex.Message}");
                                    }

                                    try
                                    {
                                        string nameWithExt = Path.GetFileName(fileName);
                                        string[] parts = nameWithExt.Split('.');
                                        fileextension = parts.Length > 1 ? parts[1] : "";
                                    }
                                    catch (Exception ex)
                                    {
                                        fileextension = "";
                                        Logger_1.WriteError($"Error parsing extension for '{fileName}': {ex.Message}");
                                    }

                                    updatedHeader = headerTemplate
                                        .Replace("RILS3416", fileNameWithoutExt)
                                        .Replace("COLORPLAST_DATA.00", "COLORPLAST_DATA." + fileextension)
                                        .Replace("COLORPLAST_FORMAT.00", "COLORPLAST_FORMAT." + fileextension);

                                    using (StreamWriter writer = new StreamWriter(outputFilePath, false))
                                    {
                                        writer.WriteLine(updatedHeader);
                                        foreach (string line in lines)
                                        {
                                            writer.Write(line + "\r");
                                            writer.WriteLine();
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger_1.WriteError($"Error creating Thales MCA file: {outputFilePath}\nError: {ex.Message}");
                                    MessageBox.Show($"Error creating Thales MCA file: {outputFilePath}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    Environment.Exit(0);
                                }
                                finally
                                {
                                    Logger_1.WriteInfo("Created MCA : " + Path.GetFileName(outputFilePath));
                                    int current = Interlocked.Increment(ref done);
                                    int percent = 40 + ((current * 40) / (total > 0 ? total : 1));
                                    UpdateProgress(percent, $"Creating MCA {current}/{total}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger_1.WriteError($"Error creating Thales MCA files: {ex.Message}");
                            MessageBox.Show($"Error creating Thales MCA files: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Environment.Exit(0);
                        }
                    }
                }
            }

            // --- STEP 2: CPD Processing & Batch List Excel ---
            try
            {
                parentFolder = !string.IsNullOrEmpty(inputFolder) && Directory.GetParent(inputFolder) != null
                    ? Directory.GetParent(inputFolder).FullName
                    : "";
            }
            catch (Exception ex)
            {
                parentFolder = "";
                Logger_1.WriteError($"Error refreshing parent folder: {ex.Message}");
            }

            Logger_1.WriteInfo("Generating Batch Excel");

            string labelFolder = "";
            try
            {
                labelFolder = Path.Combine(parentFolder, Path.GetFileName(inputFolder).Replace("_INPUT", "_LABEL"));
            }
            catch (Exception ex)
            {
                labelFolder = "";
                Logger_1.WriteError($"Error building label folder path: {ex.Message}");
            }

            string folderName = "";
            string circleFromFolder = "";
            string poNumber = "";
            int qtyink = 0;

            try
            {
                folderName = new DirectoryInfo(labelFolder).Name;
                string[] folderParts = folderName.Split(' ');
                circleFromFolder = folderParts.Length > 1 ? folderParts[1] : "";
                poNumber = folderParts.Length > 2 ? folderParts[2] : "";

                if (folderParts.Length > 4 && folderParts[4].Contains("-"))
                {
                    qtyink = int.Parse(folderParts[4].Split('-')[1]) / 1000;
                }
                else
                {
                    throw new FormatException("QTY pattern not found in standard index 4.");
                }
            }
            catch (Exception ex)
            {
                Logger_1.WriteError($"Standard folder parsing failed for '{folderName}': {ex.Message}. Attempting fallback.");
                try
                {
                    string qtyPart = folderName
                        .Split(new[] { "QTY-" }, StringSplitOptions.None)
                        .ElementAtOrDefault(1)?
                        .Split(' ')
                        .FirstOrDefault();

                    if (int.TryParse(qtyPart, out int qty))
                    {
                        qtyink = qty / 1000;
                    }
                    else
                    {
                        qtyink = 0;
                        Logger_1.WriteError($"Fallback QTY parse failed. Defaulted qtyink to 0.");
                    }
                }
                catch (Exception fallbackEx)
                {
                    qtyink = 0;
                    Logger_1.WriteError($"Fallback extraction exception: {fallbackEx.Message}");
                }
            }

            string csvFile = "";
            try
            {
                csvFile = Path.Combine(parentFolder, $"Thales_Batch List_PO_{poNumber}_{circleFromFolder}_{qtyink}K.csv");
            }
            catch (Exception ex)
            {
                csvFile = "Thales_Batch_List_Default.csv";
                Logger_1.WriteError($"Error formatting CSV file path: {ex.Message}");
            }

            var sb = new StringBuilder();
            sb.AppendLine("Serial_no,Input_File_Name,Start_ICCID,End_ICCID,Start_IMSI,End_IMSI,Quantity,Circle,PO_Number,SKU,BatchNumber");

            int serial = 1;
            string[] cpdFiles = new string[0];

            try
            {
                if (Directory.Exists(labelFolder))
                {
                    cpdFiles = Directory.GetFiles(labelFolder, "*.CPD");
                }
            }
            catch (Exception ex)
            {
                Logger_1.WriteError($"Error fetching *.CPD files from '{labelFolder}': {ex.Message}");
            }

            total = cpdFiles.Length;

            for (int i = 0; i < cpdFiles.Length; i++)
            {
                string file = cpdFiles[i];
                string batchNumber = "";
                string inputFileName = "";
                string startICCID = "";
                string endICCID = "";
                string startIMSI = "";
                string endIMSI = "";
                int quantity = 0;
                string circle = "";
                string sku = "";

                string[] lines = new string[0];
                try
                {
                    lines = File.ReadAllLines(file);
                    batch_qty_CPD += Math.Max(0, lines.Length - 4);
                }
                catch (Exception ex)
                {
                    Logger_1.WriteError($"Error reading file '{file}': {ex.Message}");
                    continue;
                }

                // Parse Batch Number from header
                try
                {
                    if (lines.Length > 2)
                    {
                        string[] headerTokens = lines[2].Split(';');
                        if (headerTokens.Length > 104)
                        {
                            string[] batchParts = headerTokens[104].Split('_');
                            batchNumber = batchParts.Length > 3 ? batchParts[3] : "";
                        }
                    }
                }
                catch (Exception ex)
                {
                    batchNumber = "";
                    Logger_1.WriteError($"Invalid batchnumber in CPD file: '{file}' - {ex.Message}");
                    MessageBox.Show($"Invalid batchnumber in CPD file: {file}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (lines.Length <= 4)
                {
                    Logger_1.WriteError($"CPD file '{file}' has 4 or fewer lines. Skipping record extraction.");
                    continue;
                }

                // Parse Data Records safely
                try
                {
                    string[] first = lines[4].Split(';');
                    string[] last = lines[lines.Length - 1].Split(';');

                    inputFileName = Path.GetFileNameWithoutExtension(file);

                    // ICCID safe extraction
                    if (first.Length > 3 && !string.IsNullOrEmpty(first[3]))
                    {
                        startICCID = first[3].Length >= 19 ? first[3].Substring(0, 19) : first[3];
                    }
                    if (last.Length > 3 && !string.IsNullOrEmpty(last[3]))
                    {
                        endICCID = last[3].Length >= 19 ? last[3].Substring(0, 19) : last[3];
                    }

                    // IMSI safe extraction
                    if (first.Length > 4 && first[4].Length > 3)
                    {
                        startIMSI = first[4].Substring(3);
                    }
                    if (last.Length > 4 && last[4].Length > 3)
                    {
                        endIMSI = last[4].Substring(3);
                    }

                    quantity = lines.Length - 4;
                    circle = first.Length > 9 ? first[9] : "";
                    sku = first.Length > 7 ? first[7] : "";
                }
                catch (Exception ex)
                {
                    Logger_1.WriteError($"Error parsing field values inside CPD file '{file}': {ex.Message}");
                }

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
                int percent = 80 + (((i + 1) * 20) / (total > 0 ? total : 1));
                UpdateProgress(percent, $"Creating Batch List {i + 1}/{total}");
            }

            try
            {
                File.WriteAllText(csvFile, sb.ToString(), Encoding.UTF8);
                DataTable dataTable = ConvertCsvToDataTable(csvFile);
                SaveDataTableToExcel(dataTable, csvFile.Replace(".csv", ".xlsx"));
                UpdateProgress(100, "Completed Successfully");
                Logger_1.WriteInfo("Excel Created");
                Logger_1.WriteInfo("Tool Completed Successfully");
            }
            catch (Exception ex)
            {
                Logger_1.WriteError($"Error saving output CSV/Excel: {ex.Message}");
                MessageBox.Show($"Failed to generate final Excel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // --- STEP 3: Quantity Validation ---
            if (batch_qty_Folder != batch_qty_MCA || batch_qty_Folder != batch_qty_CPD)
            {
                string mismatchMsg = $"File data count mismatch after extraction.\n" +
                                     $"Folder QTY : {batch_qty_Folder}\n" +
                                     $"INPUT and MCA Files QTY : {batch_qty_MCA}\n" +
                                     $"CPD Files QTY: {batch_qty_CPD}";
                Logger_1.WriteError(mismatchMsg);
                MessageBox.Show(mismatchMsg, "Quantity Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }

            string successMsg = $"File count validation successful.\n" +
                                $".IN Files : {inCount}\n" +
                                $".TXT Files : {txtCount}\n" +
                                $".CPD Files : {cpdCount}\n\n" +
                                $"File data count matched after extraction.\n" +
                                $"Folder QTY : {batch_qty_Folder}\n" +
                                $"INPUT and MCA Files QTY : {batch_qty_MCA}\n" +
                                $"CPD Files QTY: {batch_qty_CPD}\n\n" +
                                "Batch card created successfully.";

            MessageBox.Show(successMsg);
            Logger_1.WriteInfo("Batch card created successfully.");

            process.Visible = true;
            textBox1.Text = "";
            textBox2.Text = "";
        }
        private void data_process()
        {

            DateTime now = DateTime.Now;
           // process.Visible = false;

            
            string inputFolder = Path.GetDirectoryName(textBox1.Text).Replace("_PGP", "_INPUT");
           // string inputFolder = Path.GetDirectoryName(filePath); // Extract folder path from file path
            string parentFolder = Directory.GetParent(inputFolder).FullName;
            int test = 1,total = 0;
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
                            string outputFolderName = Path.GetFileName(inputFolder).Replace("_INPUT", "_MCA");// + $" _{now.ToString("MMddyy_hhmm")}";

                            Logger_1.WriteInfo("Creating .mca files in folder: " + outputFolderName);
                            // Final output folder
                            //string outputFolder = Path.Combine(folderPath, $"Output_{now.ToString("MMddyy_hhmm")}");
                            string outputFolder = Path.Combine(parentFolder, outputFolderName);


                            if (!Directory.Exists(outputFolder))
                            {
                                Directory.CreateDirectory(outputFolder);
                            }
                            //movind script file into mca folder
                            
                            


                            string allFiles = string.Join(Environment.NewLine, fileNames); // Concatenate all file names with new lines
                            string headerTemplate = header;
                            string script_name = scriptname;
                            headerTemplate = headerTemplate.Replace("RIL_E37.00_A_GTO00B_D1579430D_ug_PERSO.txt", script_name);
                            // Display all file names in a message box
                            //MessageBox.Show(allFiles, "File Names in Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //foreach (string fileName in fileNames)
                            //{
                            total = fileNames.Length;
                            int done = 0;
                            string outputFilePath = "", fileNameWithoutExt = "", fileextension="", updatedHeader = "";
                            foreach (string fileName in fileNames)
                            {

                                try
                                {
                                    //Logger_1.WriteInfo("Creating MCA : " + Path.GetFileName(fileName));
                                    //string[] lines = File.ReadAllLines(fileName);
                                    IEnumerable<string> lines = File.ReadLines(fileName);
                                    batch_qty_MCA += lines.Count();
                                    outputFilePath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(fileName) + ".mca");


                                    fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName).Split('_')[0];
                                    fileextension = Path.GetFileName(fileName).Split('.')[1]; ;
                                    updatedHeader = headerTemplate.Replace("RILS3416", fileNameWithoutExt);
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

                                    //Console.WriteLine($"Processed: {fileNameWithoutExt}");


                                    
                                }
                                catch (Exception ex)
                                {
                                    // Handle the exception, for example, display an error message
                                   // MessageBox.Show($"Error creating Thales MCA file: {fileName}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    Logger_1.WriteInfo($"Error creating Thales MCA file: {outputFilePath}\n\nError message: {ex.Message}");
                                    MessageBox.Show($"Error creating Thales MCA file: {outputFilePath}\n\nError message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    Environment.Exit(0);
                                }
                                finally
                                {
                                    //richTextBox1.Text += $"{fileName}";
                                    //richTextBox1.Text += "\r\n";
                                    //richTextBox1.SelectionStart = richTextBox1.TextLength;
                                    //richTextBox1.ScrollToCaret();
                                    //richTextBox1.Refresh();
                                    //process.Visible = true;
                                    Logger_1.WriteInfo("Created MCA : " + Path.GetFileName(outputFilePath));
                                    int current = Interlocked.Increment(ref done);

                                    int percent = 40 + ((current * 40) / total);

                                    UpdateProgress(percent,$"Creating MCA {current}/{total}");
                                }
                            }

                            //}


                            //MessageBox.Show($"All Files Processed!!!!");
                        }
                        catch (Exception ex)
                        {
                            // Handle the exception, for example, display an error message
                            Logger_1.WriteError($"Error creating Thales MCA files: {ex.Message}");
                            MessageBox.Show($"Error creating Thales MCA files: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Environment.Exit(0 );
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
                    }


                }
            }

            parentFolder = Directory.GetParent(inputFolder).FullName;

            // Replace "_INPUT" with "_MCA"


            // Final output folder
            //string outputFolder = Path.Combine(folderPath, $"Output_{now.ToString("MMddyy_hhmm")}");


            Logger_1.WriteInfo("Generating Batch Excel");
            inputFolder = Path.Combine(parentFolder, Path.GetFileName(inputFolder).Replace("_INPUT", "_LABEL")); ;
            //inputFolder = @"C:\Your\Input\Folder";

            // Folder name example:
            // RIL GJ QPIN2606145 Data QTY-300000 SO-10524683.1_INPUT
            string folderName = new DirectoryInfo(inputFolder).Name;
            string[] folderParts = folderName.Split(' ');

            string circleFromFolder = folderParts[1];      // GJ
            string poNumber = folderParts[2];              // QPIN2606145
            int qtyink = 0;
            //int qtyink = int.Parse(folderParts[4].Split('-')[1]) / 1000;
            try
            {
                qtyink = int.Parse(folderParts[4].Split('-')[1]) / 1000;
            }
            catch
            {
                string qtyPart = folderName
                    .Split(new[] { "QTY-" }, StringSplitOptions.None)
                    .ElementAtOrDefault(1)?
                    .Split(' ')
                    .FirstOrDefault();

                if (int.TryParse(qtyPart, out int qty))
                {
                    qtyink = qty / 1000;
                }
            }
          
            string batchNumber = "";
            string csvFile = Path.Combine(parentFolder, $"Thales_Batch List_PO_{poNumber}_{circleFromFolder}_{qtyink}K.csv");

            var sb = new StringBuilder();

            // Header
            sb.AppendLine("Serial_no,Input_File_Name,Start_ICCID,End_ICCID,Start_IMSI,End_IMSI,Quantity,Circle,PO_Number,SKU,BatchNumber");

            int serial = 1;

            //foreach (string file in Directory.GetFiles(inputFolder, "*.CPD"))
            //{
            string[] cpdFiles = Directory.GetFiles(inputFolder, "*.CPD");

            total = cpdFiles.Length;

            for (int i = 0; i < cpdFiles.Length; i++)
            {
                
                string file = cpdFiles[i];
                string[] lines = File.ReadAllLines(file);
                batch_qty_CPD += lines.Count()-4;
                try
                {
                    batchNumber = "";
                    batchNumber = lines[2].Split(';')[104];
                    batchNumber = batchNumber.Split('_')[3];
                }
                catch
                // Skip invalid files
                {
                    batchNumber = "";
                    Logger_1.WriteError($"Invalid batchnumber in in cpd file : {file}");
                    MessageBox.Show($"Invalid batchnumber in in cpd file: {file}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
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

                
                sb.AppendLine(string.Join(",",serial.ToString("00000"),inputFileName,startICCID,endICCID,startIMSI,endIMSI,quantity,circle,poNumber,sku,batchNumber));

                serial++;
                int percent = 80 + (((i + 1) * 20) / total);

                UpdateProgress(percent,$"Creating Batch List {i + 1}/{total}");
            }

            File.WriteAllText(csvFile, sb.ToString(), Encoding.UTF8);

            DataTable dataTable = ConvertCsvToDataTable(csvFile);
            SaveDataTableToExcel(dataTable, csvFile.Replace(".csv", ".xlsx"));
            UpdateProgress(100, "Completed Successfully");
            Logger_1.WriteInfo("Excel Created");
           
            Logger_1.WriteInfo("Tool Completed Successfully");

            if (batch_qty_Folder != batch_qty_MCA || batch_qty_Folder != batch_qty_CPD)
            {
                MessageBox.Show(
                    $"File data count mismatch after extraction.\n" +
                    $"Folder QTY  : {batch_qty_Folder}\n" +
                    $"INPUT and MCA Files QTY : {batch_qty_MCA}\n" +
                    $"CPD Files QTY: {batch_qty_CPD}");
                Logger_1.WriteError($"File data count mismatch after extraction. .Folder QTY: {batch_qty_Folder}, INPUT and MCA Files QTY: {batch_qty_MCA}, CPD Files QTY: {batch_qty_CPD}");
                Environment.Exit(0);
            }
            //else { 
            //    MessageBox.Show($"File count validation successful.\n\n" +
            //        $".IN Files  : {inCount}\n" +
            //        $".TXT Files : {txtCount}\n" +
            //        $".CPD Files : {cpdCount}");

            //}

            MessageBox.Show($"File count validation successful.\n" +
                   $".IN Files  : {inCount}\n" +
                   $".TXT Files : {txtCount}\n" +
                   $".CPD Files : {cpdCount}\n\n"+
                   $"File data count matched after extraction.\n" +
                    $"Folder QTY  : {batch_qty_Folder}\n" +
                    $"INPUT and MCA Files QTY : {batch_qty_MCA}\n" +
                    $"CPD Files QTY: {batch_qty_CPD}\n\n" +
                   "Batch card created successfully.");
            //MessageBox.Show();
            Logger_1.WriteError($"File data count match after extraction. .Folder QTY: {batch_qty_Folder}, INPUT and MCA Files QTY: {batch_qty_MCA}, CPD Files QTY: {batch_qty_CPD}");
            process.Visible = true;
            textBox1.Text = "";
            textBox2.Text = "";
        }
        public static void DecryptFile(string inputFileName, string outputFileName, string privateKeyFile, string passPhrase)
        {
            try
            {

                using (Stream input = File.OpenRead(inputFileName))
                using (Stream keyIn = File.OpenRead(privateKeyFile))
                {
                    Decrypt(input, outputFileName, keyIn, passPhrase.ToCharArray());
                }
                Logger_1.WriteInfo("Decryption Successful");
            }
            catch (Exception ex)
            {
                Logger_1.WriteError("Error decrypting file: " + inputFileName + " - " + ex.Message);
                MessageBox.Show($"Error decrypting file: {inputFileName} - {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
                throw;
            } 
        }

        private static void Decrypt(Stream inputStream,string outputFileName, Stream privateKeyStream,char[] passwd)
        {
            inputStream = PgpUtilities.GetDecoderStream(inputStream);

            PgpObjectFactory pgpF = new PgpObjectFactory(inputStream);

            PgpEncryptedDataList enc;

            PgpObject o = pgpF.NextPgpObject();

            if (o is PgpEncryptedDataList)
                enc = (PgpEncryptedDataList)o;
            else
                enc = (PgpEncryptedDataList)pgpF.NextPgpObject();

            PgpPrivateKey sKey = null;
            PgpPublicKeyEncryptedData pbe = null;

            PgpSecretKeyRingBundle pgpSec =
                new PgpSecretKeyRingBundle(
                    PgpUtilities.GetDecoderStream(privateKeyStream));

            foreach (PgpPublicKeyEncryptedData pked in enc.GetEncryptedDataObjects())
            {
                sKey = FindSecretKey(pgpSec, pked.KeyId, passwd);

                if (sKey != null)
                {
                    pbe = pked;
                    break;
                }
            }

            if (sKey == null)
                throw new ArgumentException("Secret key not found.");

            Stream clear = pbe.GetDataStream(sKey);

            PgpObjectFactory plainFact = new PgpObjectFactory(clear);

            PgpObject message = plainFact.NextPgpObject();

            if (message is PgpCompressedData)
            {
                PgpCompressedData cData = (PgpCompressedData)message;

                PgpObjectFactory of =
                    new PgpObjectFactory(cData.GetDataStream());

                message = of.NextPgpObject();
            }

            if (message is PgpLiteralData)
            {
                PgpLiteralData ld = (PgpLiteralData)message;

                using (Stream unc = ld.GetInputStream())
                using (Stream fOut = File.Create(outputFileName))
                {
                    Streams.PipeAll(unc, fOut);
                }
            }
            else
            {
                throw new PgpException("Unexpected message type.");
            }

            if (pbe.IsIntegrityProtected() && !pbe.Verify())
                throw new PgpException("Integrity check failed.");
        }

        private void Thales_DG_Tool_1_Load(object sender, EventArgs e)
        {

        }

        private static PgpPrivateKey FindSecretKey(PgpSecretKeyRingBundle pgpSec,long keyId,char[] pass)
        {
            PgpSecretKey pgpSecKey = pgpSec.GetSecretKey(keyId);

            if (pgpSecKey == null)
                return null;

            return pgpSecKey.ExtractPrivateKey(pass);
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
                Logger_1.WriteError($"Error while converting into excel: {ex.Message}");
                MessageBox.Show($"Error while converting into excel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }
    }
    public static class Logger_1
    {
        private static readonly object _lock = new object();
        private static string _logFile;

        public static void Initialize()
        {
            string folder = Path.Combine(Application.StartupPath, "Logs", DateTime.Now.ToString("yyyy-MM-dd"));

            Directory.CreateDirectory(folder);

            _logFile = Path.Combine(folder, DateTime.Now.ToString("HH-mm-ss") + ".log");

            WriteInfo("=================================================");
            WriteInfo("Thales DG Tool Started");
            WriteInfo("=================================================");
        }

        public static void WriteInfo(string message)
        {
            Write("INFO", message);
        }

        public static void WriteWarning(string message)
        {
            Write("WARN", message);
        }

        public static void WriteError(string message)
        {
            Write("ERROR", message);
        }

        public static void WriteException(Exception ex)
        {
            Write("ERROR",
                ex.Message +
                Environment.NewLine +
                ex.StackTrace);
        }

        private static void Write(string level, string message)
        {
            lock (_lock)
            {
                File.AppendAllText(_logFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}");
            }
        }
    }
}
