using Card_Perso_Data_Processing_Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gui_Tools
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Enable >260 character paths and "\\?\" support across the entire .NET 4.8 app
            AppContext.SetSwitch("Switch.System.IO.UseLegacyPathHandling", false);
            AppContext.SetSwitch("Switch.System.IO.BlockLongPaths", false);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Thales_DG_Tool_1());


            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Thales_DG_Tool_1 labelMaker = new Thales_DG_Tool_1();
            //Application.Run(labelMaker);

            //Label_Maker labelMaker = new Label_Maker();
            //Application.Run(labelMaker);
            //Application.Run(new Thales_DG_Tool());
            //Application.Run(new Thales_Data_Tool());
        }
    }
}
