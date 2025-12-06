namespace RunoutInspection.DataAccess.Sql.Migrations
{
    /// <summary>
    /// 数据库迁移脚本 V2
    /// 添加设备状态追溯字段，扩展 Result 约束支持 Error 状态
    /// </summary>
    public static class Migration_V2
    {
        /// <summary>
        /// 目标版本号
        /// </summary>
        public const int TargetVersion = 2;

        /// <summary>
        /// 版本描述
        /// </summary>
        public const string Description = "添加设备状态追溯字段(Mt1OutputState/ErrorStatus)，扩展Result约束支持Error状态";

        /// <summary>
        /// 检查是否需要迁移的SQL
        /// 检查 Mt1OutputState 列是否存在
        /// </summary>
        public const string CheckMigrationNeeded = @"
SELECT COUNT(*) FROM pragma_table_info('Measurements') WHERE name = 'Mt1OutputState';
";

        /// <summary>
        /// 迁移脚本
        /// SQLite 不支持直接修改 CHECK 约束，需要通过重建表实现
        /// </summary>
        public const string MigrationScript = @"
-- ============================================================
-- 数据库迁移脚本 V2
-- 目标：添加设备状态追溯字段，扩展 Result 约束
-- 注意：此脚本会重建 Measurements 表，请确保先备份数据库！
-- ============================================================

-- 开启外键约束检查（迁移完成后）
PRAGMA foreign_keys = OFF;

-- 步骤1：创建新表（包含新字段和新约束）
CREATE TABLE IF NOT EXISTS Measurements_V2 (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Timestamp       TEXT NOT NULL,
    BitSpecId       INTEGER NOT NULL,
    BitSpecName     TEXT NOT NULL,
    MaxValue        REAL NOT NULL,
    MinValue        REAL NOT NULL,
    Runout          REAL NOT NULL,
    RunoutMin       REAL NOT NULL,
    RunoutMax       REAL NOT NULL,
    Result          INTEGER NOT NULL,
    Mt1OutputState  INTEGER NOT NULL DEFAULT 0,
    ErrorStatus     INTEGER NOT NULL DEFAULT 0,
    Operator        TEXT,
    WorkStation     TEXT,
    BatchNo         TEXT,
    SerialNo        TEXT,
    Comment         TEXT,
    CreatedTime     TEXT NOT NULL,
    FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id) ON DELETE RESTRICT,
    CHECK (Runout >= 0),
    CHECK (Result IN (0, 1, 2))
);

-- 步骤2：复制现有数据到新表
INSERT INTO Measurements_V2 (
    Id, Timestamp, BitSpecId, BitSpecName,
    MaxValue, MinValue, Runout,
    RunoutMin, RunoutMax, Result,
    Mt1OutputState, ErrorStatus,
    Operator, WorkStation, BatchNo, SerialNo, Comment,
    CreatedTime
)
SELECT 
    Id, Timestamp, BitSpecId, BitSpecName,
    MaxValue, MinValue, Runout,
    RunoutMin, RunoutMax, Result,
    0, 0,  -- 旧数据的追溯字段填充默认值
    Operator, WorkStation, BatchNo, SerialNo, Comment,
    CreatedTime
FROM Measurements;

-- 步骤3：删除旧表
DROP TABLE IF EXISTS Measurements;

-- 步骤4：重命名新表
ALTER TABLE Measurements_V2 RENAME TO Measurements;

-- 步骤5：重建索引
CREATE INDEX IF NOT EXISTS idx_measurements_timestamp ON Measurements(Timestamp DESC);
CREATE INDEX IF NOT EXISTS idx_measurements_bitspec ON Measurements(BitSpecId);
CREATE INDEX IF NOT EXISTS idx_measurements_result ON Measurements(Result);
CREATE INDEX IF NOT EXISTS idx_measurements_operator ON Measurements(Operator);
CREATE INDEX IF NOT EXISTS idx_measurements_batchno ON Measurements(BatchNo);
CREATE INDEX IF NOT EXISTS idx_measurements_time_result ON Measurements(Timestamp DESC, Result);

-- 步骤6：记录版本信息
INSERT OR REPLACE INTO DatabaseVersion (Version, AppliedTime, Description) 
VALUES (2, datetime('now'), '添加设备状态追溯字段(Mt1OutputState/ErrorStatus)，扩展Result约束支持Error状态');

-- 重新开启外键约束
PRAGMA foreign_keys = ON;

-- ============================================================
-- 迁移脚本 V2 执行完成
-- ============================================================
";

        /// <summary>
        /// 仅添加新列的简化脚本（如果表结构允许简单修改）
        /// 注意：此脚本不会修改 CHECK 约束
        /// </summary>
        public const string AddColumnsOnlyScript = @"
-- 添加 Mt1OutputState 列（如果不存在）
ALTER TABLE Measurements ADD COLUMN Mt1OutputState INTEGER NOT NULL DEFAULT 0;

-- 添加 ErrorStatus 列（如果不存在）
ALTER TABLE Measurements ADD COLUMN ErrorStatus INTEGER NOT NULL DEFAULT 0;

-- 记录版本信息
INSERT OR REPLACE INTO DatabaseVersion (Version, AppliedTime, Description) 
VALUES (2, datetime('now'), '添加设备状态追溯字段(Mt1OutputState/ErrorStatus)');
";

        /// <summary>
        /// 回滚脚本（如果需要撤销迁移）
        /// 警告：回滚会丢失新增字段的数据！
        /// </summary>
        public const string RollbackScript = @"
-- ============================================================
-- 回滚脚本 V2 -> V1
-- 警告：此操作会丢失 Mt1OutputState 和 ErrorStatus 字段的数据！
-- ============================================================

PRAGMA foreign_keys = OFF;

-- 创建 V1 版本的表结构
CREATE TABLE IF NOT EXISTS Measurements_V1 (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Timestamp       TEXT NOT NULL,
    BitSpecId       INTEGER NOT NULL,
    BitSpecName     TEXT NOT NULL,
    MaxValue        REAL NOT NULL,
    MinValue        REAL NOT NULL,
    Runout          REAL NOT NULL,
    RunoutMin       REAL NOT NULL,
    RunoutMax       REAL NOT NULL,
    Result          INTEGER NOT NULL,
    Operator        TEXT,
    WorkStation     TEXT,
    BatchNo         TEXT,
    SerialNo        TEXT,
    Comment         TEXT,
    CreatedTime     TEXT NOT NULL,
    FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id) ON DELETE RESTRICT,
    CHECK (Runout >= 0),
    CHECK (Result IN (0, 1))
);

