using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Card_Perso_Data_Processing_Tool
{
    /// <summary>
    /// Everything that is different from one customer to the next.
    /// These are read from Profiles.xml next to the EXE, so they can be
    /// changed on site without rebuilding the tool.
    /// </summary>
    [Serializable]
    public class DgProfile
    {
        /// <summary>Shown on screen, e.g. THALES VODA QUARTER.</summary>
        public string Name { get; set; }

        /// <summary>PGP file names of this customer start with this, e.g. IDC_</summary>
        public string FilePrefix { get; set; }

        /// <summary>Script zip used for this customer.</summary>
        public string ScriptZipName { get; set; }

        // --- where ICCID / IMSI sit inside an MCA data line ------------------
        // line -> split by ','  -> take McaIdColumn
        //      -> split by ' '  -> McaIccidToken / McaImsiToken
        //      -> nibble swap
        public int McaIdColumn { get; set; }
        public int McaIccidToken { get; set; }
        public int McaImsiToken { get; set; }

        /// <summary>How many ICCID digits from the left are compared. Normally 19.</summary>
        public int IccidCompareLength { get; set; }

        /// <summary>Extra digits on the MCA IMSI that the CPD IMSI does not have.</summary>
        public string McaImsiStrip { get; set; }

        public int BatchNumberToken { get; set; }

        public int BatchNumberLine { get; set; }

        /// <summary>
        /// true  = also check the start/end range and the 01,02,03 sequence
        ///         in the PGP file names.
        /// false = only check that the names start with FilePrefix.
        /// </summary>
        public bool ValidateFileNames { get; set; }

        public DgProfile()
        {
            McaIdColumn = 7;
            McaIccidToken = 0;
            McaImsiToken = 1;
            IccidCompareLength = 19;
            McaImsiStrip = "809";
            ValidateFileNames = true;
            BatchNumberToken = 104;
            BatchNumberLine = 2;
        }

        public override string ToString() { return Name; }
    }

    /// <summary>Shape of Profiles.xml.</summary>
    [XmlRoot("DgProfiles")]
    public class DgProfileFile
    {
        [XmlElement("Profile")]
        public List<DgProfile> Profiles { get; set; }

        public DgProfileFile() { Profiles = new List<DgProfile>(); }
    }

    public static class DgProfiles
    {
        private static readonly object _lock = new object();
        private static List<DgProfile> _profiles;

        /// <summary>Full path of the file the profiles were read from.</summary>
        public static string FilePath { get; private set; }

        /// <summary>Empty when everything loaded cleanly, otherwise what went wrong.</summary>
        public static string LoadMessage { get; private set; }

        public static DgProfile[] All
        {
            get { EnsureLoaded(); return _profiles.ToArray(); }
        }

        /// <summary>Read Profiles.xml again, for example after the operator edited it.</summary>
        public static void Reload()
        {
            lock (_lock) { _profiles = null; }
            EnsureLoaded();
        }

        // =================================================================
        //  LOOKUPS
        // =================================================================
        public static DgProfile ByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            name = name.Trim();
            return All.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>IDC_C1148465C_..._01.zip.pgp -> THALES VODA QUARTER</summary>
        public static DgProfile ByPgpFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            fileName = Path.GetFileName(fileName).Trim();

            return All.Where(p => !string.IsNullOrEmpty(p.FilePrefix) &&
                                  fileName.StartsWith(p.FilePrefix, StringComparison.OrdinalIgnoreCase))
                      .OrderByDescending(p => p.FilePrefix.Length)   // longest prefix wins
                      .FirstOrDefault();
        }

        /// <summary>Looks at the first .pgp file in the folder.</summary>
        public static DgProfile ByFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return null;

            string first = Directory.GetFiles(folder)
                                    .Where(f => string.Equals(Path.GetExtension(f), ".pgp",
                                                              StringComparison.OrdinalIgnoreCase))
                                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                    .FirstOrDefault();

            return first == null ? null : ByPgpFileName(first);
        }

        /// <summary>"RIL_, HES_, IDC_" - used in messages.</summary>
        public static string PrefixList()
        {
            return string.Join(", ", All.Select(p => p.FilePrefix));
        }

        // =================================================================
        //  LOADING
        // =================================================================
        private static void EnsureLoaded()
        {
            lock (_lock)
            {
                if (_profiles != null) return;

                FilePath = ResolveFilePath();
                var messages = new List<string>();
                List<DgProfile> loaded = null;

                try
                {
                    if (File.Exists(FilePath))
                    {
                        using (var reader = new StreamReader(FilePath))
                        {
                            var serializer = new XmlSerializer(typeof(DgProfileFile));
                            var file = (DgProfileFile)serializer.Deserialize(reader);
                            loaded = file == null ? null : file.Profiles;
                        }
                    }
                    else
                    {
                        // First run - drop a file the operator can edit.
                        loaded = BuiltInDefaults();
                        string saveError = TrySave(loaded, FilePath);

                        messages.Add(saveError == null
                            ? "Profile file created:\n" + FilePath +
                              "\n\nYou can edit it in Notepad and restart the tool."
                            : "Profile file could not be created:\n" + FilePath +
                              "\n\n" + saveError + "\n\nBuilt-in profiles are being used.");
                    }
                }
                catch (Exception ex)
                {
                    messages.Add("Profile file could not be read:\n" + FilePath +
                                 "\n\n" + ex.Message +
                                 "\n\nBuilt-in profiles are being used.");
                    loaded = null;
                }

                _profiles = Validate(loaded, messages);
                LoadMessage = messages.Count == 0 ? "" : string.Join("\n\n", messages);
            }
        }

        private static string ResolveFilePath()
        {
            string configured = null;
            try { configured = ConfigurationManager.AppSettings["ProfilesFile"]; }
            catch { configured = null; }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            if (string.IsNullOrWhiteSpace(configured))
                return Path.Combine(baseDir, "Profiles.xml");

            configured = configured.Trim();
            return Path.IsPathRooted(configured) ? configured : Path.Combine(baseDir, configured);
        }

        private static List<DgProfile> Validate(List<DgProfile> loaded, List<string> messages)
        {
            var good = new List<DgProfile>();

            if (loaded != null)
            {
                foreach (DgProfile p in loaded)
                {
                    if (p == null) continue;

                    if (string.IsNullOrWhiteSpace(p.Name))
                    {
                        messages.Add("A profile with no Name was skipped.");
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(p.FilePrefix))
                    {
                        messages.Add("Profile '" + p.Name + "' has no FilePrefix and was skipped.");
                        continue;
                    }
                    if (p.McaIdColumn < 0 || p.McaIccidToken < 0 || p.McaImsiToken < 0)
                    {
                        messages.Add("Profile '" + p.Name + "' has a negative column/token number and was skipped.");
                        continue;
                    }


                    if (p.BatchNumberLine < 0 || p.BatchNumberToken < 0)
                    {
                        messages.Add("Profile '" + p.Name + "' has a bad BatchNumberLine/Token and was skipped.");
                        continue;
                    }
                    DgProfile clash = good.FirstOrDefault(
                        g => string.Equals(g.FilePrefix, p.FilePrefix, StringComparison.OrdinalIgnoreCase));
                    if (clash != null)
                    {
                        messages.Add("Profile '" + p.Name + "' uses the same FilePrefix as '" +
                                     clash.Name + "' and was skipped.");
                        continue;
                    }

                    p.Name = p.Name.Trim();
                    p.FilePrefix = p.FilePrefix.Trim();
                    if (p.IccidCompareLength <= 0) p.IccidCompareLength = 19;

                    good.Add(p);
                }
            }

            if (good.Count == 0)
            {
                messages.Add("No usable profile was found, so the built-in profiles are being used.");
                good = BuiltInDefaults();
            }

            return good;
        }

        private static string TrySave(List<DgProfile> profiles, string path)
        {
            try
            {
                string folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

                var file = new DgProfileFile { Profiles = profiles };
                var serializer = new XmlSerializer(typeof(DgProfileFile));

                using (var writer = new StreamWriter(path, false))
                {
                    serializer.Serialize(writer, file);
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>Writes the current profiles back to the file.</summary>
        public static string Save()
        {
            EnsureLoaded();
            return TrySave(_profiles, FilePath);
        }

        // =================================================================
        //  BUILT-IN FALLBACK  (used only when the file is missing or broken)
        // =================================================================
        private static List<DgProfile> BuiltInDefaults()
        {
            return new List<DgProfile>
            {
                new DgProfile
                {
                    Name              = "THALES JIO",
                    FilePrefix        = "RIL_",
                    ScriptZipName     = "Script_C1138885B_S1286594C.zip",
                    McaIdColumn       = 6,
                    McaIccidToken     = 0,
                    McaImsiToken      = 1,
                    IccidCompareLength= 19,
                    McaImsiStrip      = "809",
                    ValidateFileNames = true
                },

                new DgProfile
                {
                    Name              = "THALES VODA M2M",
                    FilePrefix        = "HES_",
                    ScriptZipName     = "Script_C1148036A_S1291227A.zip",
                    McaIdColumn       = 9,
                    McaIccidToken     = 0,
                    McaImsiToken      = 1,
                    IccidCompareLength= 19,
                    McaImsiStrip      = "809",
                    ValidateFileNames = true
                },

                new DgProfile
                {
                    Name              = "THALES VODA QUARTER",
                    FilePrefix        = "IDC_",
                    ScriptZipName     = "Script_C1148465C_S1299790B.zip",
                    McaIdColumn       = 7,
                    McaIccidToken     = 0,
                    McaImsiToken      = 1,
                    IccidCompareLength= 19,
                    McaImsiStrip      = "809",
                    ValidateFileNames = true
                }
            };
        }
    }
}
