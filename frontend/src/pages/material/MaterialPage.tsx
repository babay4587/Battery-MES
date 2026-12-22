import { Button, Input, InputNumber, Select, Table, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import {
  createWarehouse,
  queryWarehouseMaterialOptions,
  queryWarehouseReturns,
  queryWarehouseStock,
  queryWarehouses,
  receiveWarehouseStock,
  returnWarehouseStock,
  type Warehouse,
  type WarehouseMaterialOption,
  type WarehouseReturn,
  type WarehouseStock,
} from './warehouseApi'

function formatTime(value: string | null) {
  return value ? value.replace('T', ' ').slice(0, 19) : '—'
}

function formatQty(value: number) {
  return Number.isInteger(value) ? String(value) : value.toFixed(4).replace(/0+$/, '').replace(/\.$/, '')
}

export function MaterialPage() {
  const [warehouses, setWarehouses] = useState<Warehouse[]>([])
  const [materials, setMaterials] = useState<WarehouseMaterialOption[]>([])
  const [warehouseCode, setWarehouseCode] = useState<string>()
  const [newWarehouseCode, setNewWarehouseCode] = useState('')
  const [newWarehouseName, setNewWarehouseName] = useState('')
  const [receiveMaterial, setReceiveMaterial] = useState<string>()
  const [receiveBatch, setReceiveBatch] = useState('')
  const [receiveQty, setReceiveQty] = useState<number | null>(1)
  const [returnBatch, setReturnBatch] = useState('')
  const [returnQty, setReturnQty] = useState<number | null>(1)
  const [returnRemark, setReturnRemark] = useState('')
  const [queryMaterialCode, setQueryMaterialCode] = useState('')
  const [queryMaterialName, setQueryMaterialName] = useState('')
  const [queryBatch, setQueryBatch] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<WarehouseStock[]>([])
  const [returns, setReturns] = useState<WarehouseReturn[]>([])
  const [returnTotal, setReturnTotal] = useState(0)
  const [current, setCurrent] = useState<WarehouseStock | null>(null)
  const [loading, setLoading] = useState(false)
  const [acting, setActing] = useState(false)

  async function reloadWarehouses() {
    const list = await queryWarehouses()
    setWarehouses(list)
    if (!warehouseCode && list[0]) {
      setWarehouseCode(list[0].warehouseCode)
    }
    return list
  }

  async function reloadStock(
    nextPage = pageIndex,
    nextSize = pageSize,
    nextWarehouse = warehouseCode,
    nextCode = queryMaterialCode,
    nextName = queryMaterialName,
    nextBatch = queryBatch,
  ) {
    setLoading(true)
    try {
      const result = await queryWarehouseStock({
        warehouseCode: nextWarehouse,
        materialCode: nextCode,
        materialName: nextName,
        materialBatch: nextBatch,
        pageIndex: nextPage,
        pageSize: nextSize,
      })
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setCurrent((prev) => {
        const focusBatch = nextBatch || prev?.materialBatch
        if (!focusBatch) return prev
        return result.items.find((item) => item.materialBatch === focusBatch) ?? prev
      })
    } catch (error) {
      message.error(error instanceof Error ? error.message : '库存查询失败')
    } finally {
      setLoading(false)
    }
  }

  async function reloadReturns(nextWarehouse = warehouseCode, nextBatch = queryBatch) {
    try {
      const result = await queryWarehouseReturns({
        warehouseCode: nextWarehouse,
        materialBatch: nextBatch,
        pageIndex: 1,
        pageSize: 20,
      })
      setReturns(result.items)
      setReturnTotal(result.total)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '退料单查询失败')
    }
  }

  useEffect(() => {
    void Promise.all([reloadWarehouses(), queryWarehouseMaterialOptions()])
      .then(([list, options]) => {
        setMaterials(options)
        const first = list[0]?.warehouseCode
        void reloadStock(1, 20, first, '', '', '')
        void reloadReturns(first, '')
      })
      .catch((error: unknown) => {
        message.error(error instanceof Error ? error.message : '物料管理页加载失败')
      })
  }, [])

  async function runCreateWarehouse() {
    if (!newWarehouseCode.trim() || !newWarehouseName.trim()) {
      message.error('请输入仓库编码和名称')
      return
    }
    setActing(true)
    try {
      const saved = await createWarehouse({
        warehouseCode: newWarehouseCode.trim(),
        warehouseName: newWarehouseName.trim(),
      })
      message.success('线边库已保存')
      setNewWarehouseCode('')
      setNewWarehouseName('')
      await reloadWarehouses()
      setWarehouseCode(saved.warehouseCode)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '保存线边库失败')
    } finally {
      setActing(false)
    }
  }

  async function runReceive() {
    if (!receiveMaterial) {
      message.error('请选择物料')
      return
    }
    if (!receiveBatch.trim()) {
      message.error('请输入物料批次')
      return
    }
    if (!receiveQty || receiveQty <= 0) {
      message.error('领料数量必须大于 0')
      return
    }
    setActing(true)
    try {
      const saved = await receiveWarehouseStock({
        warehouseCode,
        materialCode: receiveMaterial,
        materialBatch: receiveBatch.trim(),
        quantity: receiveQty,
      })
      setCurrent(saved)
      setQueryBatch(saved.materialBatch ?? receiveBatch.trim())
      message.success('领料成功')
      await reloadStock(1, pageSize, warehouseCode, queryMaterialCode, queryMaterialName, saved.materialBatch ?? receiveBatch.trim())
    } catch (error) {
      message.error(error instanceof Error ? error.message : '领料失败')
    } finally {
      setActing(false)
    }
  }

  async function runReturn() {
    const batch = returnBatch.trim() || current?.materialBatch || ''
    if (!batch) {
      message.error('请输入物料批次')
      return
    }
    if (!returnQty || returnQty <= 0) {
      message.error('退料数量必须大于 0')
      return
    }
    setActing(true)
    try {
      const saved = await returnWarehouseStock({
        warehouseCode,
        materialBatch: batch,
        quantity: returnQty,
        remark: returnRemark.trim() || undefined,
      })
      const nextBatch = saved.materialBatch ?? batch
      setQueryBatch(nextBatch)
      await reloadStock(1, pageSize, warehouseCode, queryMaterialCode, queryMaterialName, nextBatch)
      await reloadReturns(warehouseCode, nextBatch)
      message.success(`退料成功，单号 ${saved.returnNo ?? ''}`)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '退料失败')
    } finally {
      setActing(false)
    }
  }

  const stockColumns: ColumnsType<WarehouseStock> = [
    { title: '仓库', dataIndex: 'warehouseCode', width: 110, render: (value: string | null) => value || '—' },
    { title: '物料编码', dataIndex: 'materialCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '物料名称', dataIndex: 'materialName', width: 160, render: (value: string | null) => value || '—' },
    { title: '物料批次', dataIndex: 'materialBatch', width: 180, render: (value: string | null) => value || '—' },
    { title: '单位', dataIndex: 'uom', width: 70, render: (value: string | null) => value || '—' },
    { title: '入库数量', dataIndex: 'instockQty', width: 90, render: (value: number) => formatQty(value) },
    { title: '剩余数量', dataIndex: 'remainQty', width: 90, render: (value: number) => formatQty(value) },
    { title: '退料数量', dataIndex: 'returnQty', width: 90, render: (value: number) => formatQty(value) },
    { title: '更新时间', dataIndex: 'modifyTime', width: 160, render: (value: string | null) => formatTime(value) },
  ]

  const returnColumns: ColumnsType<WarehouseReturn> = [
    { title: '退料单号', dataIndex: 'returnNo', width: 180, render: (value: string | null) => value || '—' },
    { title: '仓库', dataIndex: 'warehouseCode', width: 110, render: (value: string | null) => value || '—' },
    { title: '物料编码', dataIndex: 'materialCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '物料批次', dataIndex: 'materialBatch', width: 180, render: (value: string | null) => value || '—' },
    { title: '退料数量', dataIndex: 'returnQty', width: 90, render: (value: number) => formatQty(value) },
    { title: '备注', dataIndex: 'remark', render: (value: string | null) => value || '—' },
    { title: '创建时间', dataIndex: 'createTime', width: 160, render: (value: string | null) => formatTime(value) },
  ]

  return (
    <section>
      <h1 className="page-title">物料管理</h1>
      <p className="page-hint">线边库领料、退料和库存查询。领料直接入本系统库存，不接 SAP、WMS。刷新后库存还在。</p>
      <div className="panel master-panel">
        <div className="query-bar">
          <Select
            size="small"
            showSearch
            placeholder="线边库"
            style={{ width: 220 }}
            value={warehouseCode}
            options={warehouses.map((item) => ({
              value: item.warehouseCode,
              label: item.warehouseName ? `${item.warehouseCode} ${item.warehouseName}` : item.warehouseCode,
            }))}
            onChange={(value) => setWarehouseCode(value)}
          />
          <Input
            size="small"
            allowClear
            placeholder="新仓库编码"
            value={newWarehouseCode}
            onChange={(event) => setNewWarehouseCode(event.target.value)}
          />
          <Input
            size="small"
            allowClear
            placeholder="新仓库名称"
            value={newWarehouseName}
            onChange={(event) => setNewWarehouseName(event.target.value)}
          />
          <Button size="small" loading={acting} onClick={() => void runCreateWarehouse()}>
            保存仓库
          </Button>
        </div>
        <div className="detail-block">
          <div className="panel-toolbar">
            <strong>领料</strong>
          </div>
          <div className="query-bar">
            <Select
              size="small"
              showSearch
              allowClear
              placeholder="领料物料"
              style={{ width: 260 }}
              value={receiveMaterial}
              options={materials.map((item) => ({
                value: item.materialCode,
                label: item.materialName ? `${item.materialCode} ${item.materialName}` : item.materialCode,
              }))}
              onChange={(value) => setReceiveMaterial(value)}
            />
            <Input
              size="small"
              allowClear
              placeholder="领料批次"
              value={receiveBatch}
              onChange={(event) => setReceiveBatch(event.target.value)}
              onPressEnter={() => void runReceive()}
            />
            <InputNumber
              size="small"
              min={0.0001}
              placeholder="领料数量"
              value={receiveQty}
              onChange={(value) => setReceiveQty(value)}
            />
            <Button size="small" type="primary" loading={acting} onClick={() => void runReceive()}>
              领料
            </Button>
          </div>
        </div>
        <div className="detail-block">
          <div className="panel-toolbar">
            <strong>退料</strong>
          </div>
          <div className="query-bar">
            <Input
              size="small"
              allowClear
              placeholder="退料批次"
              value={returnBatch}
              onChange={(event) => setReturnBatch(event.target.value)}
              onPressEnter={() => void runReturn()}
            />
            <InputNumber
              size="small"
              min={0.0001}
              placeholder="退料数量"
              value={returnQty}
              onChange={(value) => setReturnQty(value)}
            />
            <Input
              size="small"
              allowClear
              placeholder="退料备注"
              value={returnRemark}
              onChange={(event) => setReturnRemark(event.target.value)}
            />
            <Button size="small" loading={acting} onClick={() => void runReturn()}>
              退料
            </Button>
          </div>
          {current ? (
            <p className="page-hint">
              当前批次 {current.materialBatch}，物料 {current.materialCode ?? '—'}，剩余 {formatQty(current.remainQty)}
              {current.uom ? ` ${current.uom}` : ''}。
            </p>
          ) : null}
        </div>
        <div className="detail-block">
          <div className="query-bar">
            <Input
              size="small"
              allowClear
              placeholder="查询物料编码"
              value={queryMaterialCode}
              onChange={(event) => setQueryMaterialCode(event.target.value)}
              onPressEnter={() => void reloadStock(1, pageSize)}
            />
            <Input
              size="small"
              allowClear
              placeholder="查询物料名称"
              value={queryMaterialName}
              onChange={(event) => setQueryMaterialName(event.target.value)}
              onPressEnter={() => void reloadStock(1, pageSize)}
            />
            <Input
              size="small"
              allowClear
              placeholder="查询物料批次"
              value={queryBatch}
              onChange={(event) => setQueryBatch(event.target.value)}
              onPressEnter={() => void reloadStock(1, pageSize)}
            />
            <Button
              size="small"
              type="primary"
              onClick={() => {
                void reloadStock(1, pageSize)
                void reloadReturns(warehouseCode, queryBatch)
              }}
            >
              查询库存
            </Button>
            <Button
              size="small"
              onClick={() => {
                setQueryMaterialCode('')
                setQueryMaterialName('')
                setQueryBatch('')
                void reloadStock(1, pageSize, warehouseCode, '', '', '')
                void reloadReturns(warehouseCode, '')
              }}
            >
              重置
            </Button>
          </div>
          <Table
            size="small"
            rowKey="nid"
            loading={loading}
            columns={stockColumns}
            dataSource={rows}
            rowClassName={(row) => (current?.nid === row.nid ? 'selected-row' : '')}
            onRow={(row) => ({
              onClick: () => {
                setCurrent(row)
                if (row.materialBatch) {
                  setReturnBatch(row.materialBatch)
                  setReceiveBatch(row.materialBatch)
                }
                if (row.materialCode) setReceiveMaterial(row.materialCode)
              },
            })}
            pagination={{
              current: pageIndex,
              pageSize,
              total,
              showSizeChanger: true,
              showTotal: (count) => `共 ${count} 条`,
              onChange: (page, size) => void reloadStock(page, size),
            }}
          />
        </div>
        <div className="detail-block">
          <div className="panel-toolbar">
            <strong>退料单</strong>
            <span>共 {returnTotal} 条</span>
          </div>
          <Table size="small" rowKey="nid" pagination={false} columns={returnColumns} dataSource={returns} />
        </div>
      </div>
    </section>
  )
}
