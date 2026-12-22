import { createBrowserRouter, Navigate } from 'react-router-dom'
import { RequireAuth } from './RequireAuth'
import { AppShell } from '../layouts/AppShell'
import { FactoryModelPage } from '../pages/factory/FactoryModelPage'
import { MasterDataPage } from '../pages/masterData/MasterDataPage'
import { ProcessDataPage } from '../pages/processData/ProcessDataPage'
import { WorkOrderPage } from '../pages/workOrders/WorkOrderPage'
import { ExecutionPage } from '../pages/execution/ExecutionPage'
import { MaterialPage } from '../pages/material/MaterialPage'
import { ActionBenchPage } from '../pages/equipment/ActionBenchPage'
import { actionBenches } from '../pages/equipment/actionBenches'
import { HeartbeatBenchPage } from '../pages/equipment/HeartbeatBenchPage'
import { HomePage } from '../pages/home/HomePage'
import { LoginPage } from '../pages/login/LoginPage'
import { PlaceholderPage } from '../pages/PlaceholderPage'

function place(pathname: string) {
  return <PlaceholderPage pathname={pathname} />
}

const benchPaths: Record<string, string> = {
  ClearEquipHeartBeatStatus: 'bench/clear-heartbeat',
  EquipStatus: 'bench/equip-status',
  EquipAlert: 'bench/equip-alert',
  EquipRunRequest: 'bench/equip-run',
  EqptParaCHNG: 'bench/eqpt-para',
  EqptCtrl: 'bench/eqpt-ctrl',
  ChannelCtrlFeedback: 'bench/channel-feedback',
  EquipControl: 'bench/equip-control',
  MaterialLoad: 'bench/material-load',
  MaterialUnload: 'bench/material-unload',
  PartLoad: 'bench/part-load',
  PartUnLoad: 'bench/part-unload',
  PartLife: 'bench/part-life',
  MaterialCheck: 'bench/material-check',
  MoveIn: 'bench/move-in',
  MoveOut: 'bench/move-out',
  OutputData: 'bench/output-data',
  TrayBound: 'bench/tray-bound',
  SNBindCell: 'bench/sn-bind',
  GetSerialNos: 'bench/get-serial',
  CheckSerialNos: 'bench/check-serial',
  RecipeGet: 'bench/recipe-get',
  EqptGetPara: 'bench/eqpt-get-para',
  EqptGetBatch: 'bench/eqpt-get-batch',
  BatchDelete: 'bench/batch-delete',
  EqptGetRepairPara: 'bench/eqpt-get-repair',
  QualityData: 'bench/quality-data',
  OCVUpload: 'bench/ocv-upload',
  FenXuanParam: 'bench/fenxuan-param',
  MasterCheck: 'bench/master-check',
  CheckWaterContent: 'bench/check-water',
  RTData: 'bench/rt-data',
  FileStorage: 'bench/file-storage',
  InsertPara: 'bench/insert-para',
  OrderSend: 'bench/order-send',
  OrderDel: 'bench/order-del',
  JmOrderStatusChange: 'bench/jm-order-status',
  JmOrderStartWorking: 'bench/jm-order-start',
  UserVerify: 'bench/user-verify',
  GetBatteryInformation: 'bench/battery-info',
  GetContainerinfo: 'bench/container-info',
  SlurryTran: 'bench/slurry-tran',
  ModuleCodeCheck: 'bench/module-code',
  BatteryCapacityRuleGet: 'bench/capacity-rule',
  EQReasonCode: 'bench/eq-reason',
  RefreshStoringData: 'bench/refresh-storing',
  AddStoringData: 'bench/add-storing',
  SupplementaryCellTraceData: 'bench/supplementary-trace',
  ReprintBarcode: 'bench/reprint-barcode',
  Test: 'bench/test',
  Test2: 'bench/test2',
  SendDataToMES: 'bench/send-data',
  TestPgSql: 'bench/test-pgsql',
}

function benchPath(title: string) {
  return benchPaths[title] ?? 'bench/heartbeat'
}

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  {
    path: '/',
    element: (
      <RequireAuth>
        <AppShell />
      </RequireAuth>
    ),
    children: [
      { index: true, element: <HomePage /> },
      { path: 'master-data', element: <MasterDataPage /> },
      { path: 'process-data', element: <ProcessDataPage /> },
      { path: 'business-model', element: <FactoryModelPage /> },
      { path: 'production-plan', element: place('/production-plan') },
      { path: 'work-orders', element: <WorkOrderPage /> },
      { path: 'execution', element: <ExecutionPage /> },
      { path: 'material', element: <MaterialPage /> },
      { path: 'quality', element: place('/quality') },
      { path: 'equipment', element: place('/equipment') },
      { path: 'heartbeat-bench', element: <Navigate to="/bench/heartbeat" replace /> },
      { path: 'bench/heartbeat', element: <HeartbeatBenchPage /> },
      ...actionBenches.map((config) => ({
        path: benchPath(config.title),
        element: <ActionBenchPage key={config.title} config={config} />,
      })),
      { path: '*', element: <Navigate to="/" replace /> },
    ],
  },
])
