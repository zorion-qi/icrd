using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Diagnostics;

namespace BISTel.Common.Data.Server
{
    public class RunCommand
    {
        public RunCommand()
        {

        }

        public String RunProcessCommand(String p_path, String p_arguments)
        {
            string returnVal = "";
            Process process = null;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "Physical Path: ", p_path);
                if (string.IsNullOrEmpty(p_path))
                {
                    p_path = "/var/www/html/CommonWebService";  // test 
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "change Physical Path: ", p_path);
                }
                string javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "JAVA_HOME: ", javaHome);
                if (string.IsNullOrEmpty(javaHome))
                {
                    javaHome = Configuration.GetConfigValue("configuration/general/jformulajavapath/@path", "");
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "change JAVA_HOME: ", javaHome);
                }

                if (javaHome == null)
                {
                    return "JAVA_HOME is not set and could not be found"; ;
                }

                process = new Process();
                string javaPath = javaHome;
                if (javaPath.Contains("/") == false)
                    javaPath = javaHome + "\\bin\\java.exe";
                else
                    javaPath = javaHome + "/bin/java";

                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "JAVA_PATH: ", javaPath);

                ProcessStartInfo pInfo;
                if (javaPath.Contains("/") == false)
                {
                    pInfo = new ProcessStartInfo(javaPath, p_arguments)
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                }
                else
                {
                    // javaPath 기입하여 하면 이상하게 object error 발생. 그래서 따로 기입하는걸로 진행.
                    pInfo = new ProcessStartInfo()
                    {
                        FileName = javaPath,
                        Arguments = p_arguments,
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                }
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "make Process ", "");
                
                pInfo.RedirectStandardInput = true;
                pInfo.RedirectStandardOutput = true;

                pInfo.WorkingDirectory = p_path;
                if (p_path.Contains("/")) //linux
                    p_path = "./";

                if ((process = Process.Start(pInfo)) == null)
                {
                    throw new InvalidOperationException("Process is null");
                }

                string output = process.StandardOutput.ReadToEnd();
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "read Process StandardOutput", output);

                if (output.Length > 0 && output.Contains("Result:"))
                {
                    returnVal = output.Substring(output.IndexOf("Result:") + 7);
                }

                try
                {
                    if (!process.HasExited)
                    {
                        process.Kill();
                    }
                }
                catch (Exception eex)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "exception during process kill", eex.ToString());
                }
            }
            catch (Exception ex)
            {
                returnVal = ex.ToString();
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "exception ", ex.ToString());
            }
            finally
            {
                try
                {
                    if (process != null && !process.HasExited)
                    {
                        process.Kill();
                    }
                }
                catch (Exception eex)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "exception during process kill on finally ", eex.ToString());
                }

                if (process != null)
                {
                    process.Dispose();
                }
            }

            return returnVal.Trim();

        }
    }
}
