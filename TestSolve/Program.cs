using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestSolve
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            Application.Run(new ShiftMaster());
            Application.Run(new TutorMaster());
            Application.Run(new PlanMaster());
            Application.Run(new MemberMaster());
            Application.Run(new BookNow());
            Application.Run(new RecieptVoucher());
        }
    }
}
