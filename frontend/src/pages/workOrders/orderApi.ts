import { api } from '../../api/http'
import type { PageResult } from '../masterData/masterDataApi'

export type PomOrder = {
  nid: string
  orderNo: string
  plant: string | null
  orderType: string | null
  materialCode: string | null
  materialName: string | null
  quantity: number | null
  basicUom: string | null
  planStartDate: string | null
  planEndDate: string | null
  bomVersion: string | null
  lineCode: string | null
  saleOrder: string | null
  customerName: string | null
  type: number | null
  mesOrderStatus: number
  actStartDate: string | null
  processNid: string | null
  processCode: string | null
  processVersion: string | null
}

export type SavePomOrder = {
  orderNo?: string
  plant?: string
  orderType?: string
  materialCode: string
  materialName?: string
  quantity: number
  basicUom?: string
  planStartDate?: string
  planEndDate?: string
  bomVersion?: string
  lineCode?: string
  saleOrder?: string
  customerName?: string
  processNid: string
}

export type PomOrderOperation = {
  nid: string
  operationLineNo: string | null
  operationCode: string | null
  operationName: string | null
  operationQuantity: number | null
  confirmedQtyGood: number | null
  confirmedQtyScrap: number | null
  workCenterCode: string | null
  workCenterName: string | null
}

export type OrderReport = {
  nid: string
  headNid: string
  reportNo: string | null
  orderNo: string | null
  materialCode: string | null
  materialName: string | null
  operationLineNo: string | null
  operationCode: string | null
  operationName: string | null
  quantityGood: number
  quantityScrap: number
  basicUom: string | null
  text: string | null
  doStatus: number
  returnCode: string | null
  returnMsg: string | null
  confirmNumber: string | null
  createTime: string | null
  createBy: string | null
}

export type OrderReportBody = {
  operationCode: string
  quantityGood: number
  quantityScrap: number
  text?: string
}

export type PomOrderBom = {
  nid: string
  lineNo: string | null
  materialCode: string | null
  materialName: string | null
  bomQuantity: number | null
  bomUom: string | null
}

export type ProcessOption = {
  processNid: string
  processCode: string | null
  processVersion: string | null
  materialCode: string | null
  bomVersion: string | null
}

export type BomOption = {
  materialBomNid: string
  materialCode: string | null
  bomVersion: string | null
}

function queryString(params: Record<string, string | number | undefined>) {
  const search = new URLSearchParams()
  for (const [key, value] of Object.entries(params)) {
    if (value === undefined || value === '') continue
    search.set(key, String(value))
  }
  const text = search.toString()
  return text ? `?${text}` : ''
}

export function queryOrders(params: {
  orderNo?: string
  materialCode?: string
  materialName?: string
  mesOrderStatus?: number
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<PomOrder>>(`/api/orders${queryString(params)}`)
}

export function createOrder(body: SavePomOrder) {
  return api<PomOrder>('/api/orders', { method: 'POST', body: JSON.stringify(body) })
}

export function updateOrder(orderNo: string, body: SavePomOrder) {
  return api<PomOrder>(`/api/orders/${encodeURIComponent(orderNo)}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteOrder(orderNo: string) {
  return api<void>(`/api/orders/${encodeURIComponent(orderNo)}`, { method: 'DELETE' })
}

export function publishOrder(orderNo: string) {
  return api<PomOrder>(`/api/orders/${encodeURIComponent(orderNo)}/publish`, { method: 'POST' })
}

export function startOrder(orderNo: string) {
  return api<PomOrder>(`/api/orders/${encodeURIComponent(orderNo)}/start`, { method: 'POST' })
}

export function queryOrderOperations(orderNo: string) {
  return api<PomOrderOperation[]>(`/api/orders/${encodeURIComponent(orderNo)}/operations`)
}

export function queryOrderBoms(orderNo: string) {
  return api<PomOrderBom[]>(`/api/orders/${encodeURIComponent(orderNo)}/boms`)
}

export function queryProcessOptions(materialCode?: string) {
  return api<ProcessOption[]>(`/api/orders/process-options${queryString({ materialCode })}`)
}

export function queryBomOptions(materialCode?: string) {
  return api<BomOption[]>(`/api/orders/bom-options${queryString({ materialCode })}`)
}

export function reportOrder(orderNo: string, body: OrderReportBody) {
  return api<OrderReport>(`/api/orders/${encodeURIComponent(orderNo)}/report`, {
    method: 'POST',
    body: JSON.stringify(body),
  })
}

export function queryOrderReports(params: {
  orderNo?: string
  operationCode?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<OrderReport>>(`/api/orders/reports${queryString(params)}`)
}
