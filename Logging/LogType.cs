namespace MyProject.Business.Logging;

/// <summary>
/// 日志类型枚举，决定日志写入哪个目录。Business 层只关心类型，不关心界面颜色。
/// </summary>
public enum LogType
{
    Product = 0,    // 正常日志：D:\ProductLog
    Exception = 1,  // 异常日志：D:\TryCatchLog
    Mes = 2         // MES 日志：D:\MesLog
}