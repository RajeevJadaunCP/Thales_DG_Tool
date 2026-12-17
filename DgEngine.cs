using ClosedXML.Excel;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Utilities.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Card_Perso_Data_Processing_Tool
{
    // ---------------------------------------------------------------------
    //  Errors that we raise on purpose. The message is safe to show to the
    //  operator as-is. Anything else is a real bug / unexpected crash.
    // ---------------------------------------------------------------------
    public class DgException : Exception
    {
        public DgException(string message) : base(message) { }
        public DgException(string message, Exception inner) : base(message, inner) { }
    }

    public enum BatchRowMode
    {
        /// <summary>One row per .mca file (IDC05281_COLORPLAST_DATA.00 ... .04 = 5 rows).</summary>
        PerMcaFile = 0,
        /// <summary>One row per .cpd file (IDC05281 = 1 row covering all its .mca files).</summary>
        PerCpdFile = 1
    }

    public class DgProgress
    {
        public int Percent { get; private set; }
        public string Status { get; private set; }

        public DgProgress(int percent, string status)
        {
            Percent = percent < 0 ? 0 : (percent > 100 ? 100 : percent);
            Status = status ?? "";
        }
    }

    public class DgOptions
    {
        public string PgpFolder { get; set; }        // folder that holds the *.pgp files (must contain _PGP)
        public string ScriptZipPath { get; set; }    // full path of the script .zip
        public string Customer { get; set; }         // THALES JIO / THALES VODA M2M / THALES VODA QUARTER
        public string PrivateKeyFile { get; set; }   // PGP secret key ring file
        public string KeyPassword { get; set; }
        public string HeaderTemplate { get; set; }   // uses {LOT}, {EXT}, {SCRIPT} tokens

        /// <summary>How many rows the batch list should have.</summary>
        public BatchRowMode RowMode { get; set; }

        // --- where ICCID / IMSI sit inside an MCA data line -----------------
        // line -> split by ','  -> take McaIdColumn
        //      -> split by ' '  -> McaIccidToken / McaImsiToken
        //      -> nibble swap
        public int McaIdColumn { get; set; }
        public int McaIccidToken { get; set; }
        public int McaImsiToken { get; set; }

        /// <summary>ICCID in MCA and CPD are different lengths, so only this
        /// many digits from the left are kept on both sides.</summary>
        public int IccidCompareLength { get; set; }

        public int BatchNumberToken { get; set; }

        public int BatchNumberLine { get; set; }

        /// <summary>Extra digits sitting on the MCA IMSI that the CPD IMSI
        /// does not have. Removed from the front, or from the end if that is
        /// where they are.</summary>
        public string McaImsiStrip { get; set; }

        /// <summary>The customer profile this run belongs to (see DgProfiles).</summary>
        public DgProfile Profile { get; set; }

        public DgOptions()
        {
            HeaderTemplate = DgEngine.DefaultHeaderTemplate;
            RowMode = BatchRowMode.PerMcaFile;
            McaIdColumn = 7;
            McaIccidToken = 0;
            McaImsiToken = 1;
            IccidCompareLength = 19;
            McaImsiStrip = "809";
        }

        /// <summary>
        /// Takes the customer name and the MCA ICCID / IMSI positions from the
        /// profile, so a new customer only needs a new entry in DgProfiles.
        /// </summary>
        public void ApplyProfile(DgProfile profile)
        {
            if (profile == null) return;

            Profile = profile;
            Customer = profile.Name;
            McaIdColumn = profile.McaIdColumn;
            McaIccidToken = profile.McaIccidToken;
            McaImsiToken = profile.McaImsiToken;

            if (profile.IccidCompareLength > 0) IccidCompareLength = profile.IccidCompareLength;
            McaImsiStrip = profile.McaImsiStrip;
            BatchNumberToken = profile.BatchNumberToken;
            BatchNumberLine = profile.BatchNumberLine;
        }
    }

    public class DgResult
    {
        public int PgpFiles { get; set; }
        public int ExpectedFromNames { get; set; }   // 0 = naming check not applicable
        public int InFiles { get; set; }
        public int TxtFiles { get; set; }
        public int CpdFiles { get; set; }
        public int McaFiles { get; set; }

        public string ProfileName { get; set; }

        public long FolderQty { get; set; }          // -1 = not found in folder name
        public long McaQty { get; set; }             // records written into .mca files
        public long CpdQty { get; set; }             // records read from .cpd files

        public int UniqueIccids { get; set; }
        public int UniqueImsis { get; set; }
        public string IdCheckMessage { get; set; }

        public string InputFolder { get; set; }
        public string LabelFolder { get; set; }
        public string McaFolder { get; set; }
        public string CsvFile { get; set; }
        public string ExcelFile { get; set; }
        public string ScriptName { get; set; }

        public List<string> Warnings { get; private set; }

        public DgResult()
        {
            Warnings = new List<string>();
            FolderQty = -1;
            IdCheckMessage = "not checked";
        }
    }

    public class PgpNameCheck
    {
        public bool Ok { get; set; }
        public string Error { get; set; }
        public int ExpectedCount { get; set; }

        /// <summary>The profile these PGP files belong to, found from the file name.</summary>
        public DgProfile Profile { get; set; }
    }

    /// <summary>
    /// All the real work lives here. No UI, no MessageBox, no Environment.Exit.
    /// It either finishes and returns a DgResult, or throws a DgException
    /// that the form shows to the operator.
    /// </summary>
    public static class DgEngine
    {
        public const string DefaultHeaderTemplate =
            @"FILEMK\\ProductName=""MTF-032""JobDir=""D:\SYL\Gemalto\MTF-032\""CONFIG=""D:\SYL\ProductionData\ProductionSetup\{LOT}_COLORPLAST_DATA.{EXT}.INI""VARIABLE=""{LOT}_COLORPLAST_FORMAT.{EXT}.TXT""DATAINTERCEPTION=""RIL_RELIANCE_INDUSTRIES_LIMITED_3290.MDF""SCRIPT=""{SCRIPT}""MASTERKEY=""GTODecryptData.dll""TESTERNUMBER=""002"",EQUIPMENTNUMBER=""003"",LOTNAME=""{LOT}_COLORPLAST_DATA.{EXT}"",CHIPREF=""COLORPLAST"",NVMSIZE=""@"",SUPITEM=""@"",SITENAME=""COLORPLAST"",TESTER=""002""";

        // The lot range sits at the END of the name, after the job details:
        // IDC_C1148465C_TP01.10514511.2.1.371090_IDC_05281_05288_01.zip.pgp
        //                                        ^^^^^^^^^^^^^^^^^^^^^^^^^
        //private static readonly Regex PgpNameRegex = new Regex(
        //    @"(?:^|_)(?:RIL_|HES_H|IDC_)(?<start>\d+)_(?:U|H)?(?<end>\d+)_(?<seq>\d{2})\.zip\.pgp$",
        //    RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex PgpNameRegex = new Regex(
    @"(?:^|_)(?:RIL_|HES_|IDC_)(?<startPrefix>[A-Z]?)(?<start>\d+)_(?<endPrefix>[A-Z]?)(?<end>\d+)_(?<seq>\d{2})\.zip\.pgp$",
    RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Machine files are written with CRLF and a bare CR after every data
        // line, exactly like the old tool. Do not "tidy" this up.
        private static readonly Encoding NoBomUtf8 = new UTF8Encoding(false);

        private const int MaxReportedDifferences = 10;

        // =================================================================
        //  FILE NAME VALIDATION (used by Browse, and again before running)
        // =================================================================
        /// <param name="profile">
        /// The profile the operator picked. Pass null to let the file names
        /// decide which profile it is.
        /// </param>
        public static PgpNameCheck CheckPgpFileNames(string folder, DgProfile profile)
        {
            var check = new PgpNameCheck { Ok = true, ExpectedCount = 0 };

            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            {
                check.Ok = false;
                check.Error = "Folder not found:\n" + folder;
                return check;
            }

            string[] files = GetFilesByExtension(folder, ".pgp");
            if (files.Length == 0)
            {
                check.Ok = false;
                check.Error = "No .pgp files found in:\n" + folder;
                return check;
            }

            Array.Sort(files, StringComparer.OrdinalIgnoreCase);

            // Which customer do these files belong to?
            DgProfile fromFiles = DgProfiles.ByPgpFileName(Path.GetFileName(files[0]));
            if (profile == null) profile = fromFiles;

            if (profile == null)
            {
                check.Ok = false;
                check.Error = "These PGP files do not belong to any profile.\n\n" +
                              "File : " + Path.GetFileName(files[0]) + "\n\n" +
                              "The name should start with one of: " + DgProfiles.PrefixList();
                return check;
            }

            check.Profile = profile;

            // Every file must belong to the selected customer.
            foreach (string file in files)
            {
                string name = Path.GetFileName(file);

                if (name.IndexOf("copy", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    check.Ok = false;
                    check.Error = "Remove copied/duplicate file before processing:\n" + name;
                    return check;
                }

                if (!name.StartsWith(profile.FilePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    check.Ok = false;
                    check.Error = "This file does not belong to " + profile.Name + ":\n" + name + "\n\n" +
                                  profile.Name + " files start with " + profile.FilePrefix +
                                  (fromFiles != null && fromFiles != profile
                                      ? "\n\nThese files look like " + fromFiles.Name + "."
                                      : "");
                    return check;
                }
            }

            // Range and 01,02,03 sequence check - can be switched off per profile.
            if (!profile.ValidateFileNames) return check;

            int startRange = -1, endRange = -1;
            var seen = new Dictionary<int, string>();

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);

                Match m = PgpNameRegex.Match(name);
                if (!m.Success)
                {
                    check.Ok = false;
                    check.Error = "Invalid file name format:\n" + name;
                    return check;
                }

                int start, end, seq;
                if (!int.TryParse(m.Groups["start"].Value, out start) ||
                    !int.TryParse(m.Groups["end"].Value, out end) ||
                    !int.TryParse(m.Groups["seq"].Value, out seq))
                {
                    check.Ok = false;
                    check.Error = "Numbers in file name could not be read:\n" + name;
                    return check;
                }

                if (startRange == -1)
                {
                    startRange = start;
                    endRange = end;
                }
                else if (start != startRange || end != endRange)
                {
                    check.Ok = false;
                    check.Error = "Range mismatch in file:\n" + name +
                                  "\n\nExpected range: " + startRange + " - " + endRange;
                    return check;
                }

                if (seen.ContainsKey(seq))
                {
                    check.Ok = false;
                    check.Error = string.Format("Duplicate sequence {0:00}:\n{1}\n{2}", seq, seen[seq], name);
                    return check;
                }
                seen.Add(seq, name);
            }

            if (endRange < startRange)
            {
                check.Ok = false;
                check.Error = "End range is smaller than start range in the file names.";
                return check;
            }

            check.ExpectedCount = endRange - startRange + 1;

            for (int i = 1; i <= seen.Count; i++)
            {
                if (!seen.ContainsKey(i))
                {
                    check.Ok = false;
                    check.Error = string.Format("Missing file sequence: {0:00}", i);
                    return check;
                }
            }

            return check;
        }

        // =================================================================
        //  MAIN RUN
        // =================================================================
        public static DgResult Run(DgOptions o, IProgress<DgProgress> progress, CancellationToken ct)
        {
            if (o == null) throw new ArgumentNullException("o");

            var result = new DgResult();

            // ---------- 0. sanity checks ----------------------------------
            Report(progress, 0, "Checking inputs");

            if (string.IsNullOrWhiteSpace(o.PgpFolder) || !Directory.Exists(o.PgpFolder))
                throw new DgException("PGP folder not found:\n" + o.PgpFolder);

            if (string.IsNullOrWhiteSpace(o.ScriptZipPath) || !File.Exists(o.ScriptZipPath))
                throw new DgException("Script file not found:\n" + o.ScriptZipPath);

            if (string.IsNullOrWhiteSpace(o.PrivateKeyFile) || !File.Exists(o.PrivateKeyFile))
                throw new DgException("PGP key file not found:\n" + o.PrivateKeyFile +
                                      "\n\nCheck 'keyfolder' in App.config.");

            if (o.KeyPassword == null)
                throw new DgException("PGP key password is not configured.\nCheck 'keypassword' in App.config.");

            // Fall back to looking the profile up by name, so an older caller
            // that only sets Customer still works.
            if (o.Profile == null) o.ApplyProfile(DgProfiles.ByName(o.Customer));

            if (o.Profile == null)
                throw new DgException("Please select a customer.");

            string pgpFolderName = new DirectoryInfo(o.PgpFolder).Name;
            if (pgpFolderName.IndexOf("_PGP", StringComparison.OrdinalIgnoreCase) < 0)
                throw new DgException("The selected folder name must contain _PGP.\n\nSelected folder: " + pgpFolderName);

            string[] pgpFiles = GetFilesByExtension(o.PgpFolder, ".pgp");
            if (pgpFiles.Length == 0)
                throw new DgException("No .pgp files found in:\n" + o.PgpFolder);

            Array.Sort(pgpFiles, StringComparer.OrdinalIgnoreCase);
            result.PgpFiles = pgpFiles.Length;

            PgpNameCheck nameCheck = CheckPgpFileNames(o.PgpFolder, o.Profile);
            if (!nameCheck.Ok)
                throw new DgException(nameCheck.Error);
            result.ExpectedFromNames = nameCheck.ExpectedCount;
            result.ProfileName = o.Profile.Name;

            // The script is usually the one listed for this customer.
            if (!string.IsNullOrEmpty(o.Profile.ScriptZipName) &&
                !string.Equals(Path.GetFileName(o.ScriptZipPath), o.Profile.ScriptZipName,
                               StringComparison.OrdinalIgnoreCase))
            {
                string msg = "Script used is " + Path.GetFileName(o.ScriptZipPath) +
                             ", but " + o.Profile.Name + " normally uses " + o.Profile.ScriptZipName + ".";
                result.Warnings.Add(msg);
                Logger_1.WriteWarning(msg);
            }

            // ---------- 1. folders ----------------------------------------
            string parent = Directory.GetParent(o.PgpFolder).FullName;
            result.InputFolder = Path.Combine(parent, ReplaceInName(pgpFolderName, "_PGP", "_INPUT"));
            result.LabelFolder = Path.Combine(parent, ReplaceInName(pgpFolderName, "_PGP", "_LABEL"));
            result.McaFolder = Path.Combine(parent, ReplaceInName(pgpFolderName, "_PGP", "_MCA"));

            CreateFolder(result.InputFolder);
            CreateFolder(result.LabelFolder);
            CreateFolder(result.McaFolder);

            Logger_1.WriteInfo("Customer      : " + o.Customer + "  (files start with " + o.Profile.FilePrefix + ")");
            Logger_1.WriteInfo("MCA ID field  : column " + o.McaIdColumn +
                              ", ICCID token " + o.McaIccidToken +
                              ", IMSI token " + o.McaImsiToken);
            Logger_1.WriteInfo("Batch rows    : " + o.RowMode);
            Logger_1.WriteInfo("PGP folder    : " + o.PgpFolder);
            Logger_1.WriteInfo("Script        : " + o.ScriptZipPath);
            Logger_1.WriteInfo("INPUT folder  : " + result.InputFolder);
            Logger_1.WriteInfo("LABEL folder  : " + result.LabelFolder);
            Logger_1.WriteInfo("MCA folder    : " + result.McaFolder);

            WarnIfFolderNotEmpty(result.InputFolder, result);
            WarnIfFolderNotEmpty(result.LabelFolder, result);
            WarnIfFolderNotEmpty(result.McaFolder, result);

            // ---------- 2. script ------------------------------------------
            ct.ThrowIfCancellationRequested();
            Report(progress, 3, "Copying script files");
            result.ScriptName = DeployScript(o.ScriptZipPath, result.InputFolder);
            if (string.IsNullOrEmpty(result.ScriptName))
                throw new DgException("No *PERSO.TXT script found inside:\n" + o.ScriptZipPath);
            Logger_1.WriteInfo("Perso script  : " + result.ScriptName);

            // ---------- 3. decrypt + extract --------------------------------
            DecryptAndExtractAll(o, pgpFiles, result, progress, ct);   //  5% -> 45%

            // ---------- 4. file count check ---------------------------------
            if (result.InFiles == 0)
                throw new DgException("No .in files were produced. Nothing to process.");

            // Every .in file has its own .txt file.
            if (result.InFiles != result.TxtFiles)
            {
                throw new DgException(
                    "File count mismatch after extraction.\n\n" +
                    ".IN  files : " + result.InFiles + "\n" +
                    ".TXT files : " + result.TxtFiles);
            }

            // One .cpd file per lot. A lot can hold several .in files
            // (IDC05281 has .00 to .04), so .in is NOT compared here.
            if (result.ExpectedFromNames > 0 && result.CpdFiles != result.ExpectedFromNames)
            {
                throw new DgException(
                    "CPD file count does not match the PGP file names.\n\n" +
                    ".CPD files              : " + result.CpdFiles + "\n" +
                    "Expected from PGP names : " + result.ExpectedFromNames + "\n\n" +
                    ".IN files : " + result.InFiles + "\n" +
                    ".TXT files : " + result.TxtFiles);
            }

            // ---------- 5. MCA files ----------------------------------------
            GenerateMcaFiles(o, result, progress, ct);                 // 45% -> 70%

            // ---------- 6. batch list + ICCID/IMSI cross check --------------
            BuildBatchList(o, result, progress, ct);                   // 70% -> 99%

            // ---------- 7. quantity reconciliation --------------------------
            result.FolderQty = ReadQtyFromFolderName(pgpFolderName);
            if (result.FolderQty < 0)
            {
                result.Warnings.Add("QTY- not found in the folder name, so the folder quantity check was skipped.");
                if (result.McaQty != result.CpdQty)
                    throw new DgException(BuildQtyMismatchMessage(result));
            }
            else if (result.FolderQty != result.McaQty || result.FolderQty != result.CpdQty)
            {
                throw new DgException(BuildQtyMismatchMessage(result));
            }

            Report(progress, 100, "Completed successfully");
            Logger_1.WriteInfo("Tool completed successfully");
            return result;
        }

        // =================================================================
        //  STEP HELPERS
        // =================================================================
        private static string DeployScript(string scriptZip, string inputFolder)
        {
            string temp = NewTempFolder();
            string persoName = null;
            try
            {
                try
                {
                    ZipFile.ExtractToDirectory(scriptZip, temp);
                }
                catch (Exception ex)
                {
                    throw new DgException("Could not open the script zip:\n" + scriptZip + "\n\n" + ex.Message, ex);
                }

                foreach (string file in Directory.GetFiles(temp, "*.*", SearchOption.AllDirectories))
                {
                    string dest = Path.Combine(inputFolder, Path.GetFileName(file));
                    CopyOver(file, dest);

                    if (Path.GetFileName(file).IndexOf("PERSO.TXT", StringComparison.OrdinalIgnoreCase) >= 0)
                        persoName = Path.GetFileName(file);

                    Logger_1.WriteInfo("Script file copied : " + Path.GetFileName(file));
                }
            }
            finally
            {
                SafeDeleteFolder(temp);
            }
            return persoName;
        }

        private static void DecryptAndExtractAll(DgOptions o, string[] pgpFiles, DgResult result,
                                                 IProgress<DgProgress> progress, CancellationToken ct)
        {
            int done = 0;
            foreach (string pgpFile in pgpFiles)
            {
                ct.ThrowIfCancellationRequested();

                string temp = NewTempFolder();
                string zipPath = Path.Combine(temp, Path.GetFileNameWithoutExtension(pgpFile));
                string extractFolder = Path.Combine(temp, "x");

                try
                {
                    Logger_1.WriteInfo("Decrypting : " + Path.GetFileName(pgpFile));
                    DecryptFile(pgpFile, zipPath, o.PrivateKeyFile, o.KeyPassword);

                    Directory.CreateDirectory(extractFolder);
                    try
                    {
                        ZipFile.ExtractToDirectory(zipPath, extractFolder);
                    }
                    catch (Exception ex)
                    {
                        throw new DgException("Decrypted file is not a valid zip:\n" +
                                              Path.GetFileName(pgpFile) + "\n\n" + ex.Message, ex);
                    }

                    foreach (string file in Directory.GetFiles(extractFolder, "*.*", SearchOption.AllDirectories))
                    {
                        string ext = Path.GetExtension(file).ToLowerInvariant();

                        if (ext == ".in" || ext == ".txt")
                        {
                            CopyOver(file, Path.Combine(result.InputFolder, Path.GetFileName(file)));
                            if (ext == ".in") result.InFiles++; else result.TxtFiles++;
                        }
                        else if (ext == ".cpd")
                        {
                            CopyOver(file, Path.Combine(result.LabelFolder, Path.GetFileName(file)));
                            result.CpdFiles++;
                        }
                        else
                        {
                            Logger_1.WriteWarning("Ignored unexpected file : " + Path.GetFileName(file));
                        }
                    }
                }
                catch (DgException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new DgException("Error while processing:\n" + Path.GetFileName(pgpFile) +
                                          "\n\n" + ex.Message, ex);
                }
                finally
                {
                    SafeDeleteFolder(temp);   // decrypted data never stays on disk
                }

                done++;
                Report(progress, 5 + (done * 40) / pgpFiles.Length,
                       string.Format("Decrypting {0}/{1}", done, pgpFiles.Length));
            }
        }

        private static void GenerateMcaFiles(DgOptions o, DgResult result,
                                             IProgress<DgProgress> progress, CancellationToken ct)
        {
            string[] inFiles = GetFilesByExtension(result.InputFolder, ".in");
            Array.Sort(inFiles, StringComparer.OrdinalIgnoreCase);

            if (inFiles.Length == 0)
                throw new DgException("No .in files found in:\n" + result.InputFolder);

            string template = string.IsNullOrEmpty(o.HeaderTemplate) ? DefaultHeaderTemplate : o.HeaderTemplate;
            template = template.Replace("{SCRIPT}", result.ScriptName);

            int done = 0;
            foreach (string inFile in inFiles)
            {
                ct.ThrowIfCancellationRequested();

                string outFile = Path.Combine(result.McaFolder,
                                              Path.GetFileNameWithoutExtension(inFile) + ".mca");
                try
                {
                    string baseName = Path.GetFileNameWithoutExtension(inFile);          // NAME_XXX.00
                    string lot = baseName.Split('_')[0];                                  // NAME
                    string[] dotParts = Path.GetFileName(inFile).Split('.');
                    string ext = dotParts.Length > 2 ? dotParts[dotParts.Length - 2] : "00";

                    if (string.IsNullOrWhiteSpace(lot))
                        throw new DgException("Could not read the lot name from:\n" + Path.GetFileName(inFile));

                    string header = template.Replace("{LOT}", lot).Replace("{EXT}", ext);

                    long rows = 0;
                    using (var reader = new StreamReader(inFile))
                    using (var writer = new StreamWriter(outFile, false, NoBomUtf8))
                    {
                        writer.NewLine = "\r\n";
                        writer.WriteLine(header);

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            line = line.TrimEnd('\r', '\n');
                            if (line.Length == 0) continue;
                            writer.Write(line + "\r");
                            writer.WriteLine();
                            rows++;
                        }
                    }
                    result.McaQty += rows;
                    result.McaFiles++;
                    Logger_1.WriteInfo("Created MCA : " + Path.GetFileName(outFile) + "  (" + rows + " records)");
                }
                catch (DgException)
                {
                    SafeDeleteFile(outFile);
                    throw;
                }
                catch (Exception ex)
                {
                    SafeDeleteFile(outFile);   // never leave a half written machine file
                    throw new DgException("Error creating MCA file:\n" + outFile + "\n\n" + ex.Message, ex);
                }

                done++;
                Report(progress, 45 + (done * 25) / inFiles.Length,
                       string.Format("Creating MCA {0}/{1}", done, inFiles.Length));
            }
        }

        // =================================================================
        //  BATCH LIST  (ICCID / IMSI now come from the .mca files)
        // =================================================================
        private sealed class CpdInfo
        {
            public string Key;              // IDC05281
            public string FilePath;
            public string BatchNumber;
            public string Circle;
            public string Sku;
            public int RecordCount;
        }

        private sealed class McaInfo
        {
            public string Key;              // IDC05281
            public string FileName;         // IDC05281_COLORPLAST_DATA.00
            public string FilePath;
            public int Order;               // 0,1,2... taken from .00 .01 .02
            public string FirstIccid, LastIccid, FirstImsi, LastImsi;
            public int RecordCount;
        }

        private static void BuildBatchList(DgOptions o, DgResult result,
                                           IProgress<DgProgress> progress, CancellationToken ct)
        {
            // ---------- names for the output files -------------------------
            string folderName = new DirectoryInfo(result.LabelFolder).Name;
            string circle, poNumber;
            long qty;
            ParseFolderInfo(folderName, result, out circle, out poNumber, out qty);

            long qtyK = qty > 0 ? qty / 1000 : 0;
            string baseName = string.Format("Thales_Batch List_PO_{0}_{1}_{2}K",
                                            SafeName(poNumber), SafeName(circle), qtyK);

            string parent = Directory.GetParent(result.LabelFolder).FullName;
            result.CsvFile = Path.Combine(parent, baseName + ".csv");
            result.ExcelFile = Path.Combine(parent, baseName + ".xlsx");

            // ---------- 1. read every CPD (batch no, circle, sku, ids) ------
            Report(progress, 70, "Reading CPD files");

            string[] cpdFiles = GetFilesByExtension(result.LabelFolder, ".cpd");
            Array.Sort(cpdFiles, StringComparer.OrdinalIgnoreCase);
            if (cpdFiles.Length == 0)
                throw new DgException("No .CPD files found in:\n" + result.LabelFolder);

            var cpdIccids = new IdSet();
            var cpdImsis = new IdSet();
            var cpdByKey = new Dictionary<string, CpdInfo>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < cpdFiles.Length; i++)
            {
                ct.ThrowIfCancellationRequested();

                CpdInfo info = ReadCpdFile(cpdFiles[i], o, cpdIccids, cpdImsis);
                if (cpdByKey.ContainsKey(info.Key))
                    throw new DgException("Two CPD files have the same name key '" + info.Key + "'.");

                cpdByKey.Add(info.Key, info);
                result.CpdQty += info.RecordCount;

                Report(progress, 70 + ((i + 1) * 10) / cpdFiles.Length,
                       string.Format("Reading CPD {0}/{1}", i + 1, cpdFiles.Length));
            }

            // ---------- 2. read every MCA (first/last ICCID + IMSI) ---------
            string[] mcaFiles = GetFilesByExtension(result.McaFolder, ".mca");
            if (mcaFiles.Length == 0)
                throw new DgException("No .mca files found in:\n" + result.McaFolder);

            var mcaIccids = new IdSet();
            var mcaImsis = new IdSet();
            var mcaList = new List<McaInfo>();
            long mcaRecords = 0;

            for (int i = 0; i < mcaFiles.Length; i++)
            {
                ct.ThrowIfCancellationRequested();

                McaInfo info = ReadMcaFile(mcaFiles[i], o, mcaIccids, mcaImsis);
                mcaList.Add(info);
                mcaRecords += info.RecordCount;

                Report(progress, 80 + ((i + 1) * 12) / mcaFiles.Length,
                       string.Format("Reading MCA {0}/{1}", i + 1, mcaFiles.Length));
            }

            if (mcaRecords != result.McaQty)
                throw new DgException("MCA files could not be read back correctly.\n\n" +
                                      "Records written : " + result.McaQty + "\n" +
                                      "Records read    : " + mcaRecords);

            // ---------- 3. link every MCA to its CPD ------------------------
            // IDC05281_COLORPLAST_DATA.00.mca  ->  IDC05281.CPD
            var groups = mcaList
                .GroupBy(m => m.Key, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var missingCpd = groups.Where(g => !cpdByKey.ContainsKey(g.Key))
                                   .Select(g => g.Key).ToList();
            if (missingCpd.Count > 0)
                throw new DgException("No CPD file found for these MCA lots:\n\n" +
                                      string.Join("\n", missingCpd.Take(MaxReportedDifferences)));

            var mcaKeys = new HashSet<string>(groups.Select(g => g.Key), StringComparer.OrdinalIgnoreCase);
            var missingMca = cpdByKey.Keys.Where(k => !mcaKeys.Contains(k)).ToList();
            if (missingMca.Count > 0)
                throw new DgException("No MCA file found for these CPD files:\n\n" +
                                      string.Join("\n", missingMca.Take(MaxReportedDifferences)));

            // ---------- 4. build the rows -----------------------------------
            Report(progress, 93, "Building batch list");

            var headers = new[]
            {
                "Serial_no","Input_File_Name","Start_ICCID","End_ICCID","Start_IMSI","End_IMSI",
                "Quantity","Circle","PO_Number","SKU","BatchNumber"
            };
            var rows = new List<string[]>();
            int serial = 1;

            foreach (var group in groups)
            {
                CpdInfo cpd = cpdByKey[group.Key];

                // Batch number is never allowed to be blank.
                if (string.IsNullOrWhiteSpace(cpd.BatchNumber))
                    throw new DgException("Batch number is blank in CPD file:\n" + Path.GetFileName(cpd.FilePath));

                var lots = group.OrderBy(m => m.Order)
                                .ThenBy(m => m.FileName, StringComparer.OrdinalIgnoreCase)
                                .ToList();

                if (o.RowMode == BatchRowMode.PerCpdFile)
                {
                    McaInfo firstLot = lots.First();
                    McaInfo lastLot = lots.Last();

                    rows.Add(new[]
                    {
                        serial.ToString("00000"),
                        Path.GetFileNameWithoutExtension(cpd.FilePath),
                        firstLot.FirstIccid, lastLot.LastIccid,
                        firstLot.FirstImsi,  lastLot.LastImsi,
                        lots.Sum(m => m.RecordCount).ToString(),
                        circle, poNumber, cpd.Sku, cpd.BatchNumber
                    });
                    serial++;
                }
                else
                {
                    foreach (McaInfo lot in lots)
                    {
                        rows.Add(new[]
                        {
                            serial.ToString("00000"),
                            lot.FileName,
                            lot.FirstIccid, lot.LastIccid,
                            lot.FirstImsi,  lot.LastImsi,
                            lot.RecordCount.ToString(),
                            circle, poNumber, cpd.Sku, cpd.BatchNumber
                        });
                        serial++;
                    }
                }
            }

            // ---------- 5. do MCA and CPD hold the same cards? --------------
            Report(progress, 96, "Matching ICCID / IMSI");
            CompareIds(result, mcaIccids, cpdIccids, mcaImsis, cpdImsis);

            result.UniqueIccids = mcaIccids.Count;
            result.UniqueImsis = mcaImsis.Count;
            result.IdCheckMessage = string.Format("{0} ICCID and {1} IMSI matched in MCA and CPD",
                                                  mcaIccids.Count, mcaImsis.Count);
            Logger_1.WriteInfo(result.IdCheckMessage);

            // ---------- 6. write the files ----------------------------------
            WriteCsv(result.CsvFile, headers, rows);
            WriteExcel(result.ExcelFile, headers, rows);
            Logger_1.WriteInfo("Batch list created : " + result.ExcelFile + "  (" + rows.Count + " rows)");
            Report(progress, 99, "Batch list created");
        }

        private static CpdInfo ReadCpdFile(string file, DgOptions o, IdSet iccids, IdSet imsis)
        {
            string[] lines;
            try
            {
                lines = File.ReadAllLines(file);
            }
            catch (Exception ex)
            {
                throw new DgException("Could not read CPD file:\n" + file + "\n\n" + ex.Message, ex);
            }

            if (lines.Length <= 4)
                throw new DgException("CPD file has no data records:\n" + Path.GetFileName(file));

            var info = new CpdInfo
            {
                FilePath = file,
                Key = GroupKey(Path.GetFileNameWithoutExtension(file)),
                BatchNumber = ReadBatchNumber(lines, file, o.BatchNumberLine, o.BatchNumberToken)
            };

            string[] firstRow = lines[4].Split(';');
            info.Sku = Field(firstRow, 7, 0);
            info.Circle = Field(firstRow, 9, 0);

            for (int i = 4; i < lines.Length; i++)
            {
                string line = lines[i].TrimEnd('\r', '\n');
                if (line.Length == 0) continue;

                string[] parts = line.Split(';');
                string iccid = Field(parts, 3, o.IccidCompareLength > 0 ? o.IccidCompareLength : 19);
                string imsi = FieldFrom(parts, 4, 3);

                if (iccid.Length == 0 || imsi.Length == 0)
                    throw new DgException("ICCID / IMSI missing on line " + (i + 1) + " of:\n" +
                                          Path.GetFileName(file));

                if (!iccids.Add(iccid))
                    throw new DgException("Duplicate ICCID " + iccid + " found in CPD file:\n" +
                                          Path.GetFileName(file));
                imsis.Add(imsi);

                info.RecordCount++;
            }

            if (info.RecordCount == 0)
                throw new DgException("No usable data rows in CPD file:\n" + Path.GetFileName(file));

            return info;
        }

        private static McaInfo ReadMcaFile(string file, DgOptions o, IdSet iccids, IdSet imsis)
        {
            var info = new McaInfo
            {
                FilePath = file,
                FileName = Path.GetFileNameWithoutExtension(file)   // IDC05281_COLORPLAST_DATA.00
            };
            info.Key = GroupKey(info.FileName);
            info.Order = ReadLotOrder(info.FileName);

            try
            {
                using (var reader = new StreamReader(file))
                {
                    string line;
                    int lineNo = 0;
                    bool headerSkipped = false;

                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNo++;
                        line = line.TrimEnd('\r', '\n');
                        if (line.Length == 0) continue;

                        if (!headerSkipped) { headerSkipped = true; continue; }   // first line = header

                        string iccid, imsi;
                        if (!TryReadMcaIds(line, o, out iccid, out imsi))
                            throw new DgException("Could not read ICCID / IMSI from line " + lineNo + " of:\n" +
                                                  Path.GetFileName(file) +
                                                  "\n\nExpected column " + o.McaIdColumn +
                                                  " (split by comma) to hold both values separated by a space.");

                        if (info.RecordCount == 0)
                        {
                            info.FirstIccid = iccid;
                            info.FirstImsi = imsi;
                        }
                        info.LastIccid = iccid;
                        info.LastImsi = imsi;
                        info.RecordCount++;

                        if (!iccids.Add(iccid))
                            throw new DgException("Duplicate ICCID " + iccid + " found in MCA file:\n" +
                                                  Path.GetFileName(file));
                        imsis.Add(imsi);
                    }
                }
            }
            catch (DgException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DgException("Could not read MCA file:\n" + file + "\n\n" + ex.Message, ex);
            }

            if (info.RecordCount == 0)
                throw new DgException("No data records in MCA file:\n" + Path.GetFileName(file));

            return info;
        }

        /// <summary>
        /// line -> split ',' -> column 7 -> split ' ' -> [0] ICCID, [1] IMSI -> nibble swap.
        /// </summary>
        private static bool TryReadMcaIds(string line, DgOptions o, out string iccid, out string imsi)
        {
            iccid = "";
            imsi = "";

            string[] columns = line.Split(',');
            if (o.McaIdColumn >= columns.Length) return false;

            string[] tokens = columns[o.McaIdColumn].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (o.McaIccidToken >= tokens.Length || o.McaImsiToken >= tokens.Length) return false;

            iccid = NormalizeIccid(NibbleSwap(tokens[o.McaIccidToken]), o);
            imsi = NormalizeImsi(NibbleSwap(tokens[o.McaImsiToken]), o);

            return iccid.Length > 0 && imsi.Length > 0;
        }

        /// <summary>Swaps every pair of characters: 98 19 10 -> 89 91 01.</summary>
        public static string NibbleSwap(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            value = value.Trim();

            var sb = new StringBuilder(value.Length);
            int i = 0;
            for (; i + 1 < value.Length; i += 2)
            {
                sb.Append(value[i + 1]);
                sb.Append(value[i]);
            }
            if (i < value.Length) sb.Append(value[i]);   // odd length, keep last char
            return sb.ToString();
        }

        /// <summary>
        /// MCA and CPD hold the ICCID with different lengths, so only the
        /// first 19 digits from the left are used on both sides.
        /// </summary>
        private static string NormalizeIccid(string swapped, DgOptions o)
        {
            string v = (swapped ?? "").Trim();
            int len = o.IccidCompareLength > 0 ? o.IccidCompareLength : 19;
            if (v.Length > len) v = v.Substring(0, len);
            return v;
        }

        /// <summary>
        /// The MCA IMSI carries 809 that the CPD IMSI does not have, so it is
        /// removed before the two are compared. Any F padding also goes.
        /// </summary>
        private static string NormalizeImsi(string swapped, DgOptions o)
        {
            string v = (swapped ?? "").Trim().TrimEnd('F', 'f');
            string strip = o.McaImsiStrip;

            if (!string.IsNullOrEmpty(strip) && v.Length > strip.Length)
            {
                if (v.StartsWith(strip, StringComparison.OrdinalIgnoreCase))
                    v = v.Substring(strip.Length);
                else if (v.EndsWith(strip, StringComparison.OrdinalIgnoreCase))
                    v = v.Substring(0, v.Length - strip.Length);
            }

            return v.TrimEnd('F', 'f');
        }

        /// <summary>IDC05281_COLORPLAST_DATA.00 -> IDC05281 ; IDC05281 -> IDC05281</summary>
        private static string GroupKey(string fileNameWithoutExtension)
        {
            if (string.IsNullOrEmpty(fileNameWithoutExtension)) return "";
            return fileNameWithoutExtension.Split('_')[0].Trim();
        }

        /// <summary>IDC05281_COLORPLAST_DATA.03 -> 3</summary>
        private static int ReadLotOrder(string fileNameWithoutExtension)
        {
            string[] parts = (fileNameWithoutExtension ?? "").Split('.');
            int order;
            if (parts.Length > 1 && int.TryParse(parts[parts.Length - 1], out order)) return order;
            return int.MaxValue;
        }

        private static void CompareIds(DgResult result, IdSet mcaIccids, IdSet cpdIccids,
                                       IdSet mcaImsis, IdSet cpdImsis)
        {
            var problems = new List<string>();

            AddDifferences(problems, "ICCID", mcaIccids, cpdIccids);
            AddDifferences(problems, "IMSI", mcaImsis, cpdImsis);

            if (problems.Count > 0)
            {
                string message = "MCA and CPD files do not hold the same cards.\n\n" +
                                 string.Join("\n", problems);
                Logger_1.WriteError(message.Replace("\n", " | "));
                throw new DgException(message);
            }
        }

        private static void AddDifferences(List<string> problems, string label, IdSet mca, IdSet cpd)
        {
            if (mca.Count != cpd.Count)
                problems.Add(string.Format("{0} count: MCA {1}, CPD {2}", label, mca.Count, cpd.Count));

            var onlyInMca = mca.MissingFrom(cpd).Take(MaxReportedDifferences).ToList();
            var onlyInCpd = cpd.MissingFrom(mca).Take(MaxReportedDifferences).ToList();

            if (onlyInMca.Count > 0)
                problems.Add(label + " only in MCA: " + string.Join(", ", onlyInMca) +
                             (onlyInMca.Count == MaxReportedDifferences ? " ..." : ""));

            if (onlyInCpd.Count > 0)
                problems.Add(label + " only in CPD: " + string.Join(", ", onlyInCpd) +
                             (onlyInCpd.Count == MaxReportedDifferences ? " ..." : ""));
        }

        /// <summary>
        /// Holds millions of ICCID / IMSI values without eating memory:
        /// plain numbers are kept as numbers, anything else as text.
        /// </summary>
        private sealed class IdSet
        {
            private readonly HashSet<ulong> _numbers = new HashSet<ulong>();
            private readonly HashSet<string> _text = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public int Count { get { return _numbers.Count + _text.Count; } }

            private static bool AsNumber(string value, out ulong number)
            {
                number = 0;
                if (string.IsNullOrEmpty(value) || value[0] == '0' || value.Length > 19) return false;
                return ulong.TryParse(value, out number);
            }

            public bool Add(string value)
            {
                ulong n;
                return AsNumber(value, out n) ? _numbers.Add(n) : _text.Add(value);
            }

            public bool Contains(string value)
            {
                ulong n;
                return AsNumber(value, out n) ? _numbers.Contains(n) : _text.Contains(value);
            }

            public IEnumerable<string> Items()
            {
                foreach (ulong n in _numbers) yield return n.ToString();
                foreach (string s in _text) yield return s;
            }

            public IEnumerable<string> MissingFrom(IdSet other)
            {
                return Items().Where(v => !other.Contains(v));
            }
        }

        // =================================================================
        //  CPD / FOLDER PARSING HELPERS
        // =================================================================
        private static string ReadBatchNumber(string[] lines, string file, int linernumber, int splitvalue)
        {
            try
            {
                string[] tokens = lines[linernumber].Split(';');
                if (tokens.Length > splitvalue)
                {
                    string[] parts = tokens[splitvalue].Split('_');
                    if (parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3])  )
                        return parts[3].Trim();
                    else
                        return parts[0].Trim();
                }
            }
            catch (Exception ex)
            {
                Logger_1.WriteError("Batch number read error in " + file + " : " + ex.Message);
            }
            throw new DgException("Invalid / missing batch number in CPD file:\n" + Path.GetFileName(file));
        }

        private static string Field(string[] parts, int index, int maxLength)
        {
            if (parts == null || index >= parts.Length || parts[index] == null) return "";
            string v = parts[index].Trim();
            if (maxLength > 0 && v.Length > maxLength) v = v.Substring(0, maxLength);
            return v;
        }

        private static string FieldFrom(string[] parts, int index, int skip)
        {
            if (parts == null || index >= parts.Length || parts[index] == null) return "";
            string v = parts[index].Trim();
            return v.Length > skip ? v.Substring(skip) : "";
        }

        private static void ParseFolderInfo(string folderName, DgResult result,
                                            out string circle, out string poNumber, out long qty)
        {
            circle = "";
            poNumber = "";
            qty = ReadQtyFromFolderName(folderName);

            string[] parts = folderName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1) circle = parts[1];
            if (parts.Length > 2) poNumber = parts[2];

            // PO looks like QPIN2605024 and can also be written as WRF-QPIN2605024.
            Match po = Regex.Match(folderName, @"\b(?:WRF-)?(?<po>[A-Za-z]{2,}\d{6,})\b");
            if (po.Success) poNumber = po.Groups["po"].Value;

            if (string.IsNullOrEmpty(circle)) result.Warnings.Add("Circle could not be read from the folder name.");
            if (string.IsNullOrEmpty(poNumber)) result.Warnings.Add("PO number could not be read from the folder name.");
        }

        private static long ReadQtyFromFolderName(string folderName)
        {
            Match m = Regex.Match(folderName ?? "", @"QTY[\s-]*(\d+)", RegexOptions.IgnoreCase);
            long qty;
            if (m.Success && long.TryParse(m.Groups[1].Value, out qty)) return qty;
            return -1;
        }

        private static string BuildQtyMismatchMessage(DgResult r)
        {
            return "Record count mismatch.\n\n" +
                   "Folder QTY          : " + (r.FolderQty < 0 ? "not found" : r.FolderQty.ToString()) + "\n" +
                   "INPUT / MCA records : " + r.McaQty + "\n" +
                   "CPD records         : " + r.CpdQty;
        }

        // =================================================================
        //  OUTPUT WRITERS
        // =================================================================
        private static void WriteCsv(string path, string[] headers, List<string[]> rows)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", headers.Select(Csv)));
                foreach (var row in rows)
                    sb.AppendLine(string.Join(",", row.Select(Csv)));

                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new DgException("Could not save the CSV file:\n" + path + "\n\n" + ex.Message, ex);
            }
        }

        private static void WriteExcel(string path, string[] headers, List<string[]> rows)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Sheet1");

                    for (int c = 0; c < headers.Length; c++)
                        ws.Cell(1, c + 1).Value = headers[c];

                    for (int r = 0; r < rows.Count; r++)
                        for (int c = 0; c < headers.Length; c++)
                            ws.Cell(r + 2, c + 1).SetValue(rows[r][c] ?? "");

                    var header = ws.Range(1, 1, 1, headers.Length);
                    header.Style.Font.Bold = true;
                    header.Style.Font.FontSize = 11;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    if (rows.Count > 0)
                        ws.Range(2, 1, rows.Count + 1, headers.Length).Style.Font.FontSize = 9;

                    var used = ws.RangeUsed();
                    if (used != null)
                    {
                        used.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        used.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    }

                    ws.Columns().AdjustToContents();
                    ws.SheetView.FreezeRows(1);
                    workbook.SaveAs(path);
                }
            }
            catch (IOException ex)
            {
                throw new DgException("Could not save the Excel file. Please close it if it is open:\n" +
                                      path + "\n\n" + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new DgException("Error while creating Excel:\n" + path + "\n\n" + ex.Message, ex);
            }
        }

        private static string Csv(string value)
        {
            if (value == null) return "";
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        // =================================================================
        //  PGP
        // =================================================================
        public static void DecryptFile(string inputFileName, string outputFileName,
                                       string privateKeyFile, string passPhrase)
        {
            try
            {
                using (Stream input = File.OpenRead(inputFileName))
                using (Stream keyIn = File.OpenRead(privateKeyFile))
                {
                    Decrypt(input, outputFileName, keyIn, (passPhrase ?? "").ToCharArray());
                }
            }
            catch (Exception ex)
            {
                SafeDeleteFile(outputFileName);
                Logger_1.WriteError("Decryption failed for " + inputFileName + " : " + ex.Message);
                throw new DgException("Could not decrypt:\n" + Path.GetFileName(inputFileName) +
                                      "\n\n" + ex.Message +
                                      "\n\nCheck that the key file and password in App.config are correct.", ex);
            }
        }

        private static void Decrypt(Stream inputStream, string outputFileName, Stream privateKeyStream, char[] passwd)
        {
            inputStream = PgpUtilities.GetDecoderStream(inputStream);

            var factory = new PgpObjectFactory(inputStream);
            PgpObject o = factory.NextPgpObject();
            PgpEncryptedDataList enc = o as PgpEncryptedDataList ?? (PgpEncryptedDataList)factory.NextPgpObject();

            if (enc == null)
                throw new PgpException("The file does not contain PGP encrypted data.");

            var secretKeys = new PgpSecretKeyRingBundle(PgpUtilities.GetDecoderStream(privateKeyStream));

            PgpPrivateKey key = null;
            PgpPublicKeyEncryptedData encryptedData = null;

            foreach (PgpPublicKeyEncryptedData item in enc.GetEncryptedDataObjects())
            {
                key = FindSecretKey(secretKeys, item.KeyId, passwd);
                if (key != null) { encryptedData = item; break; }
            }

            if (key == null || encryptedData == null)
                throw new PgpException("Matching secret key not found for this file.");

            using (Stream clear = encryptedData.GetDataStream(key))
            {
                var plainFactory = new PgpObjectFactory(clear);
                PgpObject message = plainFactory.NextPgpObject();

                var compressed = message as PgpCompressedData;
                if (compressed != null)
                {
                    using (Stream cs = compressed.GetDataStream())
                    {
                        message = new PgpObjectFactory(cs).NextPgpObject();
                        WriteLiteral(message, outputFileName);
                    }
                }
                else
                {
                    WriteLiteral(message, outputFileName);
                }
            }

            if (encryptedData.IsIntegrityProtected() && !encryptedData.Verify())
                throw new PgpException("Integrity check failed - the file may be damaged.");
        }

        private static void WriteLiteral(PgpObject message, string outputFileName)
        {
            var literal = message as PgpLiteralData;
            if (literal == null)
                throw new PgpException("Unexpected content inside the PGP file.");

            using (Stream unc = literal.GetInputStream())
            using (Stream fOut = File.Create(outputFileName))
            {
                Streams.PipeAll(unc, fOut);
            }
        }

        private static PgpPrivateKey FindSecretKey(PgpSecretKeyRingBundle bundle, long keyId, char[] pass)
        {
            PgpSecretKey secretKey = bundle.GetSecretKey(keyId);
            return secretKey == null ? null : secretKey.ExtractPrivateKey(pass);
        }

        // =================================================================
        //  SMALL FILE / MISC HELPERS
        // =================================================================
        /// <summary>
        /// Directory.GetFiles("*.in") can also return files like ".in_" on
        /// Windows because of short file names. This filters properly.
        /// </summary>
        private static string[] GetFilesByExtension(string folder, string extension)
        {
            if (!Directory.Exists(folder)) return new string[0];
            return Directory.GetFiles(folder)
                            .Where(f => string.Equals(Path.GetExtension(f), extension, StringComparison.OrdinalIgnoreCase))
                            .ToArray();
        }

        private static string ReplaceInName(string folderName, string find, string replaceWith)
        {
            int i = folderName.LastIndexOf(find, StringComparison.OrdinalIgnoreCase);
            if (i < 0) return folderName + replaceWith;
            return folderName.Substring(0, i) + replaceWith + folderName.Substring(i + find.Length);
        }

        private static void CreateFolder(string path)
        {
            try { Directory.CreateDirectory(path); }
            catch (Exception ex) { throw new DgException("Could not create folder:\n" + path + "\n\n" + ex.Message, ex); }
        }

        private static void WarnIfFolderNotEmpty(string folder, DgResult result)
        {
            try
            {
                if (Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
                {
                    string msg = "Folder was not empty before the run: " + new DirectoryInfo(folder).Name;
                    result.Warnings.Add(msg);
                    Logger_1.WriteWarning(msg);
                }
            }
            catch { /* not important */ }
        }

        private static void CopyOver(string source, string dest)
        {
            try
            {
                if (File.Exists(dest))
                {
                    File.SetAttributes(dest, FileAttributes.Normal);
                    File.Delete(dest);
                }
                File.Copy(source, dest, true);
            }
            catch (Exception ex)
            {
                throw new DgException("Could not write file:\n" + dest + "\n\n" + ex.Message, ex);
            }
        }

        private static string NewTempFolder()
        {
            string path = Path.Combine(Path.GetTempPath(), "ThalesDG", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }

        private static void SafeDeleteFolder(string path)
        {
            try { if (Directory.Exists(path)) Directory.Delete(path, true); }
            catch (Exception ex) { Logger_1.WriteWarning("Temp folder not deleted: " + path + " - " + ex.Message); }
        }

        private static void SafeDeleteFile(string path)
        {
            try { if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path); }
            catch { /* ignore */ }
        }

        private static string SafeName(string value)
        {
            if (string.IsNullOrEmpty(value)) return "NA";
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value;
        }

        private static void Report(IProgress<DgProgress> progress, int percent, string status)
        {
            if (progress != null) progress.Report(new DgProgress(percent, status));
        }
    }

    // =====================================================================
    //  LOGGER  (thread safe, never crashes the tool)
    // =====================================================================
    public static class Logger_1
    {
        private static readonly object _lock = new object();
        private static string _logFile;

        public static string CurrentLogFile { get { return _logFile; } }

        public static void Initialize()
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs",
                                             DateTime.Now.ToString("yyyy-MM-dd"));
                Directory.CreateDirectory(folder);
                _logFile = Path.Combine(folder, DateTime.Now.ToString("HH-mm-ss") + ".log");

                WriteInfo("=================================================");
                WriteInfo("Thales DG Tool started");
                WriteInfo("=================================================");
            }
            catch
            {
                _logFile = null;   // logging off rather than crashing the tool
            }
        }

        public static void WriteInfo(string message) { Write("INFO", message); }
        public static void WriteWarning(string message) { Write("WARN", message); }
        public static void WriteError(string message) { Write("ERROR", message); }

        public static void WriteException(Exception ex)
        {
            if (ex == null) return;
            Write("ERROR", ex.Message + Environment.NewLine + ex.StackTrace);
        }

        private static void Write(string level, string message)
        {
            if (string.IsNullOrEmpty(_logFile)) return;
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(_logFile,
                        string.Format("{0:yyyy-MM-dd HH:mm:ss.fff} [{1}] {2}{3}",
                                      DateTime.Now, level, message, Environment.NewLine));
                }
            }
            catch { /* never let logging break production */ }
        }
    }
}
