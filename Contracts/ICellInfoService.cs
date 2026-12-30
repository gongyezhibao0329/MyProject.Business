using MyProject.Business.Data;

namespace MyProject.Business.Contracts;

/// <summary>
/// cellinfo 业务接口。UI 只依赖这个接口，不直接依赖具体实现类。
/// 后续更换实现或加反射工厂时，UI 调用点不变。
/// </summary>
public interface ICellInfoService
{
    /// <summary>
    /// 加载 cellinfo 最新数据。
    /// maxRows 由 UI 从配置传入，Business 不直接读 UI 的设置。
    /// </summary>
    Task<CellInfoLoadResult> LoadAsync(
    int maxRows,
    string? sortColumn = null,
    bool ascending = false,
    string? searchKeyword = null,
    CancellationToken cancellationToken = default);
}