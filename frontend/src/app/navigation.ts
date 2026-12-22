import {
  ApiOutlined,
  ApartmentOutlined,
  AppstoreOutlined,
  DatabaseOutlined,
  ClusterOutlined,
  InboxOutlined,
  PlayCircleOutlined,
  ProfileOutlined,
  SafetyCertificateOutlined,
  ScheduleOutlined,
  ToolOutlined,
} from '@ant-design/icons'
import type { ComponentType } from 'react'

export type NavIcon = ComponentType<{ className?: string }>

export type NavItem = {
  label: string
  path?: string
  hint: string
  icon: NavIcon
  children?: NavItem[]
}

export type NavGroup = {
  title: string
  items: NavItem[]
}

export const homeNav = {
  label: '应用大厅',
  path: '/',
  hint: '从这里进入各个业务模块。',
  icon: AppstoreOutlined,
} satisfies NavItem

export const navGroups: NavGroup[] = [
  {
    title: '主数据',
    items: [
      {
        label: '基础数据',
        path: '/master-data',
        hint: '维护单位和物料主数据。工厂日历以后再放。',
        icon: DatabaseOutlined,
      },
      {
        label: '工艺数据',
        path: '/process-data',
        hint: '维护工序、工艺路线、制造 BOM 和配方。',
        icon: ClusterOutlined,
      },
      {
        label: '业务模型',
        path: '/business-model',
        hint: '维护企业、基地、车间、工段、设备和工位。',
        icon: ApartmentOutlined,
      },
    ],
  },
  {
    title: '生产',
    items: [
      {
        label: '生产计划',
        path: '/production-plan',
        hint: '计划排程以后放在这里。',
        icon: ScheduleOutlined,
      },
      {
        label: '工单管理',
        path: '/work-orders',
        hint: '手工建生产订单，发布后开工，并对已开工工单报工。',
        icon: ProfileOutlined,
      },
      {
        label: '生产执行',
        path: '/execution',
        hint: '在已开工工单上给电芯进站、出站，并查询在制品。',
        icon: PlayCircleOutlined,
      },
    ],
  },
  {
    title: '现场',
    items: [
      {
        label: '物料管理',
        path: '/material',
        hint: '线边库领料、退料和库存查询。',
        icon: InboxOutlined,
      },
      {
        label: '质量管理',
        path: '/quality',
        hint: '检验和异常以后放在这里。',
        icon: SafetyCertificateOutlined,
      },
      {
        label: '设备管理',
        path: '/equipment',
        hint: '设备台账和点检以后放在这里。',
        icon: ToolOutlined,
      },
      {
        label: '试验台',
        hint: '手动发送设备报文，看 MES 回包和库里的结果。',
        icon: ApiOutlined,
        children: [
          {
            label: '心跳试验台',
            path: '/bench/heartbeat',
            hint: '按四拍看设备心跳怎样领走一条控机。',
            icon: ApiOutlined,
          },
          {
            label: '清理心跳状态',
            path: '/bench/clear-heartbeat',
            hint: 'ClearEquipHeartBeatStatus',
            icon: ApiOutlined,
          },
          {
            label: '设备状态',
            path: '/bench/equip-status',
            hint: 'EquipStatus',
            icon: ApiOutlined,
          },
          {
            label: '设备报警',
            path: '/bench/equip-alert',
            hint: 'EquipAlert',
            icon: ApiOutlined,
          },
          {
            label: '运行请求',
            path: '/bench/equip-run',
            hint: 'EquipRunRequest',
            icon: ApiOutlined,
          },
          {
            label: '参数变更',
            path: '/bench/eqpt-para',
            hint: 'EqptParaCHNG',
            icon: ApiOutlined,
          },
          {
            label: '控机反馈',
            path: '/bench/eqpt-ctrl',
            hint: 'EqptCtrl',
            icon: ApiOutlined,
          },
          {
            label: '通道启停反馈',
            path: '/bench/channel-feedback',
            hint: 'ChannelCtrlFeedback',
            icon: ApiOutlined,
          },
          {
            label: '控机入队',
            path: '/bench/equip-control',
            hint: 'EquipControl',
            icon: ApiOutlined,
          },
          {
            label: '物料上机',
            path: '/bench/material-load',
            hint: 'MaterialLoad',
            icon: ApiOutlined,
          },
          {
            label: '物料下机',
            path: '/bench/material-unload',
            hint: 'MaterialUnload',
            icon: ApiOutlined,
          },
          {
            label: '零部件上机',
            path: '/bench/part-load',
            hint: 'PartLoad',
            icon: ApiOutlined,
          },
          {
            label: '零部件下机',
            path: '/bench/part-unload',
            hint: 'PartUnLoad',
            icon: ApiOutlined,
          },
          {
            label: '零部件寿命',
            path: '/bench/part-life',
            hint: 'PartLife',
            icon: ApiOutlined,
          },
          {
            label: '物料校验',
            path: '/bench/material-check',
            hint: 'MaterialCheck',
            icon: ApiOutlined,
          },
          {
            label: '入站',
            path: '/bench/move-in',
            hint: 'MoveIn',
            icon: ApiOutlined,
          },
          {
            label: '出站',
            path: '/bench/move-out',
            hint: 'MoveOut',
            icon: ApiOutlined,
          },
          {
            label: '电极产出',
            path: '/bench/output-data',
            hint: 'OutputData',
            icon: ApiOutlined,
          },
          {
            label: '托盘绑定',
            path: '/bench/tray-bound',
            hint: 'TrayBound',
            icon: ApiOutlined,
          },
          {
            label: '电芯绑定',
            path: '/bench/sn-bind',
            hint: 'SNBindCell',
            icon: ApiOutlined,
          },
          {
            label: '喷码下发',
            path: '/bench/get-serial',
            hint: 'GetSerialNos',
            icon: ApiOutlined,
          },
          {
            label: '喷码确认',
            path: '/bench/check-serial',
            hint: 'CheckSerialNos',
            icon: ApiOutlined,
          },
          {
            label: '配方获取',
            path: '/bench/recipe-get',
            hint: 'RecipeGet',
            icon: ApiOutlined,
          },
          {
            label: '参数获取',
            path: '/bench/eqpt-get-para',
            hint: 'EqptGetPara',
            icon: ApiOutlined,
          },
          {
            label: '批次参数',
            path: '/bench/eqpt-get-batch',
            hint: 'EqptGetBatch',
            icon: ApiOutlined,
          },
          {
            label: '删批回执',
            path: '/bench/batch-delete',
            hint: 'BatchDelete',
            icon: ApiOutlined,
          },
          {
            label: '返工参数',
            path: '/bench/eqpt-get-repair',
            hint: 'EqptGetRepairPara',
            icon: ApiOutlined,
          },
          {
            label: '质量参数',
            path: '/bench/quality-data',
            hint: 'QualityData',
            icon: ApiOutlined,
          },
          {
            label: 'OCV上传',
            path: '/bench/ocv-upload',
            hint: 'OCVUpload',
            icon: ApiOutlined,
          },
          {
            label: '分选参数',
            path: '/bench/fenxuan-param',
            hint: 'FenXuanParam',
            icon: ApiOutlined,
          },
          {
            label: '开班点检',
            path: '/bench/master-check',
            hint: 'MasterCheck',
            icon: ApiOutlined,
          },
          {
            label: '含水量检查',
            path: '/bench/check-water',
            hint: 'CheckWaterContent',
            icon: ApiOutlined,
          },
          {
            label: '实时数据',
            path: '/bench/rt-data',
            hint: 'RTData',
            icon: ApiOutlined,
          },
          {
            label: '文件路径',
            path: '/bench/file-storage',
            hint: 'FileStorage',
            icon: ApiOutlined,
          },
          {
            label: '参数补录',
            path: '/bench/insert-para',
            hint: 'InsertPara',
            icon: ApiOutlined,
          },
          {
            label: '工单下发回执',
            path: '/bench/order-send',
            hint: 'OrderSend',
            icon: ApiOutlined,
          },
          {
            label: '工单删除回执',
            path: '/bench/order-del',
            hint: 'OrderDel',
            icon: ApiOutlined,
          },
          {
            label: '锦明工单状态',
            path: '/bench/jm-order-status',
            hint: 'JmOrderStatusChange',
            icon: ApiOutlined,
          },
          {
            label: '锦明工单开工',
            path: '/bench/jm-order-start',
            hint: 'JmOrderStartWorking',
            icon: ApiOutlined,
          },
          {
            label: '用户校验',
            path: '/bench/user-verify',
            hint: 'UserVerify',
            icon: ApiOutlined,
          },
          {
            label: '电芯信息',
            path: '/bench/battery-info',
            hint: 'GetBatteryInformation',
            icon: ApiOutlined,
          },
          {
            label: '托盘信息',
            path: '/bench/container-info',
            hint: 'GetContainerinfo',
            icon: ApiOutlined,
          },
          {
            label: '浆料转移',
            path: '/bench/slurry-tran',
            hint: 'SlurryTran',
            icon: ApiOutlined,
          },
          {
            label: '模组防错',
            path: '/bench/module-code',
            hint: 'ModuleCodeCheck',
            icon: ApiOutlined,
          },
          {
            label: '分选规则',
            path: '/bench/capacity-rule',
            hint: 'BatteryCapacityRuleGet',
            icon: ApiOutlined,
          },
          {
            label: '停机原因',
            path: '/bench/eq-reason',
            hint: 'EQReasonCode',
            icon: ApiOutlined,
          },
          {
            label: '分选刷新',
            path: '/bench/refresh-storing',
            hint: 'RefreshStoringData',
            icon: ApiOutlined,
          },
          {
            label: '分选汇总',
            path: '/bench/add-storing',
            hint: 'AddStoringData',
            icon: ApiOutlined,
          },
          {
            label: '追溯补录',
            path: '/bench/supplementary-trace',
            hint: 'SupplementaryCellTraceData',
            icon: ApiOutlined,
          },
          {
            label: '补打条码',
            path: '/bench/reprint-barcode',
            hint: 'ReprintBarcode',
            icon: ApiOutlined,
          },
          {
            label: '探测 Test',
            path: '/bench/test',
            hint: 'Test',
            icon: ApiOutlined,
          },
          {
            label: '探测 Test2',
            path: '/bench/test2',
            hint: 'Test2',
            icon: ApiOutlined,
          },
          {
            label: 'Common 入站',
            path: '/bench/send-data',
            hint: 'SendDataToMES',
            icon: ApiOutlined,
          },
          {
            label: '实时数据探测',
            path: '/bench/test-pgsql',
            hint: 'TestPgSql',
            icon: ApiOutlined,
          },
        ],
      },
    ],
  },
]

export const allNavItems: NavItem[] = [
  homeNav,
  ...navGroups.flatMap((group) => group.items.flatMap((item) => [item, ...(item.children ?? [])])),
]

export function findNavItem(pathname: string): NavItem {
  if (pathname === '/') return homeNav
  return allNavItems.find((item) => item.path === pathname) ?? homeNav
}
