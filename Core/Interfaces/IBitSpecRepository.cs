using System.Collections.Generic;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;

namespace RunoutInspection.Core.Interfaces
{
    // 批头规格仓储接口
    //封装ScrewBitSpec表的所有数据库操作
    public interface IBitSpecRepository
    {
        ///添加新规格
        Task<int> AddAsync(ScrewBitSpec spec);

        /// 更新规格信息
        Task UpdateAsync(ScrewBitSpec spec);

        /// 删除规格
        /// id：规格ID
        /// returns是否删除成功
        /// 注意：如果该规格有关联的测量记录，应该拒绝删除或使用软删除（设置IsActive=false）
        Task<bool> DeleteAsync(int id);

        /// 根据ID获取规格
        /// id：规格ID
        /// 批头规格实体
        Task<ScrewBitSpec> GetByIdAsync(int id);

        /// 获取所有规格（包括未启用的）
        /// returns所有批头规格列表
        Task<List<ScrewBitSpec>> GetAllAsync();

        /// 获取所有启用的规格
        ///returns已启用的批头规格列表
        Task<List<ScrewBitSpec>> GetActiveAsync();

        /// 检查规格名称是否已存在
        /// <param name="name">规格名称</param>
        /// <param name="excludeId">排除的ID（用于更新时检查，null表示不排除）</param>
        /// <returns>true表示名称已存在</returns>
        Task<bool> IsNameExistsAsync(string name, int? excludeId = null);

        /// 检查规格是否有关联的测量记录
        /// id规格ID
        /// returns为true表示有关联记录
        Task<bool> HasMeasurementsAsync(int id);
    }
}
