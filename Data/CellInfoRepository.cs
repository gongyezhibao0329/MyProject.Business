using System.Data;
using MySqlConnector;

namespace MyProject.Business.Data;

/// <summary>
/// cellinfo 表加载结果：DataTable 是数据，ColumnComments 是“字段名 -> 表头显示文本”的映射。
/// </summary>
public sealed record CellInfoLoadResult(
    DataTable Data,
    IReadOnlyDictionary<string, string> ColumnComments);

/// <summary>
/// cellinfo 表数据访问类：负责读取字段注释和最新数据。
/// </summary>
public static class CellInfoRepository
{
    public static async Task<CellInfoLoadResult> LoadAsync(
    int maxRows,
    string? sortColumn = null,
    bool ascending = false,
    string? searchKeyword = null,
    CancellationToken cancellationToken = default)
    {
        maxRows = Math.Clamp(maxRows, 1, 10000);

        using var connection = new MySqlConnection(DatabaseSettings.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        Dictionary<string, string> comments =
            await LoadColumnCommentsAsync(connection, cancellationToken);
        DataTable data =
            await LoadDataAsync(connection, maxRows, sortColumn, ascending, searchKeyword, cancellationToken);

        return new CellInfoLoadResult(data, comments);
    }

    private static async Task<Dictionary<string, string>> LoadColumnCommentsAsync(
        MySqlConnection connection,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        const string sql = @"
SELECT COLUMN_NAME, COLUMN_COMMENT
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = @schema AND TABLE_NAME = @table
ORDER BY ORDINAL_POSITION;";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@schema", DatabaseSettings.Database);
        command.Parameters.AddWithValue("@table", DatabaseSettings.TableName);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            string columnName = reader.GetString(0);
            string comment = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);

            result[columnName] = string.IsNullOrWhiteSpace(comment) ? columnName : comment;
        }

        return result;
    }

    private static async Task<DataTable> LoadDataAsync(
    MySqlConnection connection,
    int maxRows,
    string? sortColumn,
    bool ascending,
    string? searchKeyword,
    CancellationToken cancellationToken)
    {
        string orderColumn = string.IsNullOrWhiteSpace(sortColumn)
            ? DatabaseSettings.KeyColumn
            : sortColumn;

        string direction = ascending ? "ASC" : "DESC";

        string whereClause = string.Empty;
        MySqlParameter? keywordParameter = null;

        if (!string.IsNullOrWhiteSpace(searchKeyword))
        {
            // 转义 LIKE 通配符，避免用户输入 % 或 _ 变成通配匹配
            string escaped = searchKeyword
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");

            whereClause = "WHERE `KeyName` LIKE @keyword ";
            keywordParameter = new MySqlParameter("@keyword", $"%{escaped}%");
        }

        string sql = $@"
SELECT *
FROM `{DatabaseSettings.TableName}`
{whereClause}
ORDER BY `{orderColumn}` {direction}
LIMIT {maxRows};";

        using var command = new MySqlCommand(sql, connection);

        if (keywordParameter != null)
        {
            command.Parameters.Add(keywordParameter);
        }

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var table = new DataTable();
        table.Load(reader);

        return table;
    }
}