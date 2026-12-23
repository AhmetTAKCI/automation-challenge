/*
 * Ranorex test yürütücüsünün giriş noktası (Ranorex şablonu).
 */
using System;
using Ranorex;
using Ranorex.Core.Reporting;
using Ranorex.Core.Testing;

namespace BayiPortali
{
    class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            Keyboard.AbortKey = System.Windows.Forms.Keys.Pause;
            int error = 0;

            try
            {
                error = TestSuiteRunner.Run(typeof(Program), Environment.CommandLine);
            }
            catch (Exception e)
            {
                Report.Error("Unexpected exception occurred: " + e.ToString());
                error = -1;
            }
            return error;
        }
    }
}
