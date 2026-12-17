using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Media;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Card_Perso_Data_Processing_Tool
{
    /// <summary>
    /// UI only. All processing is done by DgEngine on a background thread.
    /// Control names are unchanged, so the existing .Designer.cs still works.
    /// </summary>
    public partial class Thales_DG_Tool_1 : Form
    {
        private readonly Timer animationTimer = new Timer();

        private string _keyFile;
        private string _keyPassword;
        private string _scriptFolder;
        private string _lastFolder;

        private CancellationTokenSource _cts;
        private bool _busy;

        /// <summary>Found from the PGP file name. The operator never picks it.</summary>
        private DgProfile _profile;

        public Thales_DG_Tool_1()
        {
            InitializeComponent();

            animationTimer.Interval = 20;
            animationTimer.Tick += AnimationTimer_Tick;

            pictureBoxSource.Visible = true;
            pictureBoxFile.Visible = true;
            pictureBoxDestination.Visible = true;
            pictureBoxFile.Left = pictureBoxSource.Right + 10;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            lblPercent.Text = "0%";
            lblStatus.Text = "Ready";

            this.FormClosing += Thales_DG_Tool_1_FormClosing;

            LoadSettings();
        }

        // =================================================================
        //  SETTINGS
        // =================================================================
        private void LoadSettings()
        {
            _keyFile = ConfigurationManager.AppSettings["keyfolder"];
            _keyPassword = ConfigurationManager.AppSettings["keypassword"];
            _scriptFolder = ConfigurationManager.AppSettings["ScriptPath"];
            _lastFolder = ConfigurationManager.AppSettings["LastFolder"];

            if (string.IsNullOrWhiteSpace(_lastFolder) || !Directory.Exists(_lastFolder))
                _lastFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);

            var problems = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_keyFile) || !File.Exists(_keyFile))
                problems.AppendLine("- PGP key file (keyfolder) is missing or not found.");
            if (_keyPassword == null)
                problems.AppendLine("- PGP key password (keypassword) is not set.");
            if (string.IsNullOrWhiteSpace(_scriptFolder) || !Directory.Exists(_scriptFolder))
                problems.AppendLine("- Script folder (ScriptPath) is missing or not found.");

            if (problems.Length > 0)
            {
                lblStatus.Text = "Configuration problem";
                lblStatus.ForeColor = Color.Firebrick;
                MessageBox.Show("Please fix App.config before using the tool:\n\n" + problems,
                                "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Thales_DG_Tool_1_Load(object sender, EventArgs e)
        {
            // Customer and script are never chosen by hand - the tool fills
            // these two labels in once it knows the PGP file name prefix.
            SelectProfile(null);
            lblStatus.Text = "Select a PGP file";

            // Reading the profiles also tells us if Profiles.xml had a problem.
            DgProfile[] profiles = DgProfiles.All;
            if (!string.IsNullOrEmpty(DgProfiles.LoadMessage))
            {
                MessageBox.Show(DgProfiles.LoadMessage, "Customer profiles",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ShowToolTip(lblCustomerValue, "Profiles file:\n" + DgProfiles.FilePath +
                                          "\n\n" + profiles.Length + " customer profile(s) loaded.");
        }

        private void ShowToolTip(Control control, string text)
        {
            try { new ToolTip().SetToolTip(control, text); }
            catch { /* not important */ }
        }

        /// <summary>Shows the customer and script the tool worked out, or clears them.</summary>
        private void SelectProfile(DgProfile profile)
        {
            _profile = profile;

            lblCustomerValue.Text = profile == null ? "(select a PGP file)" : profile.Name;
            lblCustomerValue.ForeColor = profile == null ? SystemColors.GrayText : SystemColors.ControlText;

            //// Pre-fill default script if available, but keep textbox editable
            //if (profile != null && !string.IsNullOrWhiteSpace(profile.ScriptZipName))
            //{
            //    txtScriptValue.Text = profile.ScriptZipName;
            //}
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            pictureBoxFile.Left += 5;
            if (pictureBoxFile.Left >= pictureBoxDestination.Left)
                pictureBoxFile.Left = pictureBoxSource.Right + 10;
        }

        private void mca_fille_select_Click(object sender, EventArgs e)
        {
            if (_busy) return;

            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select any PGP file from the _PGP folder";
                dlg.InitialDirectory = StripExtendedPrefix(_lastFolder);
                dlg.Filter = "PGP files (*.pgp)|*.pgp";
                dlg.FilterIndex = 1;
                dlg.RestoreDirectory = true;

                // Required to allow selecting files with paths > 260 characters in OpenFileDialog
                dlg.CheckFileExists = false;
                dlg.CheckPathExists = false;
                dlg.ValidateNames = false;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                // Strip "\\?\" if Windows returns an extended-length path
                string rawFileName = GetRawDialogFileName(dlg);
                string selectedFile = StripExtendedPrefix(rawFileName);

                // Manually verify file existence (supports long paths on .NET 4.6.2+)
                if (!File.Exists(selectedFile) && !File.Exists(@"\\?\" + selectedFile))
                {
                    ShowWarning("The selected file could not be found:\n\n" + selectedFile);
                    return;
                }

                string folder = Path.GetDirectoryName(selectedFile);
                if (string.IsNullOrEmpty(folder))
                {
                    ShowWarning("Could not read the folder of the selected file.");
                    return;
                }

                string folderName = new DirectoryInfo(folder).Name;
                if (folderName.IndexOf("_PGP", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    ShowWarning("The file must be inside a folder whose name contains _PGP.\n\nSelected folder: " + folderName);
                    return;
                }

                // The file name prefix (RIL_ / HES_ / IDC_) decides the customer.
                DgProfile detected = DgProfiles.ByPgpFileName(selectedFile);

                PgpNameCheck check = DgEngine.CheckPgpFileNames(folder, detected);
                if (!check.Ok)
                {
                    textBox1.Text = "";
                    SelectProfile(null);          // clears customer and script too
                    lblStatus.Text = "Select a PGP file";
                    MessageBox.Show(check.Error, "File validation error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SelectProfile(check.Profile);   // also fills the script name

                _lastFolder = folder;
                textBox1.Text = selectedFile;

                int pgpCount = Directory.GetFiles(folder)
                                        .Count(f => string.Equals(Path.GetExtension(f), ".pgp",
                                                                  StringComparison.OrdinalIgnoreCase));

                lblStatus.ForeColor = SystemColors.ControlText;
                lblStatus.Text = "Ready - " + pgpCount + " PGP file(s), " +
                                 (check.Profile == null ? "" : check.Profile.Name);
            }
        }
        private static string GetRawDialogFileName(FileDialog dlg)
        {
            // Read the private "fileNames" field directly so OpenFileDialog.FileName's
            // internal FileIOPermission check never runs on "\\?\" long paths.
            var field = typeof(FileDialog).GetField(
                "fileNames",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            if (field != null)
            {
                string[] names = field.GetValue(dlg) as string[];
                if (names != null && names.Length > 0 && !string.IsNullOrEmpty(names[0]))
                {
                    return names[0];
                }
            }

            // Fallback to native IFileOpenDialog / FileNames if needed
            return string.Empty;
        }
        private static string StripExtendedPrefix(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            if (path.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                return @"\\" + path.Substring(8);
            if (path.StartsWith(@"\\?\", StringComparison.OrdinalIgnoreCase))
                return path.Substring(4);
            return path;
        }


        // =================================================================
        //  BROWSE  (select the .pgp file)
        // =================================================================
        private void mca_fille_select_Click_olf(object sender, EventArgs e)
        {
            if (_busy) return;

            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select any PGP file from the _PGP folder";
                dlg.InitialDirectory = _lastFolder;
                dlg.Filter = "PGP files (*.pgp)|*.pgp";
                dlg.FilterIndex = 1;
                dlg.RestoreDirectory = true;
                dlg.CheckFileExists = true;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string folder = Path.GetDirectoryName(dlg.FileName);
                if (string.IsNullOrEmpty(folder))
                {
                    ShowWarning("Could not read the folder of the selected file.");
                    return;
                }

                string folderName = new DirectoryInfo(folder).Name;
                if (folderName.IndexOf("_PGP", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    ShowWarning("The file must be inside a folder whose name contains _PGP.\n\nSelected folder: " + folderName);
                    return;
                }

                // The file name prefix (RIL_ / HES_ / IDC_) decides the customer.
                DgProfile detected = DgProfiles.ByPgpFileName(dlg.FileName);

                PgpNameCheck check = DgEngine.CheckPgpFileNames(folder, detected);
                if (!check.Ok)
                {
                    textBox1.Text = "";
                    SelectProfile(null);          // clears customer and script too
                    lblStatus.Text = "Select a PGP file";
                    MessageBox.Show(check.Error, "File validation error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SelectProfile(check.Profile);   // also fills the script name

                _lastFolder = folder;
                textBox1.Text = dlg.FileName;

                int pgpCount = Directory.GetFiles(folder)
                                        .Count(f => string.Equals(Path.GetExtension(f), ".pgp",
                                                                  StringComparison.OrdinalIgnoreCase));

                lblStatus.ForeColor = SystemColors.ControlText;
                lblStatus.Text = "Ready - " + pgpCount + " PGP file(s), " +
                                 (check.Profile == null ? "" : check.Profile.Name);
            }
        }

        // =================================================================
        //  PROCESS
        // =================================================================
        private async void process_Click(object sender, EventArgs e)
        {
            if (_busy) return;

            //string pgpFile = (textBox1.Text ?? "").Trim();
            //if (pgpFile.Length == 0 || !File.Exists(pgpFile))
            // new mthod for long path support
            
            string pgpFile = StripExtendedPrefix((textBox1.Text ?? "").Trim());
            if (pgpFile.Length == 0 || (!File.Exists(pgpFile) && !File.Exists(@"\\?\" + pgpFile)))
            {
                ShowWarning("Please select a PGP file using the Browse button.");
                return;
            }

            DgProfile profile = DgProfiles.ByPgpFileName(pgpFile);
            if (profile == null)
            {
                ShowWarning("Could not tell which customer this file belongs to.\n\n" +
                            "File : " + Path.GetFileName(pgpFile) + "\n\n" +
                            "The name should start with one of: " + DgProfiles.PrefixList() +
                            "\n\nProfiles file:\n" + DgProfiles.FilePath);
                return;
            }

            SelectProfile(profile);

            // Read the script manually entered by the operator
            string scriptName = (txtScriptValue.Text ?? "").Trim();
            if (scriptName.Length == 0)
            {
                ShowWarning("Please enter a script file name (e.g., Script_xxxx.zip).");
                txtScriptValue.Focus();
                return;
            }

            //string scriptPath = Path.IsPathRooted(scriptName)
            //    ? scriptName
            //    : Path.Combine(_scriptFolder ?? "", scriptName);
            //if (!File.Exists(scriptPath))
            // FOR LONGER PATH SUPPORT
            string scriptPath = StripExtendedPrefix(Path.IsPathRooted(scriptName)
            ? scriptName
            : Path.Combine(_scriptFolder ?? "", scriptName));

            if (!File.Exists(scriptPath) && !File.Exists(@"\\?\" + scriptPath))
            {
                ShowWarning("Script file not found:\n" + scriptPath);
                txtScriptValue.Focus();
                return;
            }

            string pgpFolder = Path.GetDirectoryName(pgpFile);

            string folderDisplayName = new DirectoryInfo(pgpFolder).Name; // FOR LONGER PATH SUPPORT

            if (MessageBox.Show(
                    "Start processing?\n\n" +
                    "Customer : " + profile.Name + "\n" +
                    //"Folder   : " + new DirectoryInfo(pgpFolder).Name + "\n" +
                    // FOR LONGER PATH SUPPORT
                    "Folder   : " + folderDisplayName + "\n" +
                    "Script   : " + Path.GetFileName(scriptPath),
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var options = new DgOptions
            {
                PgpFolder = pgpFolder,
                ScriptZipPath = scriptPath,
                PrivateKeyFile = _keyFile,
                KeyPassword = _keyPassword,
                RowMode = BatchRowMode.PerMcaFile
            };

            options.ApplyProfile(profile);

            Logger_1.Initialize();
            SetBusy(true);

            _cts = new CancellationTokenSource();
            var progress = new Progress<DgProgress>(p => UpdateProgress(p.Percent, p.Status));

            try
            {
                DgResult result = await Task.Run(
                    () => DgEngine.Run(options, progress, _cts.Token), _cts.Token);

                UpdateProgress(100, "Completed successfully");
                DgMessage.Info(this, BuildSummary(result), "Completed", result.Warnings);
                Logger_1.WriteInfo(BuildSummary(result));

                // Clear all input data and reset UI for next job
                ResetForm();
            }
            catch (OperationCanceledException)
            {
                Logger_1.WriteWarning("Cancelled by operator");
                UpdateProgress(0, "Cancelled");
                ShowError("Processing was cancelled.\nPlease clear the output folders before running again.",
                          "Cancelled");
            }
            catch (DgException ex)
            {
                Logger_1.WriteError(ex.Message);
                UpdateProgress(0, "Stopped - see message");
                ShowError(ex.Message, "Processing stopped");
            }
            catch (Exception ex)
            {
                Logger_1.WriteException(ex);
                UpdateProgress(0, "Unexpected error");
                ShowError("Unexpected error:\n\n" + ex.Message +
                          "\n\nLog file:\n" + (Logger_1.CurrentLogFile ?? "not available"),
                          "Error");
            }
            finally
            {
                SetBusy(false);
                if (_cts != null) { _cts.Dispose(); _cts = null; }
            }
        }

        private void ResetForm()
        {
            _profile = null;
            textBox1.Text = "";
            txtScriptValue.Text = "";

            lblCustomerValue.Text = "(select a PGP file)";
            lblCustomerValue.ForeColor = SystemColors.GrayText;

            progressBar1.Value = 0;
            lblPercent.Text = "0%";
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Text = "Select a PGP file";

            animationTimer.Stop();
            pictureBoxFile.Left = pictureBoxSource.Right + 10;
        }


        private void ShowError(string message, string title = "Error")
        {
            DgMessage.Error(this, message, title);
        }
        /// <summary>
        /// Wire this to a Cancel button if you add one to the form.
        /// </summary>
        public void CancelProcessing()
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                UpdateProgress(progressBar1.Value, "Cancelling...");
            }
        }

        private static string BuildSummary(DgResult r)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Batch card created successfully.");
            sb.AppendLine();
            sb.AppendLine("Customer : " + (r.ProfileName ?? ""));
            sb.AppendLine();
            sb.AppendLine("File counts");
            sb.AppendLine("  .PGP files : " + r.PgpFiles);
            sb.AppendLine("  .IN  files : " + r.InFiles);
            sb.AppendLine("  .TXT files : " + r.TxtFiles);
            sb.AppendLine("  .CPD files : " + r.CpdFiles);
            sb.AppendLine("  .MCA files : " + r.McaFiles);
            sb.AppendLine();
            sb.AppendLine("Record counts");
            sb.AppendLine("  Folder QTY          : " + (r.FolderQty < 0 ? "not in folder name" : r.FolderQty.ToString()));
            sb.AppendLine("  INPUT / MCA records : " + r.McaQty);
            sb.AppendLine("  CPD records         : " + r.CpdQty);
            sb.AppendLine();
            sb.AppendLine("ICCID / IMSI check");
            sb.AppendLine("  " + r.IdCheckMessage);
            sb.AppendLine();
            sb.AppendLine("Batch list : " + Path.GetFileName(r.ExcelFile));

            //if (r.Warnings.Count > 0)
            //{
            //    sb.AppendLine();
            //    sb.AppendLine("Warnings:");
            //    foreach (string w in r.Warnings) sb.AppendLine("  - " + w);
            //}
            return sb.ToString();
        }

        // =================================================================
        //  UI STATE
        // =================================================================
        private void SetBusy(bool busy)
        {
            _busy = busy;

            process.Enabled = !busy;
            mca_fille_select.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            if (busy)
            {
                lblStatus.ForeColor = SystemColors.ControlText;
                animationTimer.Start();
            }
            else
            {
                animationTimer.Stop();
                pictureBoxFile.Left = pictureBoxSource.Right + 10;
            }
        }

        private void UpdateProgress(int value, string status)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateProgress(value, status)));
                return;
            }

            if (value < 0) value = 0;
            if (value > 100) value = 100;

            progressBar1.Value = value;
            lblPercent.Text = value + "%";
            lblStatus.Text = status;
        }

        private void ShowWarning_old(string message)
        {
            MessageBox.Show(message, "Input required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowWarning(string message)
        {
            DgMessage.Warning(this, message);
        }

        private void Thales_DG_Tool_1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_busy) return;

            if (MessageBox.Show("Processing is still running. Close anyway?",
                                "Please confirm", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            CancelProcessing();
        }
    }
    public static class DgMessage
    {
        private static readonly Color RedText = Color.FromArgb(192, 0, 0);

        /// <summary>Text wrapping width. Longer lines wrap instead of widening the box.</summary>
        private const int TextWidth = 520;

        public static void Warning(IWin32Window owner, string message,
                                   string title = "Input required",
                                   IEnumerable<string> warnings = null)
        {
            Show(owner, message, title, SystemIcons.Warning, RedText, true, warnings);
        }

        public static void Error(IWin32Window owner, string message,
                                 string title = "Error",
                                 IEnumerable<string> warnings = null)
        {
            Show(owner, message, title, SystemIcons.Error, RedText, true, warnings);
        }

        public static void Info(IWin32Window owner, string message,
                                string title = "Information",
                                IEnumerable<string> warnings = null)
        {
            Show(owner, message, title, SystemIcons.Information, SystemColors.ControlText, false, warnings);
        }

        // =================================================================
        private static void Show(IWin32Window owner, string message, string title,
                                 Icon icon, Color textColor, bool bold,
                                 IEnumerable<string> warnings)
        {
            using (Form form = Build(message, title, icon, textColor, bold, warnings))
            {
                try
                {
                    if (icon == SystemIcons.Error) SystemSounds.Hand.Play();
                    else if (icon == SystemIcons.Warning) SystemSounds.Exclamation.Play();
                    else SystemSounds.Asterisk.Play();
                }
                catch { /* no sound is not a problem */ }

                if (owner == null) form.ShowDialog();
                else form.ShowDialog(owner);
            }
        }

        private static string BuildWarningText(IEnumerable<string> warnings)
        {
            if (warnings == null) return "";

            List<string> list = warnings.Where(w => !string.IsNullOrWhiteSpace(w))
                                        .Select(w => w.Trim())
                                        .ToList();
            if (list.Count == 0) return "";

            var sb = new StringBuilder();
            sb.AppendLine(list.Count == 1 ? "Warning:" : "Warnings:");
            foreach (string w in list) sb.AppendLine("  - " + w);

            return sb.ToString().TrimEnd();
        }

        private static Form Build(string message, string title, Icon icon,
                                  Color textColor, bool bold, IEnumerable<string> warnings)
        {
            message = message ?? "";
            string warningText = BuildWarningText(warnings);

            var form = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = SystemColors.Control
            };

            var picture = new PictureBox
            {
                Image = icon.ToBitmap(),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(48, 48),
                Location = new Point(16, 18)
            };

            Font baseFont = SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont;
            var mainFont = new Font(baseFont.FontFamily, baseFont.Size + 0.75f,
                                    bold ? FontStyle.Bold : FontStyle.Regular);
            var warnFont = new Font(baseFont.FontFamily, baseFont.Size + 0.75f, FontStyle.Bold);

            // How tall is each block once wrapped?
            Size mainSize, warnSize = Size.Empty;
            using (Graphics g = form.CreateGraphics())
            {
                mainSize = Size.Ceiling(g.MeasureString(message, mainFont, TextWidth));
                if (warningText.Length > 0)
                    warnSize = Size.Ceiling(g.MeasureString(warningText, warnFont, TextWidth));
            }
            if (mainSize.Height < 32) mainSize.Height = 32;

            var lblMain = new Label
            {
                Text = message,
                Font = mainFont,
                ForeColor = textColor,
                AutoSize = false,
                Location = new Point(0, 0),
                Size = new Size(TextWidth, mainSize.Height + 4),
                TextAlign = ContentAlignment.TopLeft,
                UseMnemonic = false          // keeps "&" in a path readable
            };

            Label lblWarnings = null;
            int contentHeight = lblMain.Bottom;

            if (warningText.Length > 0)
            {
                lblWarnings = new Label
                {
                    Text = warningText,
                    Font = warnFont,
                    ForeColor = RedText,          // warnings are always red
                    AutoSize = false,
                    Location = new Point(0, lblMain.Bottom + 14),
                    Size = new Size(TextWidth, warnSize.Height + 4),
                    TextAlign = ContentAlignment.TopLeft,
                    UseMnemonic = false
                };
                contentHeight = lblWarnings.Bottom;
            }

            // Never grow taller than the screen - scroll instead.
            int screenHeight = Screen.FromPoint(Cursor.Position).WorkingArea.Height;
            int maxContent = Math.Max(200, screenHeight - 240);
            int panelHeight = Math.Min(contentHeight, maxContent);

            var panel = new Panel
            {
                Location = new Point(picture.Right + 14, 18),
                Size = new Size(TextWidth + 24, panelHeight),
                AutoScroll = contentHeight > panelHeight,
                BackColor = SystemColors.Control,
                BorderStyle = BorderStyle.None
            };
            panel.Controls.Add(lblMain);
            if (lblWarnings != null) panel.Controls.Add(lblWarnings);

            var ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Size = new Size(88, 28),
                UseVisualStyleBackColor = true
            };

            int bottom = Math.Max(picture.Bottom, panel.Bottom);
            int width = Math.Max(panel.Right + 16, 420);

            ok.Location = new Point(width - ok.Width - 16, bottom + 16);

            form.ClientSize = new Size(width, ok.Bottom + 12);
            form.Controls.Add(picture);
            form.Controls.Add(panel);
            form.Controls.Add(ok);

            form.AcceptButton = ok;
            form.CancelButton = ok;          // Esc closes it too
            ok.Select();

            return form;
        }
    }

}
