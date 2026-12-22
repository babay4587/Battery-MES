using BatteryMes.Api.Auth;
using MySqlConnector;
using SqlSugar;

namespace BatteryMes.Api.Data;

public static class DatabaseBootstrap
{
    private static readonly (string Nid, string Name, int Level)[] Levels =
    [
        ("ENTERPRISE", "企业", 1),
        ("SITE", "基地", 2),
        ("WORKSHOP", "车间", 3),
        ("SECTION", "工段", 4),
        ("EQUIPMENT", "设备", 5),
        ("STATION", "工位", 6),
    ];

    public static void Ensure(ISqlSugarClient db, IConfiguration configuration, ILogger logger)
    {
        var connectionString = configuration.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("缺少 ConnectionStrings:MySql");
        CreateDatabase(connectionString);

        var sqlDirectory = Path.Combine(AppContext.BaseDirectory, "Sql");
        if (!Directory.Exists(sqlDirectory))
        {
            throw new InvalidOperationException($"找不到建表脚本目录 {sqlDirectory}");
        }

        foreach (var sqlPath in Directory.GetFiles(sqlDirectory, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            foreach (var statement in SplitStatements(File.ReadAllText(sqlPath)))
            {
                db.Ado.ExecuteCommand(statement);
            }
        }

        EnsureColumn(db, "EAM_DEV", "OPERATION", "VARCHAR(64) NULL");
        EnsureColumn(db, "EAM_DEV", "LINE", "VARCHAR(64) NULL");
        EnsureColumn(db, "EAM_DEV", "DEV_CATEGORY_ID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "MATERIAL_CODE", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "MATERIAL_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "PROCESS_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "PROCESS_VERSION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "PROCESS_OP_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "CURR_OPERATION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "OPERATION_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "ORDER_TYPE", "VARCHAR(32) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "CUSTOMER_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "RECIPE_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "RECIPE_CODE", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "REVISION_STATUS", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "LOT_NO1", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_RESOURCE_CONTENT", "LOT_NO2", "VARCHAR(128) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "PROCESS_OP_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "OPERATION_NAME", "VARCHAR(200) NULL");
        EnsureProcessMasterColumns(db);
        EnsureRecipeColumns(db);
        db.Ado.ExecuteCommand("""
            UPDATE PDM_RECIPE_STEP
            SET RECIPE_STEP_NID = NID
            WHERE RECIPE_STEP_NID IS NULL OR RECIPE_STEP_NID = ''
            """);
        db.Ado.ExecuteCommand("""
            UPDATE PDM_PROCESS_OPERATION
            SET PROCESS_OP_NID = NID
            WHERE PROCESS_OP_NID IS NULL OR PROCESS_OP_NID = ''
            """);
        EnsureOrderMasterColumns(db);
        db.Ado.ExecuteCommand("""
            UPDATE POM_ORDER
            SET NID = ORDER_NO
            WHERE NID IS NULL OR NID = ''
            """);
        db.Ado.ExecuteCommand("""
            UPDATE POM_ORDER_LINK
            SET ID = NID
            WHERE ID IS NULL OR ID = ''
            """);
        EnsureColumn(db, "PRD_PARA_CELL", "PARAM_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_PARA_CELL", "TARGET_VALUE", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_PARA_CELL", "UPPER_VALUE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_PARA_CELL", "LOWER_VALUE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_PARA_CELL", "UPPER_CONTROL_LIMIT", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_PARA_CELL", "LOWER_CONTROL_LIMIT", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "CUSTOMER_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "IS_REWORK", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PRD_CONTAINER_WIP", "HC_RCP", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_CONTAINER_WIP", "FR_RCP", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_CONTAINER_WIP", "TH_RCP", "VARCHAR(128) NULL");
        EnsureColumn(db, "PRD_CONTAINER_WIP", "DCIR_RCP", "VARCHAR(128) NULL");
        EnsureColumn(db, "EM_DI_EXEC_PARAM", "FLAG_TYPE", "VARCHAR(64) NULL");
        EnsureColumn(db, "EAM_DEV", "PLANT", "VARCHAR(32) NULL");
        EnsureColumn(db, "EAM_DEV", "DEV_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION_PARAM", "PROCESS_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION_PARAM", "PARAM_LEVEL", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PRD_OPERATION_MAPPING", "TABLE_PARA", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "ACT_START_DATE", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "MODIFY_TIME", "DATETIME NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "NEXT_OPERATION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "RETURN_OPERATION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "REWORK_STATUS", "VARCHAR(32) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "IS_B", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PRD_WIP_CELL", "MATERIAL_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "ORDER_TYPE", "VARCHAR(32) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "IN_TIME", "DATETIME NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "OUT_TIME", "DATETIME NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "OP_TYPE", "INT NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "CREATE_BY", "VARCHAR(64) NULL");
        EnsureColumn(db, "PRD_WIP_CELL", "MODIFY_BY", "VARCHAR(64) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "PLANT", "VARCHAR(32) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "WAREHOUSE_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "MATERIAL_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "UOM", "VARCHAR(64) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "INSTOCK_QTY", "DECIMAL(18,4) NOT NULL DEFAULT 0");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "CONSUME_QTY", "DECIMAL(18,4) NOT NULL DEFAULT 0");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "RETURN_QTY", "DECIMAL(18,4) NOT NULL DEFAULT 0");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "MATERIAL_STATUS", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "CREATE_BY", "VARCHAR(64) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "SAP_WAREHOUSE_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "MM_MATERIAL_STOCK_DETAIL", "RECEIPT_BATCH", "VARCHAR(128) NULL");
        db.Ado.ExecuteCommand("""
            UPDATE MM_MATERIAL_STOCK_DETAIL
            SET INSTOCK_QTY = REMAIN_QTY
            WHERE DELETE_FLAG = 0 AND INSTOCK_QTY = 0 AND REMAIN_QTY > 0
            """);
        EnsureColumn(db, "SYSTEMCFGDETAIL", "CFGDETAILVALUE2", "VARCHAR(128) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "LINE", "VARCHAR(64) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "MATERIAL_CODE", "VARCHAR(128) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "OCV2_VOLTAGE", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "OCV2_TIME", "DATETIME NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "OCV3_VOLTAGE", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "OCV3_TIME", "DATETIME NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "K_OK", "VARCHAR(16) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "FIELD72", "VARCHAR(32) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "FIELD73", "VARCHAR(64) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "FIELD199", "VARCHAR(64) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "FIELD200", "VARCHAR(64) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING3036", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING3045", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING3054", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING3063", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING3072", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING_CAPACITY", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING_END_CAPACITY", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "RP_PARAM_COLLECT", "GRADING_COUNT", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "RP_PARAM_COLLECT", "ADJUOCV_COUNT", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "RP_PARAM_COLLECT", "MODIFY_TIME", "DATETIME NULL");
        db.Ado.ExecuteCommand("""
            CREATE OR REPLACE VIEW V_EAM_DEV AS
            SELECT NID, DEV_CODE, DEV_STATUS, OPERATION, LINE, DEV_CATEGORY_ID, PLANT, DEV_NAME, DELETE_FLAG
            FROM EAM_DEV
            """);
        db.Ado.ExecuteCommand("""
            CREATE OR REPLACE VIEW V_PRD_RESOURCE_CONTENT AS
            SELECT NID, EQUIPMENT_CODE, ORDER_NO, MATERIAL_CODE, MATERIAL_NAME, PROCESS_NID, PROCESS_VERSION, PROCESS_OP_NID,
                   CURR_OPERATION, OPERATION_NAME, ORDER_TYPE, CUSTOMER_NAME, RECIPE_NID, RECIPE_CODE, REVISION_STATUS,
                   LOT_NO1, LOT_NO2, DELETE_FLAG
            FROM PRD_RESOURCE_CONTENT
            """);
        db.Ado.ExecuteCommand("""
            CREATE OR REPLACE VIEW V_PDM_RECIPE_STEP AS
            SELECT NID, RECIPE_NID, STEP_SEQUENCE, STEP_CLASS, STEP_TYPE, MATERIAL_CODE, MATERIAL_NAME, QUANTITY, BASIC_UOM,
                   FEEDING_PORTNO, PARAM_CODE, PARAM_NAME, TARGET_VALUE, UPPER_VALUE, LOWER_VALUE, UPPER_CONTROL_LIMIT,
                   LOWER_CONTROL_LIMIT, IS_UPLOAD, DELETE_FLAG
            FROM PDM_RECIPE_STEP
            WHERE DELETE_FLAG = 0
            """);

        SeedLevels(db);
        SeedAdmin(db, configuration, logger);
        logger.LogInformation("MySQL 已就绪，登录表和工厂模型表已检查");
    }

    private static void CreateDatabase(string connectionString)
    {
        var builder = new MySqlConnectionStringBuilder(connectionString);
        var database = builder.Database;
        if (string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException("连接串里缺少 Database");
        }

        builder.Database = "";
        using var connection = new MySqlConnection(builder.ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE IF NOT EXISTS `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci";
        command.ExecuteNonQuery();
    }

    private static void SeedLevels(ISqlSugarClient db)
    {
        foreach (var (nid, name, level) in Levels)
        {
            if (db.Queryable<FmLevel>().Any(item => item.Nid == nid))
            {
                continue;
            }

            db.Insertable(new FmLevel
            {
                Nid = nid,
                Name = name,
                Description = name,
                Level = level,
            }).ExecuteCommand();
        }
    }

    private static void SeedAdmin(ISqlSugarClient db, IConfiguration configuration, ILogger logger)
    {
        const string roleId = "role-mes-admin";
        if (!db.Queryable<SysRole>().Any(item => item.RoleId == roleId))
        {
            db.Insertable(new SysRole
            {
                RoleId = roleId,
                RoleCode = "MES_ADMIN",
                RoleName = "系统管理员",
            }).ExecuteCommand();
        }

        var loginName = configuration["Seed:AdminLoginName"] ?? "admin";
        if (db.Queryable<SysUser>().Any(item => item.LoginName == loginName))
        {
            return;
        }

        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("没有配置 Seed:AdminPassword，跳过初始管理员");
            return;
        }

        var userId = "user-admin";
        db.Insertable(new SysUser
        {
            UserId = userId,
            LoginName = loginName,
            DisplayName = configuration["Seed:AdminDisplayName"] ?? "系统管理员",
            PasswordHash = PasswordHasher.Hash(password),
            IsEnabled = 1,
            CreateOn = DateTime.Now,
        }).ExecuteCommand();
        db.Insertable(new SysUserRole { UserId = userId, RoleId = roleId }).ExecuteCommand();
        logger.LogInformation("已创建初始管理员 {LoginName}", loginName);
    }

    private static void EnsureProcessMasterColumns(ISqlSugarClient db)
    {
        EnsureColumn(db, "PDM_PROCESS", "PLANT", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS", "PRODUCTION_LINE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "MATERIAL_TYPE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "MATERIAL_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "MATERIAL_GROUP_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "PROCESS_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "BOM_VERSION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "WORK_INSTRUCTION_ID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "PROCESS_TYPE", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS", "TOTAL_WATT_HOUR", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS", "COMPLETENESS", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS", "STARTIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "ENDTIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "PARENT_PRODUCT_REVISION", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "PARENT_PRODUCT_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "PARENT_OPERATION_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "DO_STATUS", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS", "DO_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "ERROR_MESSAGE", "TEXT NULL");
        EnsureColumn(db, "PDM_PROCESS", "ERROR_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS", "RETRY_NUM", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PDM_PROCESS", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS", "MODIFY_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD1", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD2", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD3", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD4", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD5", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD6", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD7", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS", "FIELD8", "DECIMAL(18,6) NULL");

        EnsureColumn(db, "PDM_PROCESS_OPERATION", "OPERATION_DESC", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_LAST", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_FIRST", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "NEXT_PROCESS_OP_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "PREVIOUS_PROCESS_OP_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "WORK_CENTER_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "WORK_CENTER_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "PRODUCTION_LINE_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "PRODUCTION_LINE_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "DURING_TIME", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "OPTIMUM_RATE", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FEEDING_MODE", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "WORK_SECTION_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "WORK_SECTION_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "OPERATION_TYPE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "OPERATION_TYPE_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "REWORK_NUM", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "CONTROL_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_BOTTLENECK_OPERATION", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "STANDARD_TIME", "DOUBLE NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "PREPARE_TIME", "DOUBLE NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "MOVE_TIME", "DOUBLE NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_SELF_OPERATION", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_MUST_OPERATION", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_AUTO_OPERATION", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "IS_KEY_OPERATION", "INT NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "MODIFY_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD1", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD2", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD3", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD4", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD5", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD6", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD7", "DECIMAL(18,6) NULL");
        EnsureColumn(db, "PDM_PROCESS_OPERATION", "FIELD8", "DECIMAL(18,6) NULL");
    }

    private static void EnsureRecipeColumns(ISqlSugarClient db)
    {
        EnsureColumn(db, "PDM_RECIPE_STEP", "RECIPE_STEP_NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "PARAM_DESC", "VARCHAR(200) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "PARAM_TYPE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "VALUE_TYPE", "INT NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "CONTROL_MIDVALUE", "VARCHAR(64) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "PARAM_LEVEL", "INT NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "UPPER_CONTROL_SYMBOL", "VARCHAR(16) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "LOWER_CONTROL_SYMBOL", "VARCHAR(16) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "UPPER_VALUE_SYMBOL", "VARCHAR(16) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "LOWER_VALUE_SYMBOL", "VARCHAR(16) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "PDM_RECIPE_STEP", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "PDM_RECIPE_STEP", "MODIFY_TIME", "DATETIME NULL");
    }

    private static void EnsureOrderMasterColumns(ISqlSugarClient db)
    {
        EnsureColumn(db, "POM_ORDER", "NID", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "PLANT", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER", "ORDER_LINE_NO", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER", "PLAN_START_DATE", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "PLAN_END_DATE", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "QUANTITY", "DECIMAL(18,5) NULL");
        EnsureColumn(db, "POM_ORDER", "BASIC_UOM", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER", "MRP_CONTROLLER", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER", "MANAGER", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER", "STOCK_LOCATION", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER", "DELIVERY_OVER_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER", "DELIVERY_OVER_LIMIT", "FLOAT NULL");
        EnsureColumn(db, "POM_ORDER", "DELIVERY_FINISH_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER", "CUSTOMER_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "SHIP_COSTOMER_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "SHIP_COSTOMER_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "POM_ORDER", "CUSTOMER_REFER", "VARCHAR(200) NULL");
        EnsureColumn(db, "POM_ORDER", "BOM_VERSION", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "UNLOAD_POINT", "VARCHAR(200) NULL");
        EnsureColumn(db, "POM_ORDER", "ORDER_STATUS", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "DELETE_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER", "TYPE", "INT NULL");
        EnsureColumn(db, "POM_ORDER", "LINE_CODE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "PRIORITY", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "SALE_ORDER_ITEM", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "SALE_ORDER_FINISH_DATE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "SALE_ORDER_DESC", "TEXT NULL");
        EnsureColumn(db, "POM_ORDER", "ACT_END_DATE", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "IS_HAS_CHANGED", "INT NULL");
        EnsureColumn(db, "POM_ORDER", "BASE_ORDER_NO", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "K_UPPER_VALUE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "K_LOWER_VALUE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER", "DO_STATUS", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER", "DO_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "DO_MESSAGE", "VARCHAR(255) NULL");
        EnsureColumn(db, "POM_ORDER", "RETRY_NUM", "DECIMAL(18,6) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER", "MES_ORDER_STATUS", "INT NOT NULL DEFAULT 0");

        EnsureColumn(db, "POM_ORDER_LINK", "ID", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "MES_ORDER_STATUS", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "IS_STOP", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "STOP_DESC", "VARCHAR(200) NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "PLANNED_OUTPUT", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "COMPLETED_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "WIP_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "WIS_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "UNWIS_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "OK_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "NG_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "B_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "SCRAP_QUANTITY", "DECIMAL(18,5) NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_LINK", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "MODIFY_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "CONTAINER_NUM", "INT NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "GRADE", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER_LINK", "BATCH", "VARCHAR(64) NULL");

        EnsureColumn(db, "POM_ORDER_BOM", "LINE_NO", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "MATERIAL_NAME", "VARCHAR(200) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "BASIC_QUANTITY", "DOUBLE NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "BASIC_UOM", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "BOM_QUANTITY", "DOUBLE NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "ATTRITION_RATE", "DOUBLE NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "ATTRITION_OPERATION", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "ISSUING_PLANT", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "FEED_LOCATION", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "CONSUMED_QUANTITY", "DOUBLE NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "MOVE_TYPE", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "VIRTUAL_FLAG", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "RECOIL_FLAG", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "BULK_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "B_PRODUCT_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "FULL_DELIVERY_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "DELETE_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "ALTER_GROUP", "VARCHAR(32) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "PRIORITY", "BIGINT NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "USE_POSSIBILITY", "BIGINT NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "PARENT_MATERIAL", "VARCHAR(64) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "MAIN_MARK", "VARCHAR(8) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "DELETE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "ARCHIVE_FLAG", "INT NOT NULL DEFAULT 0");
        EnsureColumn(db, "POM_ORDER_BOM", "ARCHIVE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "CREATE_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "CREATE_TIME", "DATETIME NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "MODIFY_BY", "VARCHAR(50) NULL");
        EnsureColumn(db, "POM_ORDER_BOM", "MODIFY_TIME", "DATETIME NULL");
    }

    private static void EnsureColumn(ISqlSugarClient db, string table, string column, string definition)
    {
        var exists = db.Ado.GetInt(
            "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table AND COLUMN_NAME = @column",
            new { table, column });
        if (exists == 0)
        {
            db.Ado.ExecuteCommand($"ALTER TABLE `{table}` ADD COLUMN `{column}` {definition}");
        }
    }

    private static IEnumerable<string> SplitStatements(string script)
    {
        var lines = script.Split('\n').Select(line =>
        {
            var trimmed = line.Trim();
            return trimmed.StartsWith("--", StringComparison.Ordinal) ? "" : line;
        });
        var withoutComments = string.Join('\n', lines);
        return withoutComments
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(statement => statement.Length > 0);
    }
}
