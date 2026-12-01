using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegrateConsoleAPI
{
    internal class Logger
    {
        public void CreateLog(string Message)
        {
            try
            {
                string logFilePath = "C:\\Users\\hp\\OneDrive - De Montfort University\\Documents\\IntegrateConsoleAPI\\TextFile1.txt";

                // create or append to the log file
                StreamWriter sw = File.AppendText(logFilePath);

                // write the timestamp and log message to the file
                string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                sw.WriteLine(timeStamp + " - " + Message);

                // close the stream writer
                sw.Close();

            }
            catch (Exception ex)
            {
                // logging failed
            }

        }
    }
}
