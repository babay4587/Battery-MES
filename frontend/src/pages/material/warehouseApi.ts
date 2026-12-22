import { api } from '../../api/http'
import type { PageResult } from '../masterData/masterDataApi'

export type Warehouse = {
  nid: string
  types: number
  plant: string | null
  warehouseCode: string
  warehouseName: string | null
  warehouseDesc: string | null
  area: string | null
  line: string | null
}

export type WarehouseStock = {
  nid: string
  warehouseCode: string | null
  materialCode: string | null
  materialName: string | null
  materialBatch: string | null
  uom: string | null
  instockQty: number
  remainQty: number
  returnQty: number
  consumeQty: number
  createTime: string | null
  modifyTime: string | null
}

export type WarehouseReturn = {
  nid: string
  returnNo: string | null
  warehouseCode: string | null
  materialCode: string | null
  materialName: string | null
  materialBatch: string | null
  uom: string | null
  returnQty: number
  status: number
  remark: string | null
  createTime: string | null
}

export type WarehouseMaterialOption = {
  materialCode: string
  materialName: string | null
  basicUom: string | null
}

export type SaveWarehouse = {
  warehouseCode: string
  warehouseName: string
  warehouseDesc?: string
  area?: string
  line?: string
}

export type ReceiveStock = {
  warehouseCode?: string
  materialCode: string
  materialBatch: string
  quantity: number
  uom?: string
}

export type ReturnStock = {
  warehouseCode?: string
  materialBatch: string
  quantity: number
  remark?: string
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

export function queryWarehouses() {
  return api<Warehouse[]>('/api/warehouses')
}

export function createWarehouse(body: SaveWarehouse) {
  return api<Warehouse>('/api/warehouses', { method: 'POST', body: JSON.stringify(body) })
}

export function queryWarehouseStock(params: {
  warehouseCode?: string
  materialCode?: string
  materialName?: string
  materialBatch?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<WarehouseStock>>(`/api/warehouses/stock${queryString(params)}`)
}

export function queryWarehouseMaterialOptions() {
  return api<WarehouseMaterialOption[]>('/api/warehouses/material-options')
}

export function receiveWarehouseStock(body: ReceiveStock) {
  return api<WarehouseStock>('/api/warehouses/receive', { method: 'POST', body: JSON.stringify(body) })
}

export function returnWarehouseStock(body: ReturnStock) {
  return api<WarehouseReturn>('/api/warehouses/return', { method: 'POST', body: JSON.stringify(body) })
}

export function queryWarehouseReturns(params: {
  warehouseCode?: string
  materialBatch?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<WarehouseReturn>>(`/api/warehouses/returns${queryString(params)}`)
}
