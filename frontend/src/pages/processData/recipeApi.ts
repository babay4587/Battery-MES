import { api } from '../../api/http'
import type { PageResult } from '../masterData/masterDataApi'
import type { MaterialOption } from './processApi'

export type PdmRecipe = {
  recipeNid: string
  plant: string | null
  recipeCode: string | null
  recipeName: string | null
  materialCode: string | null
  materialName: string | null
  processNid: string
  processCode: string | null
  processVersion: string | null
  processOpNid: string | null
  operationCode: string | null
  operationName: string | null
  status: number
  remark: string | null
}

export type SavePdmRecipe = {
  plant?: string
  recipeCode?: string
  recipeName: string
  materialCode?: string
  materialName?: string
  processNid: string
  processVersion?: string
  processOpNid: string
  remark?: string
}

export type PdmRecipeStep = {
  recipeStepNid: string
  recipeNid: string | null
  stepSequence: number
  stepClass: string | null
  stepType: number
  materialCode: string | null
  materialName: string | null
  quantity: string | null
  basicUom: string | null
  feedingPortNo: string | null
  paramCode: string | null
  paramName: string | null
  paramDesc: string | null
  targetValue: string | null
  upperValue: string | null
  lowerValue: string | null
  upperControlLimit: string | null
  lowerControlLimit: string | null
  isUpload: number
}

export type SavePdmRecipeStep = {
  stepSequence?: number
  stepClass?: string
  stepType: number
  materialCode?: string
  materialName?: string
  quantity?: string
  basicUom?: string
  feedingPortNo?: string
  paramCode?: string
  paramName?: string
  paramDesc?: string
  targetValue?: string
  upperValue?: string
  lowerValue?: string
  upperControlLimit?: string
  lowerControlLimit?: string
  isUpload?: number
}

export type PdmRecipeProcessOption = {
  processNid: string
  processCode: string | null
  processVersion: string | null
  materialCode: string | null
  materialName: string | null
}

export type PdmRecipeProcessOpOption = {
  processOpNid: string
  operationCode: string | null
  operationName: string | null
  operationSequence: number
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

export function queryRecipes(params: {
  recipeCode?: string
  recipeName?: string
  materialCode?: string
  processCode?: string
  pageIndex: number
  pageSize: number
}) {
  return api<PageResult<PdmRecipe>>(`/api/recipes${queryString(params)}`)
}

export function queryRecipeProcessOptions() {
  return api<PdmRecipeProcessOption[]>('/api/recipes/process-options')
}

export function queryRecipeProcessOperations(processNid: string) {
  return api<PdmRecipeProcessOpOption[]>(`/api/recipes/process-options/${processNid}/operations`)
}

export function queryRecipeMaterialOptions() {
  return api<MaterialOption[]>('/api/recipes/material-options')
}

export function createRecipe(body: SavePdmRecipe) {
  return api<PdmRecipe>('/api/recipes', { method: 'POST', body: JSON.stringify(body) })
}

export function updateRecipe(recipeNid: string, body: SavePdmRecipe) {
  return api<PdmRecipe>(`/api/recipes/${recipeNid}`, { method: 'PUT', body: JSON.stringify(body) })
}

export function copyRecipe(recipeNid: string) {
  return api<PdmRecipe>(`/api/recipes/${recipeNid}/copy`, { method: 'POST' })
}

export function deleteRecipe(recipeNid: string) {
  return api<void>(`/api/recipes/${recipeNid}`, { method: 'DELETE' })
}

export function queryRecipeSteps(recipeNid: string) {
  return api<PdmRecipeStep[]>(`/api/recipes/${recipeNid}/steps`)
}

export function createRecipeStep(recipeNid: string, body: SavePdmRecipeStep) {
  return api<PdmRecipeStep>(`/api/recipes/${recipeNid}/steps`, { method: 'POST', body: JSON.stringify(body) })
}

export function updateRecipeStep(recipeNid: string, recipeStepNid: string, body: SavePdmRecipeStep) {
  return api<PdmRecipeStep>(`/api/recipes/${recipeNid}/steps/${recipeStepNid}`, {
    method: 'PUT',
    body: JSON.stringify(body),
  })
}
