namespace MyProject.Business.Data;

/// <summary>
/// 数据库连接和表信息集中配置。
/// </summary>
public static class DatabaseSettings
{
    public const string Server = "127.0.0.1"; // MySQL 地址
    public const int Port = 3306;             // MySQL 端口
    public const string Database = "injection"; // 数据库名
    public const string TableName = "cellinfo"; // 数据表名
    public const string User = "root";          // 数据库用户
    public const string Password = "w3306";     // 数据库密码
    public const string KeyColumn = "Id";       // 自增主键字段名

    public static string ConnectionString =>
        $"Server={Server};Port={Port};Database={Database};User ID={User};Password={Password};CharSet=utf8mb4;Connection Timeout=5;";
}