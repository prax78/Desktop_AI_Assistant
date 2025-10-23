using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop_Assistant
{
    internal class FindUser
    {

        public static string GetUserInfo()
        {
            try
            {
                var usrObject = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                var actualUser = usrObject.Split("\\")[1];
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command (Get-LocalUser {actualUser} | Select Fullname).FullName",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();
                return output.Trim().ToUpper();
            }
            catch { }




            return "You";
        }
    }

}
