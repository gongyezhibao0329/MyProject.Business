using MyProject.Business.Contracts;
using MyProject.Business.Data;

namespace MyProject.Business.Services;

/// <summary>
/// cellinfo 业务服务实现。当前只做查询转发，后续排序、过滤、异常包装都在这里扩展。
/// </summary>
public sealed class CellInfoService : ICellInfoService
{
    public Task<CellInfoLoadResult> LoadAsync(
    int maxRows,
    string? sortColumn = null,
    bool ascending = false,
    string? searchKeyword = null,
    CancellationToken cancellationToken = default)
    {
        return CellInfoRepository.LoadAsync(
            maxRows, sortColumn, ascending, searchKeyword, cancellationToken);
    }
}