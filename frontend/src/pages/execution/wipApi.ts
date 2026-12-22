import { api } from '../../api/http'
import type { PageResult } from '../masterData/masterDataApi'

export type WipCell = {
  nid: string
  lotNo: string | null
  orderNo: string | null
  materialCode: string | null
  materialName: string | null
  processNid: string | null
  currOperation: string | null
  preOperation: string | null
  nextOperation: string | null
  operationStatus: number
  wipStatus: number
  isOk: number
  equipmentCode: string | null
  inTime: string | null
  outTime: string | null
  opType: number | null
  createTime: string | null
  modifyTime: string | null
}

export type WipEquipmentOption = {
  equipmentCode: string
  equipmentName: string | null
}

export type WipRouteOperation = {
  operationLineNo: string | null
  operationCode: string | null
  operationName: string | null
}

export type SaveWipMove = {
  orderNo: string
  lotNo: string
  operationCode?: string
  equipmentCode?: string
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

export function queryWip(params: {
  orderNo?: string
  lotNo?: string
  currOperation?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<WipCell>>(`/api/wip${queryString(params)}`)
}

export function queryWipEquipmentOptions() {
  return api<WipEquipmentOption[]>('/api/wip/equipment-options')
}

export function queryWipRoute(orderNo: string) {
  return api<WipRouteOperation[]>(`/api/wip/orders/${encodeURIComponent(orderNo)}/route`)
}

export function moveWipIn(body: SaveWipMove) {
  return api<WipCell>('/api/wip/move-in', { method: 'POST', body: JSON.stringify(body) })
}

export function moveWipOut(body: SaveWipMove) {
  return api<WipCell>('/api/wip/move-out', { method: 'POST', body: JSON.stringify(body) })
}
