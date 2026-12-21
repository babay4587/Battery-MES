import { api } from '../../api/http'
import type { PageResult } from '../masterData/masterDataApi'

export type PdmOperation = {
  operationNid: string
  operationCode: string
  operationName: string | null
  operationDesc: string | null
  operationType: string | null
  sequence: number | null
  plant: string | null
  workCenterCode: string | null
  workCenterName: string | null
  isSelfOperation: number | null
  isMustOperation: number | null
  isKeyOperation: number | null
  isRecipeMgt: number | null
}

export type SavePdmOperation = {
  operationCode: string
  operationName: string
  operationDesc?: string
  operationType?: string
  sequence?: number
  plant?: string
  workCenterCode?: string
  workCenterName?: string
  isSelfOperation?: number
  isMustOperation?: number
  isKeyOperation?: number
  isRecipeMgt?: number
}

export type PdmOperationOption = {
  operationNid: string
  operationCode: string
  operationName: string
}

export type PdmProcess = {
  processNid: string
  plant: string | null
  productionLine: string | null
  materialCode: string | null
  materialName: string | null
  processCode: string | null
  processVersion: string | null
  bomVersion: string | null
  revisionStatus: number
  processType: number | null
}

export type SavePdmProcess = {
  plant?: string
  productionLine?: string
  materialCode: string
  materialName?: string
  processCode: string
  processVersion: string
  bomVersion?: string
  revisionStatus?: number
  processType?: number
}

export type PdmProcessOperation = {
  processOpNid: string
  processNid: string | null
  operationSequence: number
  operationCode: string | null
  operationName: string | null
  operationDesc: string | null
  workCenterCode: string | null
  workCenterName: string | null
  isFirst: number | null
  isLast: number | null
}

export type SavePdmProcessOperation = {
  operationSequence?: number
  operationCode: string
  operationName?: string
  operationDesc?: string
  workCenterCode?: string
  workCenterName?: string
  isFirst?: number
  isLast?: number
}

export type PdmMaterialBom = {
  materialBomNid: string
  plant: string | null
  materialCode: string | null
  materialName: string | null
  bomVersion: string | null
  status: string | null
  basicQty: number | null
  basicUom: string | null
  text: string | null
}

export type SavePdmMaterialBom = {
  plant?: string
  materialCode: string
  materialName?: string
  bomVersion: string
  status?: string
  basicQty?: number
  basicUom?: string
  text?: string
}

export type PdmMaterialBomItem = {
  materialBomItemNid: string
  materialBomNid: string | null
  materialItemNo: string | null
  materialCode: string | null
  materialName: string | null
  quantity: number | null
  basicUom: string | null
  lossRate: number | null
}

export type SavePdmMaterialBomItem = {
  materialItemNo?: string
  materialCode: string
  materialName?: string
  quantity?: number
  basicUom?: string
  lossRate?: number
}

export type MaterialOption = {
  materialCode: string
  materialName: string
  basicUom: string | null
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

export function queryOperations(params: { operationCode?: string; operationName?: string; pageIndex: number; pageSize: number }) {
  return api<PageResult<PdmOperation>>(`/api/operations${queryString(params)}`)
}

export function queryOperationOptions() {
  return api<PdmOperationOption[]>('/api/operations/options')
}

export function createOperation(body: SavePdmOperation) {
  return api<PdmOperation>('/api/operations', { method: 'POST', body: JSON.stringify(body) })
}

export function updateOperation(operationNid: string, body: SavePdmOperation) {
  return api<PdmOperation>(`/api/operations/${operationNid}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteOperation(operationNid: string) {
  return api<void>(`/api/operations/${operationNid}`, { method: 'DELETE' })
}

export function queryProcesses(params: {
  processCode?: string
  materialCode?: string
  materialName?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<PdmProcess>>(`/api/processes${queryString(params)}`)
}

export function queryMaterialOptions() {
  return api<MaterialOption[]>('/api/processes/material-options')
}

export function createProcess(body: SavePdmProcess) {
  return api<PdmProcess>('/api/processes', { method: 'POST', body: JSON.stringify(body) })
}

export function updateProcess(processNid: string, body: SavePdmProcess) {
  return api<PdmProcess>(`/api/processes/${processNid}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteProcess(processNid: string) {
  return api<void>(`/api/processes/${processNid}`, { method: 'DELETE' })
}

export function queryProcessOperations(processNid: string) {
  return api<PdmProcessOperation[]>(`/api/processes/${processNid}/operations`)
}

export function createProcessOperation(processNid: string, body: SavePdmProcessOperation) {
  return api<PdmProcessOperation>(`/api/processes/${processNid}/operations`, { method: 'POST', body: JSON.stringify(body) })
}

export function updateProcessOperation(processNid: string, processOpNid: string, body: SavePdmProcessOperation) {
  return api<PdmProcessOperation>(`/api/processes/${processNid}/operations/${processOpNid}`, {
    method: 'PUT',
    body: JSON.stringify(body),
  })
}

export function deleteProcessOperation(processNid: string, processOpNid: string) {
  return api<void>(`/api/processes/${processNid}/operations/${processOpNid}`, { method: 'DELETE' })
}

export function queryMaterialBoms(params: { materialCode?: string; materialName?: string; pageIndex: number; pageSize: number }) {
  return api<PageResult<PdmMaterialBom>>(`/api/material-boms${queryString(params)}`)
}

export function createMaterialBom(body: SavePdmMaterialBom) {
  return api<PdmMaterialBom>('/api/material-boms', { method: 'POST', body: JSON.stringify(body) })
}

export function updateMaterialBom(materialBomNid: string, body: SavePdmMaterialBom) {
  return api<PdmMaterialBom>(`/api/material-boms/${materialBomNid}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function deleteMaterialBom(materialBomNid: string) {
  return api<void>(`/api/material-boms/${materialBomNid}`, { method: 'DELETE' })
}

export function queryMaterialBomItems(materialBomNid: string) {
  return api<PdmMaterialBomItem[]>(`/api/material-boms/${materialBomNid}/items`)
}

export function createMaterialBomItem(materialBomNid: string, body: SavePdmMaterialBomItem) {
  return api<PdmMaterialBomItem>(`/api/material-boms/${materialBomNid}/items`, { method: 'POST', body: JSON.stringify(body) })
}

export function updateMaterialBomItem(materialBomNid: string, itemNid: string, body: SavePdmMaterialBomItem) {
  return api<PdmMaterialBomItem>(`/api/material-boms/${materialBomNid}/items/${itemNid}`, {
    method: 'PUT',
    body: JSON.stringify(body),
  })
}

export function deleteMaterialBomItem(materialBomNid: string, itemNid: string) {
  return api<void>(`/api/material-boms/${materialBomNid}/items/${itemNid}`, { method: 'DELETE' })
}
