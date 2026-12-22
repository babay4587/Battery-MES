import { Button, Drawer, Form, Input, InputNumber, Popconfirm, Select, Space, Table, Tabs, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import {
  createMaterialBom,
  createMaterialBomItem,
  createOperation,
  createProcess,
  createProcessOperation,
  deleteMaterialBom,
  deleteMaterialBomItem,
  deleteOperation,
  deleteProcess,
  deleteProcessOperation,
  queryMaterialBomItems,
  queryMaterialBoms,
  queryMaterialOptions,
  queryOperationOptions,
  queryOperations,
  queryProcessOperations,
  queryProcesses,
  updateMaterialBom,
  updateMaterialBomItem,
  updateOperation,
  updateProcess,
  updateProcessOperation,
  type MaterialOption,
  type PdmMaterialBom,
  type PdmMaterialBomItem,
  type PdmOperation,
  type PdmOperationOption,
  type PdmProcess,
  type PdmProcessOperation,
  type SavePdmMaterialBom,
  type SavePdmMaterialBomItem,
  type SavePdmOperation,
  type SavePdmProcess,
  type SavePdmProcessOperation,
} from './processApi'
import { RecipePanel } from './RecipePanel'

const yesNoOptions = [
  { value: 1, label: '是' },
  { value: 0, label: '否' },
]

const revisionOptions = [
  { value: 0, label: '新建' },
  { value: 1, label: '已发布' },
]

function yesNoLabel(value: number | null) {
  if (value === 1) return '是'
  if (value === 0) return '否'
  return '—'
}

export function ProcessDataPage() {
  return (
    <section>
      <h1 className="page-title">工艺数据</h1>
      <p className="page-hint">维护工序、工艺路线、制造 BOM 和配方。先建工序和物料，再挂到工艺路线和 BOM 上，最后按工艺工序维护配方。配方可以复制，也可以删除，删除后步骤一起去掉。刷新后仍从数据库读取。</p>
      <div className="panel master-panel">
        <Tabs
          items={[
            { key: 'operation', label: '工序', children: <OperationPanel /> },
            { key: 'process', label: '工艺路线', children: <ProcessPanel /> },
            { key: 'bom', label: '制造 BOM', children: <BomPanel /> },
            { key: 'recipe', label: '配方', children: <RecipePanel /> },
          ]}
        />
      </div>
    </section>
  )
}

function OperationPanel() {
  const [operationCode, setOperationCode] = useState('')
  const [operationName, setOperationName] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<PdmOperation[]>([])
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: PdmOperation | null } | null>(null)
  const [form] = Form.useForm<SavePdmOperation>()

  async function reload(nextPage = pageIndex, nextSize = pageSize, code = operationCode, name = operationName) {
    setLoading(true)
    try {
      const result = await queryOperations({ operationCode: code, operationName: name, pageIndex: nextPage, pageSize: nextSize })
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工序列表加载失败')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void reload(1, 20, '', '')
  }, [])

  useEffect(() => {
    if (!editor) return
    if (editor.mode === 'edit' && editor.current) {
      form.setFieldsValue({
        operationCode: editor.current.operationCode,
        operationName: editor.current.operationName ?? '',
        operationDesc: editor.current.operationDesc ?? '',
        operationType: editor.current.operationType ?? '',
        sequence: editor.current.sequence ?? undefined,
        plant: editor.current.plant ?? '',
        workCenterCode: editor.current.workCenterCode ?? '',
        workCenterName: editor.current.workCenterName ?? '',
        isSelfOperation: editor.current.isSelfOperation ?? 0,
        isMustOperation: editor.current.isMustOperation ?? 0,
        isKeyOperation: editor.current.isKeyOperation ?? 0,
        isRecipeMgt: editor.current.isRecipeMgt ?? 0,
      })
      return
    }
    form.setFieldsValue({
      operationCode: '',
      operationName: '',
      operationDesc: '',
      operationType: '',
      plant: '',
      workCenterCode: '',
      workCenterName: '',
      isSelfOperation: 1,
      isMustOperation: 1,
      isKeyOperation: 0,
      isRecipeMgt: 0,
    })
  }, [editor, form])

  const columns: ColumnsType<PdmOperation> = [
    { title: '工序编码', dataIndex: 'operationCode', width: 140 },
    { title: '工序名称', dataIndex: 'operationName', width: 160 },
    { title: '顺序', dataIndex: 'sequence', width: 80, render: (value: number | null) => value ?? '—' },
    { title: '工作中心', dataIndex: 'workCenterName', width: 140, render: (value: string | null) => value || '—' },
    { title: '关键工序', dataIndex: 'isKeyOperation', width: 90, render: (value: number | null) => yesNoLabel(value) },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Popconfirm title="删除这个工序？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.operationNid)}>
            <Button size="small" type="link" danger>
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  return (
    <>
      <div className="query-bar">
        <Input
          size="small"
          allowClear
          placeholder="工序编码"
          value={operationCode}
          onChange={(event) => setOperationCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, operationCode, operationName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="工序名称"
          value={operationName}
          onChange={(event) => setOperationName(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, operationCode, operationName)}
        />
        <Button size="small" type="primary" onClick={() => void reload(1, pageSize, operationCode, operationName)}>
          查询
        </Button>
        <Button
          size="small"
          onClick={() => {
            setOperationCode('')
            setOperationName('')
            void reload(1, pageSize, '', '')
          }}
        >
          重置
        </Button>
        <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
          新增工序
        </Button>
      </div>
      <Table
        size="small"
        rowKey="operationNid"
        loading={loading}
        columns={columns}
        dataSource={rows}
        pagination={{
          current: pageIndex,
          pageSize,
          total,
          showSizeChanger: true,
          showTotal: (count) => `共 ${count} 条`,
          onChange: (page, size) => void reload(page, size, operationCode, operationName),
        }}
      />
      <Drawer
        title={editor?.mode === 'edit' ? '编辑工序' : '新增工序'}
        placement="right"
        width={640}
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
              if (editor.mode === 'create') {
                await createOperation(values)
              } else if (editor.current) {
                await updateOperation(editor.current.operationNid, values)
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
          <Form.Item label="工序编码" name="operationCode" rules={[{ required: true, message: '请输入工序编码' }]}>
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="工序名称" name="operationName" rules={[{ required: true, message: '请输入工序名称' }]}>
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工序描述" name="operationDesc">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工序类型" name="operationType">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="顺序" name="sequence">
            <InputNumber style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="工作中心编码" name="workCenterCode">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="工作中心名称" name="workCenterName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="自制工序" name="isSelfOperation">
            <Select options={yesNoOptions} />
          </Form.Item>
          <Form.Item label="必过工序" name="isMustOperation">
            <Select options={yesNoOptions} />
          </Form.Item>
          <Form.Item label="关键工序" name="isKeyOperation">
            <Select options={yesNoOptions} />
          </Form.Item>
          <Form.Item label="配方管理" name="isRecipeMgt">
            <Select options={yesNoOptions} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
        </Form>
      </Drawer>
    </>
  )

  async function remove(operationNid: string) {
    try {
      await deleteOperation(operationNid)
      message.success('已删除')
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}

function ProcessPanel() {
  const [processCode, setProcessCode] = useState('')
  const [materialCode, setMaterialCode] = useState('')
  const [materialName, setMaterialName] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<PdmProcess[]>([])
  const [selected, setSelected] = useState<PdmProcess | null>(null)
  const [operations, setOperations] = useState<PdmProcessOperation[]>([])
  const [materials, setMaterials] = useState<MaterialOption[]>([])
  const [operationOptions, setOperationOptions] = useState<PdmOperationOption[]>([])
  const [loading, setLoading] = useState(false)
  const [detailLoading, setDetailLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: PdmProcess | null } | null>(null)
  const [opEditor, setOpEditor] = useState<{ mode: 'create' | 'edit'; current: PdmProcessOperation | null } | null>(null)
  const [form] = Form.useForm<SavePdmProcess>()
  const [opForm] = Form.useForm<SavePdmProcessOperation>()

  async function reload(nextPage = pageIndex, nextSize = pageSize, code = processCode, matCode = materialCode, matName = materialName) {
    setLoading(true)
    try {
      const [result, materialList, operationList] = await Promise.all([
        queryProcesses({ processCode: code, materialCode: matCode, materialName: matName, pageIndex: nextPage, pageSize: nextSize }),
        queryMaterialOptions(),
        queryOperationOptions(),
      ])
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setMaterials(materialList)
      setOperationOptions(operationList)
      if (selected) {
        const next = result.items.find((item) => item.processNid === selected.processNid) ?? null
        setSelected(next)
        if (next) await loadOperations(next.processNid)
        else setOperations([])
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工艺路线加载失败')
    } finally {
      setLoading(false)
    }
  }

  async function loadOperations(processNid: string) {
    setDetailLoading(true)
    try {
      setOperations(await queryProcessOperations(processNid))
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工艺工序加载失败')
    } finally {
      setDetailLoading(false)
    }
  }

  useEffect(() => {
    void reload(1, 20, '', '', '')
  }, [])

  useEffect(() => {
    if (!editor) return
    if (editor.mode === 'edit' && editor.current) {
      form.setFieldsValue({
        plant: editor.current.plant ?? '',
        productionLine: editor.current.productionLine ?? '',
        materialCode: editor.current.materialCode ?? '',
        materialName: editor.current.materialName ?? '',
        processCode: editor.current.processCode ?? '',
        processVersion: editor.current.processVersion ?? '',
        bomVersion: editor.current.bomVersion ?? '',
        revisionStatus: editor.current.revisionStatus,
        processType: editor.current.processType ?? undefined,
      })
      return
    }
    form.setFieldsValue({
      plant: '',
      productionLine: '',
      materialCode: undefined,
      materialName: '',
      processCode: '',
      processVersion: 'A',
      bomVersion: '',
      revisionStatus: 0,
    })
  }, [editor, form])

  useEffect(() => {
    if (!opEditor) return
    if (opEditor.mode === 'edit' && opEditor.current) {
      opForm.setFieldsValue({
        operationSequence: opEditor.current.operationSequence,
        operationCode: opEditor.current.operationCode ?? '',
        operationName: opEditor.current.operationName ?? '',
        operationDesc: opEditor.current.operationDesc ?? '',
        workCenterCode: opEditor.current.workCenterCode ?? '',
        workCenterName: opEditor.current.workCenterName ?? '',
        isFirst: opEditor.current.isFirst ?? 0,
        isLast: opEditor.current.isLast ?? 0,
      })
      return
    }
    opForm.setFieldsValue({
      operationSequence: undefined,
      operationCode: undefined,
      operationName: '',
      operationDesc: '',
      workCenterCode: '',
      workCenterName: '',
      isFirst: 0,
      isLast: 0,
    })
  }, [opEditor, opForm])

  const columns: ColumnsType<PdmProcess> = [
    { title: '工艺路线编号', dataIndex: 'processCode', width: 150, render: (value: string | null) => value || '—' },
    { title: '版本', dataIndex: 'processVersion', width: 80, render: (value: string | null) => value || '—' },
    { title: '产品编码', dataIndex: 'materialCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '产品名称', dataIndex: 'materialName', width: 160, render: (value: string | null) => value || '—' },
    { title: 'BOM 版本', dataIndex: 'bomVersion', width: 100, render: (value: string | null) => value || '—' },
    {
      title: '状态',
      dataIndex: 'revisionStatus',
      width: 90,
      render: (value: number) => revisionOptions.find((item) => item.value === value)?.label ?? String(value),
    },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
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
          <Popconfirm title="删除这条工艺路线？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.processNid)}>
            <Button size="small" type="link" danger onClick={(event) => event.stopPropagation()}>
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  const opColumns: ColumnsType<PdmProcessOperation> = [
    { title: '顺序', dataIndex: 'operationSequence', width: 80 },
    { title: '工序编码', dataIndex: 'operationCode', width: 120 },
    { title: '工序名称', dataIndex: 'operationName', width: 140 },
    { title: '工作中心', dataIndex: 'workCenterName', width: 140, render: (value: string | null) => value || '—' },
    { title: '首工序', dataIndex: 'isFirst', width: 80, render: (value: number | null) => yesNoLabel(value) },
    { title: '末工序', dataIndex: 'isLast', width: 80, render: (value: number | null) => yesNoLabel(value) },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setOpEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Popconfirm title="删除这道工艺工序？" okText="删除" cancelText="取消" onConfirm={() => void removeOperation(row.processOpNid)}>
            <Button size="small" type="link" danger>
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  return (
    <>
      <div className="query-bar">
        <Input
          size="small"
          allowClear
          placeholder="工艺路线编号"
          value={processCode}
          onChange={(event) => setProcessCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, processCode, materialCode, materialName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="产品编码"
          value={materialCode}
          onChange={(event) => setMaterialCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, processCode, materialCode, materialName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="产品名称"
          value={materialName}
          onChange={(event) => setMaterialName(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, processCode, materialCode, materialName)}
        />
        <Button size="small" type="primary" onClick={() => void reload(1, pageSize, processCode, materialCode, materialName)}>
          查询
        </Button>
        <Button
          size="small"
          onClick={() => {
            setProcessCode('')
            setMaterialCode('')
            setMaterialName('')
            void reload(1, pageSize, '', '', '')
          }}
        >
          重置
        </Button>
        <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
          新增工艺路线
        </Button>
      </div>
      <Table
        size="small"
        rowKey="processNid"
        loading={loading}
        columns={columns}
        dataSource={rows}
        rowClassName={(row) => (selected?.processNid === row.processNid ? 'selected-row' : '')}
        onRow={(row) => ({
          onClick: () => {
            setSelected(row)
            void loadOperations(row.processNid)
          },
        })}
        pagination={{
          current: pageIndex,
          pageSize,
          total,
          showSizeChanger: true,
          showTotal: (count) => `共 ${count} 条`,
          onChange: (page, size) => void reload(page, size, processCode, materialCode, materialName),
        }}
      />
      <div className="detail-block">
        <div className="panel-toolbar">
          <strong>{selected ? `工艺工序：${selected.processCode ?? ''} ${selected.processVersion ?? ''}` : '工艺工序'}</strong>
          <Button size="small" type="primary" disabled={!selected} onClick={() => setOpEditor({ mode: 'create', current: null })}>
            新增工序
          </Button>
        </div>
        {selected ? (
          <Table size="small" rowKey="processOpNid" loading={detailLoading} columns={opColumns} dataSource={operations} pagination={false} />
        ) : (
          <p className="page-hint">先点选一条工艺路线，再维护它的工序。</p>
        )}
      </div>
      <Drawer
        title={editor?.mode === 'edit' ? '编辑工艺路线' : '新增工艺路线'}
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
              if (editor.mode === 'create') {
                await createProcess(values)
              } else if (editor.current) {
                await updateProcess(editor.current.processNid, values)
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
          <Form.Item label="工艺路线编号" name="processCode" rules={[{ required: true, message: '请输入工艺路线编号' }]}>
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="工艺路线版本" name="processVersion" rules={[{ required: true, message: '请输入工艺路线版本' }]}>
            <Input maxLength={64} />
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
              }}
            />
          </Form.Item>
          <Form.Item label="产品名称" name="materialName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="BOM 版本" name="bomVersion">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="产线" name="productionLine">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="状态" name="revisionStatus">
            <Select options={revisionOptions} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
        </Form>
      </Drawer>
      <Drawer
        title={opEditor?.mode === 'edit' ? '编辑工艺工序' : '新增工艺工序'}
        placement="right"
        width={640}
        maskClosable={false}
        destroyOnHidden
        open={opEditor !== null}
        onClose={() => setOpEditor(null)}
        extra={
          <Space>
            <Button size="small" onClick={() => setOpEditor(null)}>
              取消
            </Button>
            <Button size="small" type="primary" loading={saving} onClick={() => opForm.submit()}>
              保存
            </Button>
          </Space>
        }
      >
        <Form
          form={opForm}
          layout="vertical"
          size="small"
          onFinish={async (values) => {
            if (!opEditor || !selected) return
            setSaving(true)
            try {
              if (opEditor.mode === 'create') {
                await createProcessOperation(selected.processNid, values)
              } else if (opEditor.current) {
                await updateProcessOperation(selected.processNid, opEditor.current.processOpNid, values)
              }
              message.success('已保存')
              setOpEditor(null)
              await loadOperations(selected.processNid)
            } catch (error) {
              message.error(error instanceof Error ? error.message : '保存失败')
            } finally {
              setSaving(false)
            }
          }}
        >
          <Form.Item label="工序" name="operationCode" rules={[{ required: true, message: '请选择工序' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              options={operationOptions.map((item) => ({ value: item.operationCode, label: `${item.operationCode}  ${item.operationName}` }))}
              placeholder={operationOptions.length === 0 ? '请先维护工序' : '选择工序'}
              onChange={(value) => {
                const operation = operationOptions.find((item) => item.operationCode === value)
                opForm.setFieldValue('operationName', operation?.operationName ?? '')
              }}
            />
          </Form.Item>
          <Form.Item label="工序名称" name="operationName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="顺序" name="operationSequence">
            <InputNumber style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="工序描述" name="operationDesc">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工作中心编码" name="workCenterCode">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="工作中心名称" name="workCenterName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="首工序" name="isFirst">
            <Select options={yesNoOptions} />
          </Form.Item>
          <Form.Item label="末工序" name="isLast">
            <Select options={yesNoOptions} />
          </Form.Item>
        </Form>
      </Drawer>
    </>
  )

  async function remove(processNid: string) {
    try {
      await deleteProcess(processNid)
      message.success('已删除')
      if (selected?.processNid === processNid) {
        setSelected(null)
        setOperations([])
      }
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }

  async function removeOperation(processOpNid: string) {
    if (!selected) return
    try {
      await deleteProcessOperation(selected.processNid, processOpNid)
      message.success('已删除')
      await loadOperations(selected.processNid)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}

function BomPanel() {
  const [materialCode, setMaterialCode] = useState('')
  const [materialName, setMaterialName] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<PdmMaterialBom[]>([])
  const [selected, setSelected] = useState<PdmMaterialBom | null>(null)
  const [items, setItems] = useState<PdmMaterialBomItem[]>([])
  const [materials, setMaterials] = useState<MaterialOption[]>([])
  const [loading, setLoading] = useState(false)
  const [detailLoading, setDetailLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: PdmMaterialBom | null } | null>(null)
  const [itemEditor, setItemEditor] = useState<{ mode: 'create' | 'edit'; current: PdmMaterialBomItem | null } | null>(null)
  const [form] = Form.useForm<SavePdmMaterialBom>()
  const [itemForm] = Form.useForm<SavePdmMaterialBomItem>()

  async function reload(nextPage = pageIndex, nextSize = pageSize, code = materialCode, name = materialName) {
    setLoading(true)
    try {
      const [result, materialList] = await Promise.all([
        queryMaterialBoms({ materialCode: code, materialName: name, pageIndex: nextPage, pageSize: nextSize }),
        queryMaterialOptions(),
      ])
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setMaterials(materialList)
      if (selected) {
        const next = result.items.find((item) => item.materialBomNid === selected.materialBomNid) ?? null
        setSelected(next)
        if (next) await loadItems(next.materialBomNid)
        else setItems([])
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : '制造 BOM 加载失败')
    } finally {
      setLoading(false)
    }
  }

  async function loadItems(materialBomNid: string) {
    setDetailLoading(true)
    try {
      setItems(await queryMaterialBomItems(materialBomNid))
    } catch (error) {
      message.error(error instanceof Error ? error.message : 'BOM 明细加载失败')
    } finally {
      setDetailLoading(false)
    }
  }

  useEffect(() => {
    void reload(1, 20, '', '')
  }, [])

  useEffect(() => {
    if (!editor) return
    if (editor.mode === 'edit' && editor.current) {
      form.setFieldsValue({
        plant: editor.current.plant ?? '',
        materialCode: editor.current.materialCode ?? '',
        materialName: editor.current.materialName ?? '',
        bomVersion: editor.current.bomVersion ?? '',
        status: editor.current.status ?? '01',
        basicQty: editor.current.basicQty ?? 1,
        basicUom: editor.current.basicUom ?? '',
        text: editor.current.text ?? '',
      })
      return
    }
    form.setFieldsValue({
      plant: '',
      materialCode: undefined,
      materialName: '',
      bomVersion: 'A',
      status: '01',
      basicQty: 1,
      basicUom: '',
      text: '',
    })
  }, [editor, form])

  useEffect(() => {
    if (!itemEditor) return
    if (itemEditor.mode === 'edit' && itemEditor.current) {
      itemForm.setFieldsValue({
        materialItemNo: itemEditor.current.materialItemNo ?? '',
        materialCode: itemEditor.current.materialCode ?? '',
        materialName: itemEditor.current.materialName ?? '',
        quantity: itemEditor.current.quantity ?? 1,
        basicUom: itemEditor.current.basicUom ?? '',
        lossRate: itemEditor.current.lossRate ?? undefined,
      })
      return
    }
    itemForm.setFieldsValue({
      materialItemNo: '',
      materialCode: undefined,
      materialName: '',
      quantity: 1,
      basicUom: '',
    })
  }, [itemEditor, itemForm])

  const columns: ColumnsType<PdmMaterialBom> = [
    { title: '产品编码', dataIndex: 'materialCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '产品名称', dataIndex: 'materialName', width: 160, render: (value: string | null) => value || '—' },
    { title: 'BOM 版本', dataIndex: 'bomVersion', width: 100, render: (value: string | null) => value || '—' },
    { title: '基本数量', dataIndex: 'basicQty', width: 90, render: (value: number | null) => value ?? '—' },
    { title: '基本单位', dataIndex: 'basicUom', width: 90, render: (value: string | null) => value || '—' },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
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
          <Popconfirm title="删除这条制造 BOM？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.materialBomNid)}>
            <Button size="small" type="link" danger onClick={(event) => event.stopPropagation()}>
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  const itemColumns: ColumnsType<PdmMaterialBomItem> = [
    { title: '行号', dataIndex: 'materialItemNo', width: 80, render: (value: string | null) => value || '—' },
    { title: '物料编码', dataIndex: 'materialCode', width: 140 },
    { title: '物料名称', dataIndex: 'materialName', width: 160 },
    { title: '数量', dataIndex: 'quantity', width: 80, render: (value: number | null) => value ?? '—' },
    { title: '单位', dataIndex: 'basicUom', width: 80, render: (value: string | null) => value || '—' },
    { title: '损耗率', dataIndex: 'lossRate', width: 80, render: (value: number | null) => value ?? '—' },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setItemEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Popconfirm title="删除这条 BOM 明细？" okText="删除" cancelText="取消" onConfirm={() => void removeItem(row.materialBomItemNid)}>
            <Button size="small" type="link" danger>
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  return (
    <>
      <div className="query-bar">
        <Input
          size="small"
          allowClear
          placeholder="产品编码"
          value={materialCode}
          onChange={(event) => setMaterialCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, materialCode, materialName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="产品名称"
          value={materialName}
          onChange={(event) => setMaterialName(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, materialCode, materialName)}
        />
        <Button size="small" type="primary" onClick={() => void reload(1, pageSize, materialCode, materialName)}>
          查询
        </Button>
        <Button
          size="small"
          onClick={() => {
            setMaterialCode('')
            setMaterialName('')
            void reload(1, pageSize, '', '')
          }}
        >
          重置
        </Button>
        <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
          新增制造 BOM
        </Button>
      </div>
      <Table
        size="small"
        rowKey="materialBomNid"
        loading={loading}
        columns={columns}
        dataSource={rows}
        rowClassName={(row) => (selected?.materialBomNid === row.materialBomNid ? 'selected-row' : '')}
        onRow={(row) => ({
          onClick: () => {
            setSelected(row)
            void loadItems(row.materialBomNid)
          },
        })}
        pagination={{
          current: pageIndex,
          pageSize,
          total,
          showSizeChanger: true,
          showTotal: (count) => `共 ${count} 条`,
          onChange: (page, size) => void reload(page, size, materialCode, materialName),
        }}
      />
      <div className="detail-block">
        <div className="panel-toolbar">
          <strong>{selected ? `BOM 明细：${selected.materialCode ?? ''} ${selected.bomVersion ?? ''}` : 'BOM 明细'}</strong>
          <Button size="small" type="primary" disabled={!selected} onClick={() => setItemEditor({ mode: 'create', current: null })}>
            新增明细
          </Button>
        </div>
        {selected ? (
          <Table size="small" rowKey="materialBomItemNid" loading={detailLoading} columns={itemColumns} dataSource={items} pagination={false} />
        ) : (
          <p className="page-hint">先点选一条制造 BOM，再维护它的明细。</p>
        )}
      </div>
      <Drawer
        title={editor?.mode === 'edit' ? '编辑制造 BOM' : '新增制造 BOM'}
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
              if (editor.mode === 'create') {
                await createMaterialBom(values)
              } else if (editor.current) {
                await updateMaterialBom(editor.current.materialBomNid, values)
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
              }}
            />
          </Form.Item>
          <Form.Item label="产品名称" name="materialName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="BOM 版本" name="bomVersion" rules={[{ required: true, message: '请输入 BOM 版本' }]}>
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="基本数量" name="basicQty">
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="基本单位" name="basicUom">
            <Input maxLength={32} />
          </Form.Item>
          <Form.Item label="状态" name="status">
            <Input maxLength={8} />
          </Form.Item>
          <Form.Item label="说明" name="text">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
        </Form>
      </Drawer>
      <Drawer
        title={itemEditor?.mode === 'edit' ? '编辑 BOM 明细' : '新增 BOM 明细'}
        placement="right"
        width={640}
        maskClosable={false}
        destroyOnHidden
        open={itemEditor !== null}
        onClose={() => setItemEditor(null)}
        extra={
          <Space>
            <Button size="small" onClick={() => setItemEditor(null)}>
              取消
            </Button>
            <Button size="small" type="primary" loading={saving} onClick={() => itemForm.submit()}>
              保存
            </Button>
          </Space>
        }
      >
        <Form
          form={itemForm}
          layout="vertical"
          size="small"
          onFinish={async (values) => {
            if (!itemEditor || !selected) return
            setSaving(true)
            try {
              if (itemEditor.mode === 'create') {
                await createMaterialBomItem(selected.materialBomNid, values)
              } else if (itemEditor.current) {
                await updateMaterialBomItem(selected.materialBomNid, itemEditor.current.materialBomItemNid, values)
              }
              message.success('已保存')
              setItemEditor(null)
              await loadItems(selected.materialBomNid)
            } catch (error) {
              message.error(error instanceof Error ? error.message : '保存失败')
            } finally {
              setSaving(false)
            }
          }}
        >
          <Form.Item label="行号" name="materialItemNo">
            <Input maxLength={32} />
          </Form.Item>
          <Form.Item label="物料" name="materialCode" rules={[{ required: true, message: '请选择物料' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              options={materials.map((item) => ({ value: item.materialCode, label: `${item.materialCode}  ${item.materialName}` }))}
              placeholder={materials.length === 0 ? '请先在基础数据维护物料' : '选择物料'}
              onChange={(value) => {
                const material = materials.find((item) => item.materialCode === value)
                itemForm.setFieldValue('materialName', material?.materialName ?? '')
                itemForm.setFieldValue('basicUom', material?.basicUom ?? '')
              }}
            />
          </Form.Item>
          <Form.Item label="物料名称" name="materialName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="数量" name="quantity">
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="单位" name="basicUom">
            <Input maxLength={32} />
          </Form.Item>
          <Form.Item label="损耗率" name="lossRate">
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
        </Form>
      </Drawer>
    </>
  )

  async function remove(materialBomNid: string) {
    try {
      await deleteMaterialBom(materialBomNid)
      message.success('已删除')
      if (selected?.materialBomNid === materialBomNid) {
        setSelected(null)
        setItems([])
      }
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }

  async function removeItem(itemNid: string) {
    if (!selected) return
    try {
      await deleteMaterialBomItem(selected.materialBomNid, itemNid)
      message.success('已删除')
      await loadItems(selected.materialBomNid)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}
