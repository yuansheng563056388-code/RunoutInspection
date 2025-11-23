namespace RunoutInspection.DataAccess.Sql
{
    /// <summary>
    /// 数据库建表SQL脚本
    /// 包含所有表结构、索引和约束定义
    /// </summary>
    public static class CreateTables
    {
        /// <summary>
        /// 创建所有表的完整SQL脚本
        /// </summary>
        public const string AllTables = @"
-- ============================================================
-- 螺丝偏摆度检测系统 - 数据库表结构
-- 版本：1.0
-- 创建日期：2025-11-23
-- ============================================================

-- ============================================================
-- 表1：ScrewBitSpecs（批头规格表）
-- 用途：存储螺丝批头规格及允差范围
-- ============================================================
CREATE TABLE IF NOT EXISTS ScrewBitSpecs (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,  -- 主键，自增ID
    Name            TEXT NOT NULL UNIQUE,               -- 规格名称，如 ""Bit-4mm""，唯一约束
    RunoutMin       REAL NOT NULL,                      -- 允差下限（mm）
    RunoutMax       REAL NOT NULL,                      -- 允差上限（mm）
    Description     TEXT,                               -- 描述/备注
    IsActive        INTEGER NOT NULL DEFAULT 1,         -- 是否启用：1=启用，0=禁用（软删除）
    CreatedTime     TEXT NOT NULL,                      -- 创建时间（ISO8601格式：yyyy-MM-dd HH:mm:ss）
    UpdatedTime     TEXT,                               -- 更新时间（ISO8601格式）
    
    -- 约束：确保允差范围有效
    CHECK (RunoutMin >= 0),
    CHECK (RunoutMax > RunoutMin)
);

-- 索引：提升规格名称查询性能
CREATE INDEX IF NOT EXISTS idx_bitspecs_name ON ScrewBitSpecs(Name);

-- 索引：提升按启用状态过滤性能
CREATE INDEX IF NOT EXISTS idx_bitspecs_active ON ScrewBitSpecs(IsActive);

-- ============================================================
-- 表2：Measurements（测量记录表）
-- 用途：存储每次偏摆度测量的完整数据
-- ============================================================
CREATE TABLE IF NOT EXISTS Measurements (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,  -- 主键，自增ID
    Timestamp       TEXT NOT NULL,                      -- 测量时间（ISO8601格式）
    
    -- 关联批头规格
    BitSpecId       INTEGER NOT NULL,                   -- 批头规格ID（外键）
    BitSpecName     TEXT NOT NULL,                      -- 批头规格名称（冗余存储，便于历史查询）
    
    -- 测量数据
    MaxValue        REAL NOT NULL,                      -- 峰值（mm）
    MinValue        REAL NOT NULL,                      -- 谷值（mm）
    Runout          REAL NOT NULL,                      -- 偏摆度（mm）= MaxValue - MinValue
    
    -- 判定信息（记录测量时的允差，用于历史追溯）
    RunoutMin       REAL NOT NULL,                      -- 当时的允差下限
    RunoutMax       REAL NOT NULL,                      -- 当时的允差上限
    Result          INTEGER NOT NULL,                   -- 判定结果：0=NG, 1=OK
    
    -- 可追溯信息
    Operator        TEXT,                               -- 操作员
    WorkStation     TEXT,                               -- 工位号
    BatchNo         TEXT,                               -- 批次号（可选）
    SerialNo        TEXT,                               -- 序列号（可选）
    Comment         TEXT,                               -- 备注
    
    -- 审计字段
    CreatedTime     TEXT NOT NULL,                      -- 记录创建时间
    
    -- 外键约束
    FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id) ON DELETE RESTRICT,
    
    -- 约束：确保测量数据有效
    CHECK (Runout >= 0),
    CHECK (Result IN (0, 1))
);

-- 索引：按测量时间查询（最常用）
CREATE INDEX IF NOT EXISTS idx_measurements_timestamp ON Measurements(Timestamp DESC);

-- 索引：按批头规格查询
CREATE INDEX IF NOT EXISTS idx_measurements_bitspec ON Measurements(BitSpecId);

-- 索引：按判定结果查询
CREATE INDEX IF NOT EXISTS idx_measurements_result ON Measurements(Result);

-- 索引：按操作员查询
CREATE INDEX IF NOT EXISTS idx_measurements_operator ON Measurements(Operator);

-- 索引：按批次号查询
CREATE INDEX IF NOT EXISTS idx_measurements_batchno ON Measurements(BatchNo);

-- 复合索引：按时间范围和结果组合查询（性能优化）
CREATE INDEX IF NOT EXISTS idx_measurements_time_result ON Measurements(Timestamp DESC, Result);

-- ============================================================
-- 表3：SystemConfig（系统配置表）
-- 用途：存储系统运行时配置参数
-- ============================================================
CREATE TABLE IF NOT EXISTS SystemConfig (
    Key             TEXT PRIMARY KEY,                   -- 配置键（唯一），如 ""Device.IpAddress""
    Value           TEXT NOT NULL,                      -- 配置值（字符串格式）
    Type            TEXT NOT NULL DEFAULT 'String',     -- 值类型：String/Int/Double/Bool
    Category        TEXT,                               -- 配置分类：Device/Measurement/UI/System
    Description     TEXT,                               -- 配置说明
    UpdatedTime     TEXT NOT NULL,                      -- 更新时间（ISO8601格式）
    
    -- 约束：限制Type字段的有效值
    CHECK (Type IN ('String', 'Int', 'Double', 'Bool'))
);

-- 索引：按配置分类查询
CREATE INDEX IF NOT EXISTS idx_config_category ON SystemConfig(Category);

-- ============================================================
-- 初始配置数据（可选）
-- 如果需要预设默认配置，取消下方注释
-- ============================================================
/*
INSERT OR IGNORE INTO SystemConfig (Key, Value, Type, Category, Description, UpdatedTime) VALUES
    ('Device.IpAddress', '192.168.1.100', 'String', 'Device', '传感器网关IP地址', datetime('now')),
    ('Device.Port', '502', 'Int', 'Device', 'ModbusTCP端口号', datetime('now')),
    ('Device.Timeout', '5000', 'Int', 'Device', '通讯超时时间（毫秒）', datetime('now')),
    ('Device.UnitId', '1', 'Int', 'Device', 'Modbus单元标识符', datetime('now')),
    ('Measurement.DefaultSpecId', '0', 'Int', 'Measurement', '默认批头规格ID', datetime('now')),
    ('Measurement.SamplingInterval', '100', 'Int', 'Measurement', '采样间隔（毫秒）', datetime('now')),
    ('Measurement.MeasurementDuration', '2000', 'Int', 'Measurement', '测量持续时间（毫秒）', datetime('now')),
    ('System.DataRetentionDays', '365', 'Int', 'System', '数据保留天数', datetime('now')),
    ('System.AutoBackup', 'true', 'Bool', 'System', '是否自动备份', datetime('now')),
    ('System.LogLevel', 'Debug', 'String', 'System', '日志级别', datetime('now'));
*/

-- ============================================================
-- 数据库版本信息表（用于数据库迁移）
-- ============================================================
CREATE TABLE IF NOT EXISTS DatabaseVersion (
    Version         INTEGER PRIMARY KEY,                -- 数据库版本号
    AppliedTime     TEXT NOT NULL,                      -- 应用时间
    Description     TEXT                                -- 版本说明
);

-- 插入初始版本信息
INSERT OR IGNORE INTO DatabaseVersion (Version, AppliedTime, Description) VALUES
    (1, datetime('now'), '初始版本：创建基础表结构');

-- ============================================================
-- 建表脚本结束
-- ============================================================
";

        /// <summary>
        /// 创建批头规格表的SQL脚本
        /// </summary>
        public const string CreateScrewBitSpecsTable = @"
CREATE TABLE IF NOT EXISTS ScrewBitSpecs (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Name            TEXT NOT NULL UNIQUE,
    RunoutMin       REAL NOT NULL,
    RunoutMax       REAL NOT NULL,
    Description     TEXT,
    IsActive        INTEGER NOT NULL DEFAULT 1,
    CreatedTime     TEXT NOT NULL,
    UpdatedTime     TEXT,
    CHECK (RunoutMin >= 0),
    CHECK (RunoutMax > RunoutMin)
);

CREATE INDEX IF NOT EXISTS idx_bitspecs_name ON ScrewBitSpecs(Name);
CREATE INDEX IF NOT EXISTS idx_bitspecs_active ON ScrewBitSpecs(IsActive);
";

        /// <summary>
        /// 创建测量记录表的SQL脚本
        /// </summary>
        public const string CreateMeasurementsTable = @"
CREATE TABLE IF NOT EXISTS Measurements (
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

CREATE INDEX IF NOT EXISTS idx_measurements_timestamp ON Measurements(Timestamp DESC);
CREATE INDEX IF NOT EXISTS idx_measurements_bitspec ON Measurements(BitSpecId);
CREATE INDEX IF NOT EXISTS idx_measurements_result ON Measurements(Result);
CREATE INDEX IF NOT EXISTS idx_measurements_operator ON Measurements(Operator);
CREATE INDEX IF NOT EXISTS idx_measurements_batchno ON Measurements(BatchNo);
CREATE INDEX IF NOT EXISTS idx_measurements_time_result ON Measurements(Timestamp DESC, Result);
";

        /// <summary>
        /// 创建系统配置表的SQL脚本
        /// </summary>
        public const string CreateSystemConfigTable = @"
CREATE TABLE IF NOT EXISTS SystemConfig (
    Key             TEXT PRIMARY KEY,
    Value           TEXT NOT NULL,
    Type            TEXT NOT NULL DEFAULT 'String',
    Category        TEXT,
    Description     TEXT,
    UpdatedTime     TEXT NOT NULL,
    CHECK (Type IN ('String', 'Int', 'Double', 'Bool'))
);

CREATE INDEX IF NOT EXISTS idx_config_category ON SystemConfig(Category);
";

        /// <summary>
        /// 创建数据库版本表的SQL脚本
        /// </summary>
        public const string CreateDatabaseVersionTable = @"
CREATE TABLE IF NOT EXISTS DatabaseVersion (
    Version         INTEGER PRIMARY KEY,
    AppliedTime     TEXT NOT NULL,
    Description     TEXT
);

INSERT OR IGNORE INTO DatabaseVersion (Version, AppliedTime, Description) VALUES
    (1, datetime('now'), '初始版本：创建基础表结构');
";

        /// <summary>
        /// 插入默认系统配置的SQL脚本
        /// </summary>
        public const string InsertDefaultConfig = @"
INSERT OR IGNORE INTO SystemConfig (Key, Value, Type, Category, Description, UpdatedTime) VALUES
    ('Device.IpAddress', '192.168.1.100', 'String', 'Device', '传感器网关IP地址', datetime('now')),
    ('Device.Port', '502', 'Int', 'Device', 'ModbusTCP端口号', datetime('now')),
    ('Device.Timeout', '5000', 'Int', 'Device', '通讯超时时间（毫秒）', datetime('now')),
    ('Device.UnitId', '1', 'Int', 'Device', 'Modbus单元标识符', datetime('now')),
    ('Device.AutoReconnect', 'true', 'Bool', 'Device', '是否自动重连', datetime('now')),
    ('Measurement.DefaultSpecId', '0', 'Int', 'Measurement', '默认批头规格ID', datetime('now')),
    ('Measurement.SamplingInterval', '100', 'Int', 'Measurement', '采样间隔（毫秒）', datetime('now')),
    ('Measurement.MeasurementDuration', '2000', 'Int', 'Measurement', '测量持续时间（毫秒）', datetime('now')),
    ('System.DataRetentionDays', '365', 'Int', 'System', '数据保留天数', datetime('now')),
    ('System.AutoBackup', 'true', 'Bool', 'System', '是否自动备份', datetime('now')),
    ('System.LogLevel', 'Debug', 'String', 'System', '日志级别', datetime('now'));
";

        /// <summary>
        /// 插入示例批头规格的SQL脚本（用于测试）
        /// </summary>
        public const string InsertSampleSpecs = @"
INSERT OR IGNORE INTO ScrewBitSpecs (Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime) VALUES
    ('Bit-3mm', 0.0, 0.05, '3mm螺丝批头，允差±0.05mm', 1, datetime('now'), datetime('now')),
    ('Bit-4mm', 0.0, 0.08, '4mm螺丝批头，允差±0.08mm', 1, datetime('now'), datetime('now')),
    ('Bit-5mm', 0.0, 0.10, '5mm螺丝批头，允差±0.10mm', 1, datetime('now'), datetime('now')),
    ('Bit-6mm', 0.0, 0.12, '6mm螺丝批头，允差±0.12mm', 1, datetime('now'), datetime('now'));
";

        /// <summary>
        /// 删除所有表的SQL脚本（用于测试环境重置，生产环境慎用！）
        /// </summary>
        public const string DropAllTables = @"
DROP TABLE IF EXISTS Measurements;
DROP TABLE IF EXISTS ScrewBitSpecs;
DROP TABLE IF EXISTS SystemConfig;
DROP TABLE IF EXISTS DatabaseVersion;
";
    }
}

