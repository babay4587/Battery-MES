import { Button, Input, Select, Table, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import { queryOrders, type PomOrder } from '../workOrders/orderApi'
import {
  moveWipIn,
  moveWipOut,
  queryWip,
  queryWipEquipmentOptions,
  queryWipRoute,
  type WipCell,
  type WipEquipmentOption,
  type WipRouteOperation,
} from './wipApi'

function operationStatusLabel(value: number) {
  if (value === 1) return '已进站'
  if (value === 2) return '已出站'
  return '初始化'
}

function formatTime(value: string | null) {
  return value ? value.replace('T', ' ').slice(0, 19) : '—'
}

export function ExecutionPage() {
  const [orders, setOrders] = useState<PomOrder[]>([])
  const [orderNo, setOrderNo] = useState<string>()
  const [route, setRoute] = useState<WipRouteOperation[]>([])
  const [equipmentOptions, setEquipmentOptions] = useState<WipEquipmentOption[]>([])
  const [equipmentCode, setEquipmentCode] = useState('MANUAL-01')
  const [lotNo, setLotNo] = useState('')
  const [queryLotNo, setQueryLotNo] = useState('')
  const [queryOrderNo, setQueryOrderNo] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<WipCell[]>([])
  const [current, setCurrent] = useState<WipCell | null>(null)
  const [loading, setLoading] = useState(false)
  const [acting, setActing] = useState(false)

  const selectedOrder = orders.find((item) => item.orderNo === orderNo) ?? null

  async function reloadOrders() {
    const result = await queryOrders({ mesOrderStatus: 3, pageIndex: 1, pageSize: 200 })
    setOrders(result.items)
    if (orderNo && !result.items.some((item) => item.orderNo === orderNo)) {
      setOrderNo(undefined)
      setRoute([])
    }
  }

  async function reloadWip(nextPage = pageIndex, nextSize = pageSize, nextLot = queryLotNo, nextOrder = queryOrderNo) {
    setLoading(true)
    try {
      const result = await queryWip({
        lotNo: nextLot,
        orderNo: nextOrder,
        pageIndex: nextPage,
        pageSize: nextSize,
      })
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      const focusLot = nextLot || current?.lotNo
      if (focusLot) {
        setCurrent(result.items.find((item) => item.lotNo === focusLot) ?? current)
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : '在制品查询失败')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void Promise.all([reloadOrders(), queryWipEquipmentOptions(), reloadWip(1, 20, '', '')])
      .then(([, equipment]) => {
        setEquipmentOptions(equipment)
        if (equipment.some((item) => item.equipmentCode === 'MANUAL-01')) {
          setEquipmentCode('MANUAL-01')
        } else if (equipment[0]) {
          setEquipmentCode(equipment[0].equipmentCode)
        }
      })
      .catch((error: unknown) => {
        message.error(error instanceof Error ? error.message : '生产执行页加载失败')
      })
  }, [])

  useEffect(() => {
    if (!orderNo) {
      setRoute([])
      return
    }
    void queryWipRoute(orderNo)
      .then(setRoute)
      .catch((error: unknown) => {
        message.error(error instanceof Error ? error.message : '工艺路线加载失败')
      })
  }, [orderNo])

  async function runMove(kind: 'in' | 'out') {
    if (!orderNo) {
      message.error('请先选择已开工工单')
      return
    }
    if (!lotNo.trim()) {
      message.error('请输入电芯码')
      return
    }
    setActing(true)
    try {
      const body = { orderNo, lotNo: lotNo.trim(), equipmentCode }
      const saved = kind === 'in' ? await moveWipIn(body) : await moveWipOut(body)
      setCurrent(saved)
      setQueryLotNo(saved.lotNo ?? lotNo.trim())
      setQueryOrderNo(orderNo)
      message.success(kind === 'in' ? '进站成功' : '出站成功')
      await reloadWip(1, pageSize, saved.lotNo ?? lotNo.trim(), orderNo)
    } catch (error) {
      message.error(error instanceof Error ? error.message : kind === 'in' ? '进站失败' : '出站失败')
    } finally {
      setActing(false)
    }
  }

  const columns: ColumnsType<WipCell> = [
    { title: '电芯码', dataIndex: 'lotNo', width: 160 },
    { title: '工单号', dataIndex: 'orderNo', width: 160, render: (value: string | null) => value || '—' },
    { title: '产品编码', dataIndex: 'materialCode', width: 120, render: (value: string | null) => value || '—' },
    { title: '当前工序', dataIndex: 'currOperation', width: 110, render: (value: string | null) => value || '—' },
    { title: '下一工序', dataIndex: 'nextOperation', width: 110, render: (value: string | null) => value || '—' },
    { title: '工序状态', dataIndex: 'operationStatus', width: 90, render: (value: number) => operationStatusLabel(value) },
    { title: '设备', dataIndex: 'equipmentCode', width: 110, render: (value: string | null) => value || '—' },
    { title: '进站时间', dataIndex: 'inTime', width: 160, render: (value: string | null) => formatTime(value) },
    { title: '出站时间', dataIndex: 'outTime', width: 160, render: (value: string | null) => formatTime(value) },
  ]

  return (
    <section>
      <h1 className="page-title">生产执行</h1>
      <p className="page-hint">在已开工的手工工单上，按工艺路线给一条电芯进站、出站。刷新后在制品还在。设备报文进出站仍走原来的试验台。</p>
      <div className="panel master-panel">
        <div className="query-bar">
          <Select
            size="small"
            showSearch
            allowClear
            placeholder="已开工工单"
            style={{ width: 240 }}
            value={orderNo}
            options={orders.map((item) => ({
              value: item.orderNo,
              label: `${item.orderNo} ${item.materialCode ?? ''}`.trim(),
            }))}
            onChange={(value) => setOrderNo(value)}
          />
          <Select
            size="small"
            showSearch
            placeholder="设备"
            style={{ width: 180 }}
            value={equipmentCode}
            options={equipmentOptions.map((item) => ({
              value: item.equipmentCode,
              label: item.equipmentName ? `${item.equipmentCode} ${item.equipmentName}` : item.equipmentCode,
            }))}
            onChange={(value) => setEquipmentCode(value)}
          />
          <Input
            size="small"
            allowClear
            placeholder="电芯码"
            value={lotNo}
            onChange={(event) => setLotNo(event.target.value)}
            onPressEnter={() => void runMove('in')}
          />
          <Button size="small" type="primary" loading={acting} onClick={() => void runMove('in')}>
            进站
          </Button>
          <Button size="small" loading={acting} onClick={() => void runMove('out')}>
            出站
          </Button>
        </div>
        <div className="detail-block">
          <div className="panel-toolbar">
            <strong>{selectedOrder ? `工艺路线：${selectedOrder.orderNo}` : '工艺路线'}</strong>
          </div>
          {selectedOrder ? (
            <Table
              size="small"
              rowKey={(row) => `${row.operationLineNo ?? ''}-${row.operationCode ?? ''}`}
              pagination={false}
              dataSource={route}
              columns={[
                { title: '工序号', dataIndex: 'operationLineNo', width: 80, render: (value: string | null) => value || '—' },
                { title: '工序编码', dataIndex: 'operationCode', width: 120, render: (value: string | null) => value || '—' },
                { title: '工序名称', dataIndex: 'operationName', render: (value: string | null) => value || '—' },
              ]}
            />
          ) : (
            <p className="page-hint">先选一张状态为在制的工单。没有的话，先到工单管理建单、发布并开工。</p>
          )}
          {current ? (
            <p className="page-hint">
              当前电芯 {current.lotNo}，工序 {current.currOperation ?? '—'}，{operationStatusLabel(current.operationStatus)}
              {current.nextOperation ? `，下一工序 ${current.nextOperation}` : '，已到路线末工序'}。
            </p>
          ) : null}
        </div>
        <div className="detail-block">
          <div className="query-bar">
            <Input
              size="small"
              allowClear
              placeholder="查询电芯码"
              value={queryLotNo}
              onChange={(event) => setQueryLotNo(event.target.value)}
              onPressEnter={() => void reloadWip(1, pageSize)}
            />
            <Input
              size="small"
              allowClear
              placeholder="查询工单号"
              value={queryOrderNo}
              onChange={(event) => setQueryOrderNo(event.target.value)}
              onPressEnter={() => void reloadWip(1, pageSize)}
            />
            <Button size="small" type="primary" onClick={() => void reloadWip(1, pageSize)}>
              查询在制品
            </Button>
            <Button
              size="small"
              onClick={() => {
                setQueryLotNo('')
                setQueryOrderNo('')
                void reloadWip(1, pageSize, '', '')
              }}
            >
              重置
            </Button>
          </div>
          <Table
            size="small"
            rowKey="nid"
            loading={loading}
            columns={columns}
            dataSource={rows}
            rowClassName={(row) => (current?.nid === row.nid ? 'selected-row' : '')}
            onRow={(row) => ({
              onClick: () => {
                setCurrent(row)
                if (row.lotNo) setLotNo(row.lotNo)
                if (row.orderNo) setOrderNo(row.orderNo)
              },
            })}
            pagination={{
              current: pageIndex,
              pageSize,
              total,
              showSizeChanger: true,
              showTotal: (count) => `共 ${count} 条`,
              onChange: (page, size) => void reloadWip(page, size),
            }}
          />
        </div>
      </div>
    </section>
  )
}
