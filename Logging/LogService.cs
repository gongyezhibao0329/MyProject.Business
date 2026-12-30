using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace MyProject.Business.Logging;

/// <summary>
/// 日志核心服务：写文件、按天分文件、线程安全、触发界面事件、清理过期日志。
/// 不负责界面显示格式和颜色，这些由 UI 的 LogUiRenderer 处理。
/// </summary>
public static class LogService
{
    private static readonly object FileLock = new object(); // 保护文件写入，保证多线程追加不冲突

    private static readonly Dictionary<LogType, string> DirectoryMap = new() // 日志类型到目录的映射
    {
        [LogType.Product] = @"D:\Log\ProductLog",
        [LogType.Exception] = @"D:\Log\TryCatchLog",
        [LogType.Mes] = @"D:\Log\MesLog"
    };

    private const int RetentionDays = 30; // 日志保留天数，启动时清理更早的文件

    /// <summary>
    /// 每写一条日志触发一次，携带原始 LogEntry。UI 订阅后自行渲染显示行和颜色。
    /// </summary>
    public static event Action<LogEntry>? LogAppended;

    public static void Info(string message) => Write(LogType.Product, message); // 正常日志

    public static void Error(string message, Exception? ex = null) // 异常日志，自动拼异常详情
    {
        string full = ex == null
            ? message
            : $"{message}{Environment.NewLine}{ex}";

        Write(LogType.Exception, full);
    }

    public static void Mes(string direction, string payload) // MES 日志，记录方向和报文
    {
        string full = $"方向={direction} 报文={payload}";
        Write(LogType.Mes, full);
    }

    /// <summary>
    /// 清理超过保留天数的日志文件。启动时调用一次，删除失败不阻塞启动。
    /// </summary>
    public static void CleanupOldLogs()
    {
        DateTime cutoff = DateTime.Today.AddDays(-RetentionDays); // 早于该日期的文件删除

        foreach (string dir in DirectoryMap.Values)
        {
            if (!Directory.Exists(dir))
            {
                continue;
            }

            foreach (string file in Directory.GetFiles(dir, "*.txt"))
            {
                string name = Path.GetFileNameWithoutExtension(file);

                if (!DateTime.TryParseExact(
                        name,
                        "yyyyMMdd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime fileDate))
                {
                    continue; // 文件名不是日期格式，跳过，避免误删
                }

                if (fileDate < cutoff)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"删除过期日志失败: {file}, {ex.Message}");
                    }
                }
            }
        }
    }

    private static void Write(LogType type, string fullMessage)
    {
        DateTime now = DateTime.Now;

        WriteToFile(type, now, fullMessage); // 先落盘，保证文件不丢

        LogEntry entry = new LogEntry(now, type, fullMessage); // 只构造业务数据，不拼界面显示行
        LogAppended?.Invoke(entry); // 通知 UI 刷新，订阅者自行处理线程切换和渲染
    }

    private static void WriteToFile(LogType type, DateTime now, string fullMessage)
    {
        try
        {
            string dir = DirectoryMap[type];
            string path = Path.Combine(dir, $"{now:yyyyMMdd}.txt"); // 按天文件，目录区分类型
            string line = $"[{now:yyyy-MM-dd HH:mm:ss}] [{type}] {fullMessage}{Environment.NewLine}";

            lock (FileLock)
            {
                Directory.CreateDirectory(dir); // 目录不存在时自动创建
                File.AppendAllText(path, line, Encoding.UTF8); // 追加写入，跨天自动切新文件
            }
        }
        catch (Exception ex)
        {
            // 临时诊断：写到系统临时目录，不依赖 D 盘
            string diagPath = Path.Combine(Path.GetTempPath(), "MyProject_log_error.txt");
            File.AppendAllText(diagPath, $"{DateTime.Now:HH:mm:ss} [{type}] {ex}{Environment.NewLine}");
        }
    }
}