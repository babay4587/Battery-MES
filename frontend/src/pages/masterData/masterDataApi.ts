import { api } from '../../api/http'

export type PageResult<T> = {
  items: T[]
  total: number
  pageIndex: number
  pageSize: number
}

export type BasUnit = {
  id: string
  plant: string | null
  unitCode: string | null
  unitName: string | null
  unitType: number | null
  remark: string | null
}

export type BasUnitOption = {
  id: string
  unitCode: string
  unitName: string
}

export type SaveBasUnit = {
  plant?: string
  unitCode: string
  unitName: string
  unitType?: number
  remark?: string
}

export type BasMaterial = {
  materialNid: string
  plant: string | null
  materialCode: string | null
  materialName: string | null
  materialClassCode: string | null
  basicUom: string | null
  materialGroupCode: string | null
  materialGroupName: string | null
  materialModelCode: string | null
  materialModelName: string | null
  productModel: string | null
  productType: string | null
  batteryType: string | null
  traceMode: string | null
  traceLevel: string | null
  purchaseType: string | null
  status: number
  enoughCheck: number | null
  virtualFlag: number | null
  recoilFlag: number | null
  storageLife: number | null
}

export type SaveBasMaterial = {
  plant?: string
  materialCode: string
  materialName: string
  materialClassCode?: string
  basicUom?: string
  materialGroupCode?: string
  materialGroupName?: string
  materialModelCode?: string
  materialModelName?: string
  productModel?: string
  productType?: string
  batteryType?: string
  traceMode?: string
  traceLevel?: string
  purchaseType?: string
  status?: number
  enoughCheck?: number
  virtualFlag?: number
  recoilFlag?: number
  storageLife?: number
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

export function queryUnits(params: { unitCode?: string; unitName?: string; pageIndex: number; pageSize: number }) {
  return api<PageResult<BasUnit>>(`/api/units${queryString(params)}`)
}

export function queryUnitOptions() {
  return api<BasUnitOption[]>('/api/units/options')
}

export function createUnit(body: SaveBasUnit) {
  return api<BasUnit>('/api/units', { method: 'POST', body: JSON.stringify(body) })
}

export function updateUnit(id: string, body: SaveBasUnit) {
  return api<BasUnit>(`/api/units/${id}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteUnit(id: string) {
  return api<void>(`/api/units/${id}`, { method: 'DELETE' })
}

export function queryMaterials(params: { materialCode?: string; materialName?: string; pageIndex: number; pageSize: number }) {
  return api<PageResult<BasMaterial>>(`/api/materials${queryString(params)}`)
}

export function createMaterial(body: SaveBasMaterial) {
  return api<BasMaterial>('/api/materials', { method: 'POST', body: JSON.stringify(body) })
}

export function updateMaterial(materialNid: string, body: SaveBasMaterial) {
  return api<BasMaterial>(`/api/materials/${materialNid}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteMaterial(materialNid: string) {
  return api<void>(`/api/materials/${materialNid}`, { method: 'DELETE' })
}
