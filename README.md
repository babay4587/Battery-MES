# Battery MES

锂电池 MES。本仓库放新系统：ASP.NET Core 单宿主、MySQL、Vite / React 19 前端。

## 这一版有什么

- 浏览器外壳：应用大厅和侧栏。业务模型页可以维护工厂树（企业、基地、车间、工段、设备、工位）。
- 登录使用自己的用户表和 JWT。初始角色 `MES_ADMIN`。还没有页面按钮级权限。
- 工厂数据在 `FM_LEVEL`、`FM_NODE`。视图 `V_FACTORY_MODEL` 给出原来业务会用到的 `NID`、`NAME`、`LEVEL_NID`、`PNID`。
- 设备心跳 `POST /api/CZ2Mes/HeartBeat` 已按滁州报文重写：设备只报上位机名和设备号，待下发内容由这一拍回包带走。领走后不把空闲号设回去。
- 现场菜单「试验台」在「设备管理」下面。里面有心跳试验台、设备状态报文，以及上下料与寿命。心跳试验台：左边扮设备发心跳，右边入一条控机，中间按 1 到 4 看同一请求怎样从「暂无数据」变成带走控机，再变回「暂无数据」。入队是 `POST /api/heartbeat-bench/controls`，要登录。
- 设备状态报文已重写：`ClearEquipHeartBeatStatus`、`EquipStatus`、`EquipAlert`、`EquipRunRequest`、`EqptParaCHNG`、`EqptCtrl`、`ChannelCtrlFeedback`、`EquipControl`。都在 `POST /api/CZ2Mes/{动作}`。试验台页面可以手动发送，并看回包和库里的结果。运行请求这一版只看已上报的设备状态，不做到齐套检查。通道启停反馈只回成功。
- 上下料与寿命已重写：`MaterialLoad`、`MaterialUnload`、`PartLoad`、`PartUnLoad`、`PartLife`、`MaterialCheck`。都在 `POST /api/CZ2Mes/{动作}`，字段名保持原来的大小写。试验台各有一页，路径是 `/bench/material-load`、`/bench/material-unload`、`/bench/part-load`、`/bench/part-unload`、`/bench/part-life`、`/bench/material-check`。前四个是设备回执：先放一条待反馈记录（队列状态 2、执行参数状态 1），再发送。上机和零部件上机在结果为 true 时把执行参数改成 3，结果为 false 时改成 4，队列都改成 3。下机不看成功失败，队列和执行参数都改成 3。零部件寿命把剩余寿命改成上报值，并记一条履历；设备不存在时返回「设备不存在」。物料校验按标签对库存和当前设备的工序 BOM，通过后写上料记录，库存上料数量记成剩余数量。在制上料、下料、零部件装拆这一版不调用。齐套、维修工单、停机按天拆分没有做。建表在 `database/004_material_handling.sql`，接口启动时执行。
- 生产报文已重写：`MoveIn`、`MoveOut`、`OutputData`、`TrayBound`、`SNBindCell`、`GetSerialNos`、`CheckSerialNos`。都在 `POST /api/CZ2Mes/{动作}`。试验台路径是 `/bench/move-in`、`/bench/move-out`、`/bench/output-data`、`/bench/tray-bound`、`/bench/sn-bind`、`/bench/get-serial`、`/bench/check-serial`。入站先查设备在制工单，没有则返回请先开工；通过后写在制和过站。出站把工序状态改成已出站，并记下参数。电极产出在有在制工单时写产出、追溯和参数，并扣消耗标签库存。托盘绑定支持绑定、解绑和空托盘校验。电芯绑顶盖这一拍只校验，模组绑电芯会改电芯上的模组码并写追溯。喷码下发按编码类型生成顶盖码、极组码或模组码；顶盖码和极组码按规则表生成，不连 OPUI 页面。喷码确认把成功码改成已使用，失败码改成报废。工单继承、匀浆专用扣料、Marking 入站拦截记录这一版没有做。建表在 `database/005_production.sql`，接口启动时执行。
- 工艺下发类查询已重写：`RecipeGet`、`EqptGetPara`、`EqptGetBatch`、`BatchDelete`、`EqptGetRepairPara`。都在 `POST /api/CZ2Mes/{动作}`。试验台路径是 `/bench/recipe-get`、`/bench/eqpt-get-para`、`/bench/eqpt-get-batch`、`/bench/batch-delete`、`/bench/eqpt-get-repair`。配方、参数、批次先按凭证号或标志关掉待执行记录，再按设备在制工单取配方工步、下发参数或当前批次。参数在没有托盘时走在制工单，有托盘时走真电芯组盘。删批回执在设备号或批次号为空时失败；`ISDeleted` 为 true 时把执行参数和删批队列改成完成。返工参数读近 15 天化成工序的 `PCHARGE2005` 到 `PCHARGE2008`，按电芯号分组。批次创建、开工、取消批次这些执行函数这一版不调用。建表在 `database/006_process_query.sql`，接口启动时执行。
- 质量与过程数据已重写：`QualityData`、`OCVUpload`、`FenXuanParam`、`MasterCheck`、`CheckWaterContent`、`RTData`、`FileStorage`、`InsertPara`。都在 `POST /api/CZ2Mes/{动作}`。试验台路径是 `/bench/quality-data`、`/bench/ocv-upload`、`/bench/fenxuan-param`、`/bench/master-check`、`/bench/check-water`、`/bench/rt-data`、`/bench/file-storage`、`/bench/insert-para`。质量参数写入 `PRD_PARA_PACK`，设备号用报文里的真实设备号。OCV 上传先报探针寿命，再按分选参数里的 OCV4 和本次 OCV5 算 K 值。分选参数按电芯号写入 `PRD_CELL_KVALUE`，V1 记 OCV4，V2 记 OCV5。开班点检空列表失败；没有设备或参数主数据时仍保存记录并返回失败说明。含水量检查按托盘绑定电芯、工单工艺和设备类型取参数，检测值要落在上下限内。实时数据在 `Software` 为 `ENV_MES` 时更新环境参数，其它情况写入 MySQL 实时表，不连时序库，也不发 QMS。文件路径写入 `PRD_EQUIPMENT_FILE`。参数补录复用出站报文，电芯工序写入 `PRD_PARA_CELL`。建表在 `database/007_quality_order.sql`，接口启动时执行。
- 工单回执和锦明同步已重写：`OrderSend`、`OrderDel`、`JmOrderStatusChange`、`JmOrderStartWorking`。试验台路径是 `/bench/order-send`、`/bench/order-del`、`/bench/jm-order-status`、`/bench/jm-order-start`。工单下发回执把 `EM_DI_PACK_ORDER_SEND` 改成 3。工单删除回执在设备号或工单号为空时失败；结果为 true 时关掉执行参数，并把 `EM_DI_PACK_ORDER_DELETE` 改成 3。锦明状态同步按锦明工单号找 MES 工单，更新状态，并在 MES 工单没有实际开工时间时补上。锦明开工要求设备工序和工单工艺工序一致，成功后写入或更新设备在制工单。工单创建、开工、取消这些执行函数这一版不调用。
- 其它设备动作已重写：`UserVerify`、`GetBatteryInformation`、`GetContainerinfo`、`SlurryTran`、`ModuleCodeCheck`、`BatteryCapacityRuleGet`、`EQReasonCode`、`RefreshStoringData`、`AddStoringData`、`SupplementaryCellTraceData`、`ReprintBarcode`。都在 `POST /api/CZ2Mes/{动作}`。试验台路径是 `/bench/user-verify`、`/bench/battery-info`、`/bench/container-info`、`/bench/slurry-tran`、`/bench/module-code`、`/bench/capacity-rule`、`/bench/eq-reason`、`/bench/refresh-storing`、`/bench/add-storing`、`/bench/supplementary-trace`、`/bench/reprint-barcode`。用户校验按登录名和密码哈希核对，成功失败按实际结果返回。电芯信息按请求类型回合格结果或分选档位。托盘信息带回绑定电芯、下一工序、档位和包膜。浆料转移写入 `PRD_SLURRY_TRAN`。模组防错按销售订单配置回加热膜颜色或 CCS。分选规则取激活规则和档位。停机原因按设备类别取四级代码。分选刷新按产线和物料匹配档位。分选汇总把过程参数写入采集表并计算 K 值。追溯补录按出站日志把电芯号写到极组并写 `PRD_TRACE_CELL`。补打条码写入 `REPRINT_BAR_CODE`。心跳会按标志带上分选规则领取和容量参数领取。建表在 `database/008_other_device.sql`，接口启动时执行。
- 探测和 Common 入站已重写：`GET/POST /api/CZ2Mes/Test`、`GET/POST /api/CZ2Mes/Test2`、`POST /api/Common/SendDataToMES`、`GET/POST /api/Common/TestPgSql`。试验台路径是 `/bench/test`、`/bench/test2`、`/bench/send-data`、`/bench/test-pgsql`。`Test` 回本机 IPv4。`Test2` 回 `Test is ok`。`SendDataToMES` 按 `MESSAGE_ID` 写入 `SYS_MESSAGE_INMES`，同一编号不重复插入；旧接口这段写入被注释，这一版按注释里的入站逻辑落地。`TestPgSql` 读 MySQL `REAL_TIME_DATA` 最近 100 条，不连 PostgreSQL。建表在 `database/009_probe_common.sql`，接口启动时执行。
- 基础数据页 `/master-data` 可以维护单位和物料。登录后打开侧栏「基础数据」，页内分「单位」和「物料」。列表可按编码、名称查询。新增和编辑用右侧抽屉，删除用确认框。刷新后数据仍在。单位主键是 `ID`，物料主键是 `MATERIAL_NID`。物料编辑时基本单位从已维护的单位里选。接口是 `GET/POST /api/units`、`PUT/DELETE /api/units/{id}`、`GET /api/units/options`、`GET/POST /api/materials`、`GET/PUT/DELETE /api/materials/{materialNid}`，都要登录。未登录返回 401。删除是把 `DELETE_FLAG` 改成 1。物料编码、单位符号和单位名称在未删除记录里不能重复。还有物料使用该单位时不能删单位。建表按滁州实体完整列，脚本是 `database/010_material_master.sql`，接口启动时执行。没有做 SAP 同步、PACK 入箱规则、单位换算。
- 工艺数据页 `/process-data` 可以维护工序、工艺路线和制造 BOM。登录后打开侧栏「工艺数据」，页内分「工序」「工艺路线」「制造 BOM」。新增和编辑用右侧抽屉，删除用确认框。刷新后数据仍在。工序表 `PDM_OPERATION`，主键 `OPERATION_NID`。工艺路线主表 `PDM_PROCESS`，主键 `PROCESS_NID`；工艺工序 `PDM_PROCESS_OPERATION` 仍用主键 `NID`，同时写入 `PROCESS_OP_NID`，已有设备报文继续按 `NID` 读写。制造 BOM 主表 `PDM_MATERIAL_BOM`，主键 `MATERIAL_BOM_NID`；明细 `PDM_MATERIAL_BOM_ITEM`，主键 `MATERIAL_BOM_ITEM_NID`，行号列是 `MATERIAL_ITEM_NO`，变更号列是 `CEN_NO`。工艺路线要先选物料主数据里的产品，工艺工序要先选已维护的工序。制造 BOM 的产品和明细物料也从物料主数据里选。工序编码和工序名称在未删除记录里不能重复。工艺路线按编号加版本不能重复。制造 BOM 按物料编码加版本不能重复。还有工艺路线在用的工序不能删除。删除把 `DELETE_FLAG` 改成 1，并连带软删工艺工序或 BOM 明细。接口是 `GET/POST /api/operations`、`GET /api/operations/options`、`PUT/DELETE /api/operations/{operationNid}`、`GET/POST /api/processes`、`GET /api/processes/material-options`、`PUT/DELETE /api/processes/{processNid}`、`GET/POST /api/processes/{processNid}/operations`、`PUT/DELETE /api/processes/{processNid}/operations/{processOpNid}`、`GET/POST /api/material-boms`、`PUT/DELETE /api/material-boms/{materialBomNid}`、`GET/POST /api/material-boms/{materialBomNid}/items`、`PUT/DELETE /api/material-boms/{materialBomNid}/items/{itemNid}`，都要登录。未登录返回 401。建表按滁州实体完整列，脚本是 `database/011_process_master.sql`。`PDM_PROCESS` 和 `PDM_PROCESS_OPERATION` 若已是设备报文瘦表，接口启动时补列，并把空的 `PROCESS_OP_NID` 填成 `NID`。没有做 SAP、工单、检验、设备报文扩展、工序工步、加工参数、文档、资源、WMS、打印。
- 工单管理页 `/work-orders` 可以手工建生产订单、发布并开工。登录后打开侧栏「工单管理」。先选产品和工艺路线，工单号不填则按 `MO` 加时间自动生成。保存后状态是新建，点选一行可看带过来的工序和 BOM。新建工单可以编辑、发布、删除。发布后状态变成已发布，不能再改，可以点「开工」。开工后状态变成在制，并记下 `ACT_START_DATE`。列表可按工单号、产品编码、产品名称、状态查询。刷新后数据仍在。业务落点按原来的 `PomOrderController` / `PomOrderBusiness`。这一版只做手工 MES 工单，`TYPE=1`，不接 SAP。表按滁州实体建全：`POM_ORDER` 主键仍是 `ORDER_NO`，同时保留实体主键 `NID`；`POM_ORDER_LINK` 主键仍是 `NID`，同时保留实体主键 `ID`；另有 `POM_ORDER_OPERATION`、`POM_ORDER_BOM`、`POM_ORDER_OPERATION_LINK`。已有设备报文瘦表在启动时补列，空的 `NID` 填成工单号，空的 `ID` 填成 `NID`。保存时把工艺工序抄到工单工序，把对应制造 BOM 明细按工单数量换算后抄到工单 BOM。发布要求已有工艺路线和至少一道工序，把工单和关系表的 `MES_ORDER_STATUS` 从 0 改成 1。开工要求状态是发布，把 `MES_ORDER_STATUS` 从 1 改成 3。原来的工单控制器没有单独的开工动作，状态 3 在字典里是在制。接口是 `GET/POST /api/orders`、`GET /api/orders/process-options`、`GET /api/orders/bom-options`、`GET/PUT/DELETE /api/orders/{orderNo}`、`POST /api/orders/{orderNo}/publish`、`POST /api/orders/{orderNo}/start`、`GET /api/orders/{orderNo}/operations`、`GET /api/orders/{orderNo}/boms`，都要登录。未登录返回 401。脚本是 `database/012_manual_order.sql`。没有做 SAP、炸单、检验、设备报文扩展、WMS、打印。
- 生产执行页 `/execution` 可以在已开工的手工工单上给一条电芯按工艺路线进站、出站，并查询在制品。登录后打开侧栏「生产执行」。先选状态为在制的工单，再填电芯码，点「进站」「出站」。进站后工序状态是已进站，出站后是已出站。列表可按电芯码、工单号查询。刷新后在制品仍在。业务落点先看原来的 Opui `ProductionExeController`，在制品查询和标准出入站对应 `PrdWipQueryController` / `PrdWipQueryBusiness`。设备侧 `MoveIn`、`MoveOut` 已经有了，这一页复用同一套写在制和过站的逻辑，不重做设备报文。人工接口要登录：`GET /api/wip`、`GET /api/wip/{lotNo}`、`GET /api/wip/equipment-options`、`GET /api/wip/orders/{orderNo}/route`、`POST /api/wip/move-in`、`POST /api/wip/move-out`。未登录返回 401。只有 `MES_ORDER_STATUS=3` 的手工工单可以进出站。进站按工单工序顺序走，前工序未出站不能进下一工序。默认设备是 `MANUAL-01`。在制表仍是 `PRD_WIP_CELL`，过站记录仍是 `PRD_WIP_PASS_CELL`。入站时间、出站时间这些列由接口启动时补齐，脚本是 `database/013_shopfloor_wip.sql`。没有做检验、设备台账、报表、PDA、打印、定时器、钉钉、SAP、WMS。
- 物料管理页 `/material` 可以做线边库领料、退料和库存查询。登录后打开侧栏「物料管理」。没有仓库时会自动建默认线边库 `LINE-01`。也可以填仓库编码和名称后点「保存仓库」。领料先选物料主数据里的物料，再填批次和数量，点「领料」，库存写入 `MM_MATERIAL_STOCK_DETAIL`，入库数量和剩余数量一起增加。退料填批次和数量，点「退料」，剩余数量减少、退料数量增加，并写 `MM_RETURN`。列表可按物料编码、名称、批次查询。刷新后库存仍在。业务落点按原来的 `MMWarehouseController` / `MMWarehouseReturnController` → `WarehouseBusiness`。库存查询对应 `GetMaterialDetail`。退料对应 `AddReturnOrder`，这一版当场扣库存，不要求 SAP 仓库，也不发钉钉、不调 SAP。原来的领料申请走 `MaterialRequestBusiness` 和 SAP，这一版改成 MES 本地入库。接口是 `GET/POST /api/warehouses`、`GET /api/warehouses/stock`、`GET /api/warehouses/material-options`、`POST /api/warehouses/receive`、`POST /api/warehouses/return`、`GET /api/warehouses/returns`，都要登录。未登录返回 401。仓库表 `MM_WAREHOUSE`，退料表 `MM_RETURN`，脚本是 `database/014_line_warehouse.sql`。已有设备报文瘦表在启动时补列。没有做检验、设备台账、报表、PDA、打印、定时器、钉钉、SAP、WMS、库位、盘点、报废。没有重做进出站。

## 本机运行

1. 开发库在 `192.168.2.26` 的 MySQL 8.0.32，库名 `battery_mes`。连接串在 `backend/BatteryMes.Api/appsettings.Development.json`。程序启动时会补齐表，并在没有管理员时写入初始账号。
2. 启动接口：

```bash
dotnet run --project backend/BatteryMes.Api
```

接口地址是 `http://127.0.0.1:7800`。先在 `frontend` 执行 `npm run build`，再启动接口，浏览器打开 `http://127.0.0.1:7800/` 就是登录页。健康检查是 `/health`。

3. 启动页面：

```bash
cd frontend
npm install
npm run dev
```

打开 `http://127.0.0.1:5173`。开发环境把 `/api` 转到 7800。

初始账号 `admin`，密码 `Admin@123`。这只给本机第一次登录，上线前要改掉。

`E:\Workspace-锂电池MES` 里的设计参考、滁州代码和已有外壳保持原样，没有改。
