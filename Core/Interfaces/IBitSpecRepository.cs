using System.Collections.Generic;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;

namespace RunoutInspection.Core.Interfaces
{
    /// <summary>
    /// 批头规格仓储接口
    /// 封装ScrewBitSpec表的所有数据库操作
    /// </summary>
    public interface IBitSpecRepository
    {
        /// <summary>
        /// 添加新规格
        /// </summary>
        /// <param name="spec">批头规格实体</param>
        /// <returns>新规格的ID</returns>
        Task<int> AddAsync(ScrewBitSpec spec);

        /// <summary>
        /// 更新规格信息
        /// </summary>
        /// <param name="spec">批头规格实体（必须包含有效ID）</param>
        Task UpdateAsync(ScrewBitSpec spec);

        /// <summary>
        /// 删除规格
        /// </summary>
        /// <param name="id">规格ID</param>
        /// <returns>是否删除成功</returns>
        /// <remarks>
        /// 注意：如果该规格有关联的测量记录，应该拒绝删除或使用软删除（设置IsActive=false）
        /// </remarks>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 根据ID获取规格
        /// </summary>
        /// <param name="id">规格ID</param>
        /// <returns>批头规格实体（不存在返回null）</returns>
        Task<ScrewBitSpec> GetByIdAsync(int id);

        /// <summary>
        /// 获取所有规格（包括未启用的）
        /// </summary>
        /// <returns>所有批头规格列表</returns>
        Task<List<ScrewBitSpec>> GetAllAsync();

        /// <summary>
        /// 获取所有启用的规格
        /// </summary>
        /// <returns>已启用的批头规格列表</returns>
        Task<List<ScrewBitSpec>> GetActiveAsync();

        /// <summary>
        /// 检查规格名称是否已存在
        /// </summary>
        /// <param name="name">规格名称</param>
        /// <param name="excludeId">排除的ID（用于更新时检查，null表示不排除）</param>
        /// <returns>true表示名称已存在</returns>
        Task<bool> IsNameExistsAsync(string name, int? excludeId = null);

        /// <summary>
        /// 检查规格是否有关联的测量记录
        /// </summary>
        /// <param name="id">规格ID</param>
        /// <returns>true表示有关联记录</returns>
        Task<bool> HasMeasurementsAsync(int id);
    }
}
