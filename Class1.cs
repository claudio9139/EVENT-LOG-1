using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Log
{
    internal class Class1
    {


        public class EventLogger
        {
            private static readonly string LogFilePath = "C:\\Users\\admin\\Documents\\VISUAL\\CPF6\\POO\\Persona\\EventLog\\ErrorLog.csv";

            public static void LogErrorToCsv(Exception ex, string additionalInfo = "")
            {
                try
                {
                    // Prepare the log entry
                    StringBuilder logEntry = new StringBuilder();
                    logEntry.Append($"\"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\",");
                    logEntry.Append($"\"Error\",");
                    logEntry.Append($"\"{ex.GetType().Name}\",");
                    logEntry.Append($"\"{ex.Message.Replace("\"", "\"\"")}\","); // Escape double quotes
                    //logEntry.Append($"\"{ex.StackTrace.Replace("\"", "\"\"")}\","); // Escape double quotes
                    //logEntry.Append($"\"{ex.StackTrace.Replace("\"", "\"\"")}\","); // Escape double quotes
                    //logEntry.Append($"\"{additionalInfo.Replace("\"", "\"\"")}\"\n\n"); // Escape double quotes

                    // Check if the file exists; if not, write the header
                    if (!File.Exists(LogFilePath))
                    {
                        File.AppendAllText(LogFilePath, "Timestamp,Level,ExceptionType,Message,StackTrace,AdditionalInfo" + Environment.NewLine);
                    }

                    // Append the log entry to the CSV file
                    File.AppendAllText(LogFilePath, logEntry.ToString() + Environment.NewLine);
                }
                catch (Exception logEx)
                {
                    // Handle potential errors during logging itself (e.g., file access issues)
                    Console.WriteLine($"Error during logging: {logEx.Message}");
                    //RAMA NUEVA 235
                }
            }
        }










    }
}
