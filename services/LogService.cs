using System.Text.Json;
using HospitalReg.models;

namespace HospitalReg.services
{
    public class LogService
    {
        private string logPath;

        public LogService()
        {
            string logsFolder = Path.Combine(GetProjectFolder(), "logs");
            Directory.CreateDirectory(logsFolder);
            logPath = Path.Combine(logsFolder, "log.json");

            if (!File.Exists(logPath))
            {
                File.WriteAllText(logPath, "[]");
            }
        }

        public void WriteLog(string mesaj)
        {
            try
            {
                List<LogItem> logs = new List<LogItem>();
                if (File.Exists(logPath))
                {
                    string json = File.ReadAllText(logPath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        logs = JsonSerializer.Deserialize<List<LogItem>>(json) ?? new List<LogItem>();
                    }
                }

                logs.Add(new LogItem
                {
                    Tarix = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Mesaj = mesaj
                });

                string newJson = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(logPath, newJson);
            }
            catch
            {
                // log yazilmasa bele proqram dayanmasin
            }
        }

        public static string GetProjectFolder()
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                if (dir.GetFiles("*.csproj").Length > 0)
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return AppContext.BaseDirectory;
        }
    }
}
