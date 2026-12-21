import { Button, Drawer, Form, Input, InputNumber, Popconfirm, Select, Space, Table, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import { queryMaterialOptions, type MaterialOption } from '../processData/processApi'
import {
  createOrder,
  deleteOrder,
  publishOrder,
  startOrder,
  queryBomOptions,
  queryOrderBoms,
  queryOrderOperations,
  queryOrders,
  queryProcessOptions,
  updateOrder,
  type BomOption,
  type PomOrder,
  type PomOrderBom,
  type PomOrderOperation,
  type ProcessOption,
  type SavePomOrder,
} from './orderApi'

const statusOptions = [
  { value: 0, label: '新建' },
  { value: 1, label: '已发布' },
  { value: 3, label: '在制' },
  { value: 4, label: '完工' },
]

function statusLabel(value: number) {
  return statusOptions.find((item) => item.value === value)?.label ?? String(value)
}

export function WorkOrderPage() {
  const [orderNo, setOrderNo] = useState('')
  const [materialCode, setMaterialCode] = useState('')
  const [materialName, setMaterialName] = useState('')
  const [mesOrderStatus, setMesOrderStatus] = useState<number | undefined>()
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<PomOrder[]>([])
  const [selected, setSelected] = useState<PomOrder | null>(null)
  const [operations, setOperations] = useState<PomOrderOperation[]>([])
  const [boms, setBoms] = useState<PomOrderBom[]>([])
  const [materials, setMaterials] = useState<MaterialOption[]>([])
  const [processes, setProcesses] = useState<ProcessOption[]>([])
  const [bomOptions, setBomOptions] = useState<BomOption[]>([])
  const [loading, setLoading] = useState(false)
  const [detailLoading, setDetailLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: PomOrder | null } | null>(null)
  const [form] = Form.useForm<SavePomOrder>()
  const selectedMaterial = Form.useWatch('materialCode', form)

  async function reload(
    nextPage = pageIndex,
    nextSize = pageSize,
    code = orderNo,
    matCode = materialCode,
    matName = materialName,
    status = mesOrderStatus,
  ) {
    setLoading(true)
    try {
      const [result, materialList] = await Promise.all([
        queryOrders({
          orderNo: code,
          materialCode: matCode,
          materialName: matName,
          mesOrderStatus: status,
          pageIndex: nextPage,
          pageSize: nextSize,
        }),
        queryMaterialOptions(),
      ])
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setMaterials(materialList)
      if (selected) {
        const next = result.items.find((item) => item.orderNo === selected.orderNo) ?? null
        setSelected(next)
        if (next) await loadDetail(next.orderNo)
        else {
          setOperations([])
          setBoms([])
        }
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工单列表加载失败')
    } finally {
      setLoading(false)
    }
  }

  async function loadDetail(currentOrderNo: string) {
    setDetailLoading(true)
    try {
      const [operationRows, bomRows] = await Promise.all([queryOrderOperations(currentOrderNo), queryOrderBoms(currentOrderNo)])
      setOperations(operationRows)
      setBoms(bomRows)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工单明细加载失败')
    } finally {
      setDetailLoading(false)
    }
  }

  useEffect(() => {
    void reload(1, 20, '', '', '', undefined)
  }, [])

  useEffect(() => {
    if (!editor) return
    if (editor.mode === 'edit' && editor.current) {
      form.setFieldsValue({
        orderNo: editor.current.orderNo,
        plant: editor.current.plant ?? '',
        orderType: editor.current.orderType ?? 'ZP10',
        materialCode: editor.current.materialCode ?? '',
        materialName: editor.current.materialName ?? '',
        quantity: editor.current.quantity ?? 1,
        basicUom: editor.current.basicUom ?? '',
        planStartDate: editor.current.planStartDate ? editor.current.planStartDate.slice(0, 10) : '',
        planEndDate: editor.current.planEndDate ? editor.current.planEndDate.slice(0, 10) : '',
        bomVersion: editor.current.bomVersion ?? '',
        lineCode: editor.current.lineCode ?? '',
        saleOrder: editor.current.saleOrder ?? '',
        customerName: editor.current.customerName ?? '',
        processNid: editor.current.processNid ?? '',
      })
      return
    }
    form.setFieldsValue({
      orderNo: '',
      plant: '',
      orderType: 'ZP10',
      materialCode: undefined,
      materialName: '',
      quantity: 1,
      basicUom: '',
      planStartDate: '',
      planEndDate: '',
      bomVersion: undefined,
      lineCode: '',
      saleOrder: '',
      customerName: '',
      processNid: undefined,
    })
  }, [editor, form])

  useEffect(() => {
    if (!editor || !selectedMaterial) {
      setProcesses([])
      setBomOptions([])
      return
    }
    void Promise.all([queryProcessOptions(selectedMaterial), queryBomOptions(selectedMaterial)])
      .then(([processList, bomList]) => {
        setProcesses(processList)
        setBomOptions(bomList)
      })
      .catch((error: unknown) => {
        message.error(error instanceof Error ? error.message : '工艺和 BOM 选项加载失败')
      })
  }, [editor, selectedMaterial])

  const columns: ColumnsType<PomOrder> = [
    { title: '工单号', dataIndex: 'orderNo', width: 180 },
    { title: '产品编码', dataIndex: 'materialCode', width: 130, render: (value: string | null) => value || '—' },
    { title: '产品名称', dataIndex: 'materialName', width: 140, render: (value: string | null) => value || '—' },
    { title: '数量', dataIndex: 'quantity', width: 80, render: (value: number | null) => value ?? '—' },
    { title: '工艺路线', dataIndex: 'processCode', width: 140, render: (value: string | null, row) => (value ? `${value} ${row.processVersion ?? ''}` : '—') },
    { title: 'BOM 版本', dataIndex: 'bomVersion', width: 100, render: (value: string | null) => value || '—' },
    { title: '状态', dataIndex: 'mesOrderStatus', width: 80, render: (value: number) => statusLabel(value) },
    { title: '实际开工', dataIndex: 'actStartDate', width: 160, render: (value: string | null) => (value ? value.replace('T', ' ').slice(0, 19) : '—') },
    {
      title: '操作',
      key: 'actions',
      width: 240,
      render: (_, row) => (
        <Space>
          {row.mesOrderStatus === 0 ? (
            <Button
              size="small"
              type="link"
              onClick={(event) => {
                event.stopPropagation()
                setEditor({ mode: 'edit', current: row })
              }}
            >
              编辑
            </Button>
          ) : null}
          {row.mesOrderStatus === 0 ? (
            <Popconfirm title="发布这张工单？" okText="发布" cancelText="取消" onConfirm={() => void publish(row.orderNo)}>
              <Button size="small" type="link" onClick={(event) => event.stopPropagation()}>
                发布
              </Button>
            </Popconfirm>
          ) : null}
          {row.mesOrderStatus === 0 ? (
            <Popconfirm title="删除这张工单？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.orderNo)}>
              <Button size="small" type="link" danger onClick={(event) => event.stopPropagation()}>
                删除
              </Button>
            </Popconfirm>
          ) : null}
          {row.mesOrderStatus === 1 ? (
            <Popconfirm title="开工这张工单？" okText="开工" cancelText="取消" onConfirm={() => void start(row.orderNo)}>
              <Button size="small" type="link" onClick={(event) => event.stopPropagation()}>
                开工
              </Button>
            </Popconfirm>
          ) : null}
        </Space>
      ),
    },
  ]

  return (
    <section>
      <h1 className="page-title">工单管理</h1>
      <p className="page-hint">手工建生产订单。先选产品和工艺路线，保存后是新建，发布后可以开工。开工后状态变成在制。刷新后仍从数据库读取。</p>
      <div className="panel master-panel">
        <div className="query-bar">
          <Input size="small" allowClear placeholder="工单号" value={orderNo} onChange={(event) => setOrderNo(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
          <Input size="small" allowClear placeholder="产品编码" value={materialCode} onChange={(event) => setMaterialCode(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
          <Input size="small" allowClear placeholder="产品名称" value={materialName} onChange={(event) => setMaterialName(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
          <Select
            size="small"
            allowClear
            placeholder="状态"
            style={{ width: 120 }}
            value={mesOrderStatus}
            options={statusOptions}
            onChange={(value) => setMesOrderStatus(value)}
          />
          <Button size="small" type="primary" onClick={() => void reload(1, pageSize)}>
            查询
          </Button>
          <Button
            size="small"
            onClick={() => {
              setOrderNo('')
              setMaterialCode('')
              setMaterialName('')
              setMesOrderStatus(undefined)
              void reload(1, pageSize, '', '', '', undefined)
            }}
          >
            重置
          </Button>
          <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
            新建工单
          </Button>
        </div>
        <Table
          size="small"
          rowKey="orderNo"
          loading={loading}
          columns={columns}
          dataSource={rows}
          rowClassName={(row) => (selected?.orderNo === row.orderNo ? 'selected-row' : '')}
          onRow={(row) => ({
            onClick: () => {
              setSelected(row)
              void loadDetail(row.orderNo)
            },
          })}
          pagination={{
            current: pageIndex,
            pageSize,
            total,
            showSizeChanger: true,
            showTotal: (count) => `共 ${count} 条`,
            onChange: (page, size) => void reload(page, size),
          }}
        />
        <div className="detail-block">
          <div className="panel-toolbar">
            <strong>{selected ? `工单明细：${selected.orderNo}` : '工单明细'}</strong>
          </div>
          {selected ? (
            <>
              <Table
                size="small"
                rowKey="nid"
                loading={detailLoading}
                pagination={false}
                dataSource={operations}
                columns={[
                  { title: '工序号', dataIndex: 'operationLineNo', width: 80 },
                  { title: '工序编码', dataIndex: 'operationCode', width: 120 },
                  { title: '工序名称', dataIndex: 'operationName', width: 140 },
                  { title: '数量', dataIndex: 'operationQuantity', width: 80 },
                  { title: '工作中心', dataIndex: 'workCenterName', render: (value: string | null) => value || '—' },
                ]}
              />
              <Table
                size="small"
                rowKey="nid"
                loading={detailLoading}
                pagination={false}
                style={{ marginTop: 12 }}
                dataSource={boms}
                columns={[
                  { title: '行号', dataIndex: 'lineNo', width: 80, render: (value: string | null) => value || '—' },
                  { title: '物料编码', dataIndex: 'materialCode', width: 140 },
                  { title: '物料名称', dataIndex: 'materialName', width: 140 },
                  { title: '需求数量', dataIndex: 'bomQuantity', width: 90 },
                  { title: '单位', dataIndex: 'bomUom', width: 80, render: (value: string | null) => value || '—' },
                ]}
              />
            </>
          ) : (
            <p className="page-hint">先点选一张工单，查看工序和 BOM。</p>
          )}
        </div>
      </div>
      <Drawer
        title={editor?.mode === 'edit' ? '编辑工单' : '新建工单'}
        placement="right"
        width={720}
        maskClosable={false}
        destroyOnHidden
        open={editor !== null}
        onClose={() => setEditor(null)}
        extra={
          <Space>
            <Button size="small" onClick={() => setEditor(null)}>
              取消
            </Button>
            <Button size="small" type="primary" loading={saving} onClick={() => form.submit()}>
              保存
            </Button>
          </Space>
        }
      >
        <Form
          form={form}
          layout="vertical"
          size="small"
          onFinish={async (values) => {
            if (!editor) return
            setSaving(true)
            try {
              const body: SavePomOrder = {
                ...values,
                planStartDate: values.planStartDate || undefined,
                planEndDate: values.planEndDate || undefined,
              }
              if (editor.mode === 'create') {
                await createOrder(body)
              } else if (editor.current) {
                await updateOrder(editor.current.orderNo, body)
              }
              message.success('已保存')
              setEditor(null)
              await reload()
            } catch (error) {
              message.error(error instanceof Error ? error.message : '保存失败')
            } finally {
              setSaving(false)
            }
          }}
        >
          <Form.Item label="工单号" name="orderNo">
            <Input maxLength={64} placeholder="不填则自动生成" disabled={editor?.mode === 'edit'} />
          </Form.Item>
          <Form.Item label="产品物料" name="materialCode" rules={[{ required: true, message: '请选择产品物料' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              options={materials.map((item) => ({ value: item.materialCode, label: `${item.materialCode}  ${item.materialName}` }))}
              placeholder={materials.length === 0 ? '请先在基础数据维护物料' : '选择产品物料'}
              onChange={(value) => {
                const material = materials.find((item) => item.materialCode === value)
                form.setFieldValue('materialName', material?.materialName ?? '')
                form.setFieldValue('basicUom', material?.basicUom ?? '')
                form.setFieldValue('processNid', undefined)
                form.setFieldValue('bomVersion', undefined)
              }}
            />
          </Form.Item>
          <Form.Item label="产品名称" name="materialName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工艺路线" name="processNid" rules={[{ required: true, message: '请选择工艺路线' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              options={processes.map((item) => ({
                value: item.processNid,
                label: `${item.processCode ?? ''} ${item.processVersion ?? ''}`.trim() || item.processNid,
              }))}
              placeholder={processes.length === 0 ? '请先维护该产品的工艺路线' : '选择工艺路线'}
              onChange={(value) => {
                const process = processes.find((item) => item.processNid === value)
                if (process?.bomVersion) form.setFieldValue('bomVersion', process.bomVersion)
              }}
            />
          </Form.Item>
          <Form.Item label="BOM 版本" name="bomVersion">
            <Select
              allowClear
              options={bomOptions.map((item) => ({ value: item.bomVersion ?? '', label: item.bomVersion ?? '' }))}
              placeholder={bomOptions.length === 0 ? '没有制造 BOM 也可以先建单' : '选择 BOM 版本'}
            />
          </Form.Item>
          <Form.Item label="工单数量" name="quantity" rules={[{ required: true, message: '请输入工单数量' }]}>
            <InputNumber min={0.001} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="单位" name="basicUom">
            <Input maxLength={32} />
          </Form.Item>
          <Form.Item label="计划开始" name="planStartDate">
            <Input type="date" />
          </Form.Item>
          <Form.Item label="计划完成" name="planEndDate">
            <Input type="date" />
          </Form.Item>
          <Form.Item label="订单类型" name="orderType">
            <Input maxLength={32} />
          </Form.Item>
          <Form.Item label="产线" name="lineCode">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="销售订单" name="saleOrder">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="客户名称" name="customerName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
        </Form>
      </Drawer>
    </section>
  )

  async function publish(currentOrderNo: string) {
    try {
      await publishOrder(currentOrderNo)
      message.success('已发布')
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '发布失败')
    }
  }

  async function start(currentOrderNo: string) {
    try {
      await startOrder(currentOrderNo)
      message.success('已开工')
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '开工失败')
    }
  }

  async function remove(currentOrderNo: string) {
    try {
      await deleteOrder(currentOrderNo)
      message.success('已删除')
      if (selected?.orderNo === currentOrderNo) {
        setSelected(null)
        setOperations([])
        setBoms([])
      }
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}