-- 复制数据（排除新字段）
INSERT INTO Measurements_V1 (
    Id, Timestamp, BitSpecId, BitSpecName,
    MaxValue, MinValue, Runout,
    RunoutMin, RunoutMax, Result,
    Operator, WorkStation, BatchNo, SerialNo, Comment,
    CreatedTime
)
SELECT 
    Id, Timestamp, BitSpecId, BitSpecName,
    MaxValue, MinValue, Runout,
    RunoutMin, RunoutMax, 
    CASE WHEN Result = 2 THEN 1 ELSE Result END,  -- Error 转为 NG
    Operator, WorkStation, BatchNo, SerialNo, Comment,
    CreatedTime
FROM Measurements;

DROP TABLE IF EXISTS Measurements;
ALTER TABLE Measurements_V1 RENAME TO Measurements;

-- 重建索引
CREATE INDEX IF NOT EXISTS idx_measurements_timestamp ON Measurements(Timestamp DESC);
CREATE INDEX IF NOT EXISTS idx_measurements_bitspec ON Measurements(BitSpecId);
CREATE INDEX IF NOT EXISTS idx_measurements_result ON Measurements(Result);
CREATE INDEX IF NOT EXISTS idx_measurements_operator ON Measurements(Operator);
CREATE INDEX IF NOT EXISTS idx_measurements_batchno ON Measurements(BatchNo);
CREATE INDEX IF NOT EXISTS idx_measurements_time_result ON Measurements(Timestamp DESC, Result);

-- 更新版本记录
DELETE FROM DatabaseVersion WHERE Version = 2;

PRAGMA foreign_keys = ON;
";
    }
}



