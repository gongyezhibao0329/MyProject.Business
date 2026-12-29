namespace MyProject.Business.Logging;

/// <summary>
/// 单条日志的业务数据结构。
/// 只保留时间、类型、完整内容；界面显示行和颜色由 UI 层 LogUiRenderer 生成。
/// </summary>
public sealed class LogEntry
{
    public DateTime Timestamp { get; }   // 日志产生时间
    public LogType Type { get; }         // 日志类型
    public string FullMessage { get; }   // 写文件的完整内容，不含时间戳和前缀

    public LogEntry(DateTime timestamp, LogType type, string fullMessage)
    {
        Timestamp = timestamp;
        Type = type;
        FullMessage = fullMessage;
    }
}