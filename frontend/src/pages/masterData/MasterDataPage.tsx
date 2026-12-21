import { Button, Drawer, Form, Input, InputNumber, Popconfirm, Select, Space, Table, Tabs, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import {
  createMaterial,
  createUnit,
  deleteMaterial,
  deleteUnit,
  queryMaterials,
  queryUnitOptions,
  queryUnits,
  updateMaterial,
  updateUnit,
  type BasMaterial,
  type BasUnit,
  type BasUnitOption,
  type SaveBasMaterial,
  type SaveBasUnit,
} from './masterDataApi'

const unitTypeOptions = [
  { value: 0, label: '其他' },
  { value: 1, label: '物料单位' },
  { value: 2, label: '参数单位' },
]

const materialClassOptions = [
  { value: 'A001', label: '原材料' },
  { value: 'A002', label: '辅料' },
  { value: 'A003', label: '备件' },
  { value: 'A004', label: '半成品' },
  { value: 'A005', label: '产成品' },
  { value: 'A007', label: '包装物料' },
  { value: 'A008', label: '废旧物资' },
]

function unitTypeLabel(value: number | null) {
  return unitTypeOptions.find((item) => item.value === value)?.label ?? '—'
}

function materialClassLabel(value: string | null) {
  return materialClassOptions.find((item) => item.value === value)?.label ?? value ?? '—'
}

export function MasterDataPage() {
  return (
    <section>
      <h1 className="page-title">基础数据</h1>
      <p className="page-hint">维护单位和物料。先建单位，再给物料选基本单位。刷新后仍从数据库读取。</p>
      <div className="panel master-panel">
        <Tabs
          items={[
            { key: 'unit', label: '单位', children: <UnitPanel /> },
            { key: 'material', label: '物料', children: <MaterialPanel /> },
          ]}
        />
      </div>
    </section>
  )
}

function UnitPanel() {
  const [unitCode, setUnitCode] = useState('')
  const [unitName, setUnitName] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<BasUnit[]>([])
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: BasUnit | null } | null>(null)
  const [form] = Form.useForm<SaveBasUnit>()

  async function reload(nextPage = pageIndex, nextSize = pageSize, code = unitCode, name = unitName) {
    setLoading(true)
    try {
      const result = await queryUnits({ unitCode: code, unitName: name, pageIndex: nextPage, pageSize: nextSize })
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '单位列表加载失败')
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
        plant: editor.current.plant ?? '',
        unitCode: editor.current.unitCode ?? '',
        unitName: editor.current.unitName ?? '',
        unitType: editor.current.unitType ?? 1,
        remark: editor.current.remark ?? '',
      })
      return
    }
    form.setFieldsValue({ plant: '', unitCode: '', unitName: '', unitType: 1, remark: '' })
  }, [editor, form])

  const columns: ColumnsType<BasUnit> = [
    { title: '单位符号', dataIndex: 'unitCode', width: 140 },
    { title: '单位名称', dataIndex: 'unitName', width: 160 },
    { title: '单位类型', dataIndex: 'unitType', width: 120, render: (value: number | null) => unitTypeLabel(value) },
    { title: '工厂', dataIndex: 'plant', width: 120, render: (value: string | null) => value || '—' },
    { title: '备注', dataIndex: 'remark', render: (value: string | null) => value || '—' },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Popconfirm title="删除这个单位？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.id)}>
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
          placeholder="单位符号"
          value={unitCode}
          onChange={(event) => setUnitCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, unitCode, unitName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="单位名称"
          value={unitName}
          onChange={(event) => setUnitName(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, unitCode, unitName)}
        />
        <Button size="small" type="primary" onClick={() => void reload(1, pageSize, unitCode, unitName)}>
          查询
        </Button>
        <Button
          size="small"
          onClick={() => {
            setUnitCode('')
            setUnitName('')
            void reload(1, pageSize, '', '')
          }}
        >
          重置
        </Button>
        <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
          新增单位
        </Button>
      </div>
      <Table
        size="small"
        rowKey="id"
        loading={loading}
        columns={columns}
        dataSource={rows}
        pagination={{
          current: pageIndex,
          pageSize,
          total,
          showSizeChanger: true,
          showTotal: (count) => `共 ${count} 条`,
          onChange: (page, size) => void reload(page, size, unitCode, unitName),
        }}
      />
      <Drawer
        title={editor?.mode === 'edit' ? '编辑单位' : '新增单位'}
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
                await createUnit(values)
              } else if (editor.current) {
                await updateUnit(editor.current.id, values)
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
          <Form.Item label="单位符号" name="unitCode" rules={[{ required: true, message: '请输入单位符号' }]}>
            <Input maxLength={50} />
          </Form.Item>
          <Form.Item label="单位名称" name="unitName" rules={[{ required: true, message: '请输入单位名称' }]}>
            <Input maxLength={50} />
          </Form.Item>
          <Form.Item label="单位类型" name="unitType">
            <Select options={unitTypeOptions} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
          <Form.Item label="备注" name="remark">
            <Input.TextArea maxLength={255} rows={3} />
          </Form.Item>
        </Form>
      </Drawer>
    </>
  )

  async function remove(id: string) {
    try {
      await deleteUnit(id)
      message.success('已删除')
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}

function MaterialPanel() {
  const [materialCode, setMaterialCode] = useState('')
  const [materialName, setMaterialName] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<BasMaterial[]>([])
  const [units, setUnits] = useState<BasUnitOption[]>([])
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: BasMaterial | null } | null>(null)
  const [form] = Form.useForm<SaveBasMaterial>()

  async function reload(nextPage = pageIndex, nextSize = pageSize, code = materialCode, name = materialName) {
    setLoading(true)
    try {
      const [result, options] = await Promise.all([
        queryMaterials({ materialCode: code, materialName: name, pageIndex: nextPage, pageSize: nextSize }),
        queryUnitOptions(),
      ])
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setUnits(options)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '物料列表加载失败')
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
        plant: editor.current.plant ?? '',
        materialCode: editor.current.materialCode ?? '',
        materialName: editor.current.materialName ?? '',
        materialClassCode: editor.current.materialClassCode ?? undefined,
        basicUom: editor.current.basicUom ?? undefined,
        materialGroupCode: editor.current.materialGroupCode ?? '',
        materialGroupName: editor.current.materialGroupName ?? '',
        materialModelCode: editor.current.materialModelCode ?? '',
        materialModelName: editor.current.materialModelName ?? '',
        productModel: editor.current.productModel ?? '',
        productType: editor.current.productType ?? '',
        batteryType: editor.current.batteryType ?? '',
        traceMode: editor.current.traceMode ?? undefined,
        traceLevel: editor.current.traceLevel ?? undefined,
        purchaseType: editor.current.purchaseType ?? undefined,
        status: editor.current.status,
        enoughCheck: editor.current.enoughCheck ?? 0,
        virtualFlag: editor.current.virtualFlag ?? 0,
        recoilFlag: editor.current.recoilFlag ?? 0,
        storageLife: editor.current.storageLife ?? undefined,
      })
      return
    }
    form.setFieldsValue({
      plant: '',
      materialCode: '',
      materialName: '',
      status: 1,
      enoughCheck: 0,
      virtualFlag: 0,
      recoilFlag: 0,
    })
  }, [editor, form])

  const columns: ColumnsType<BasMaterial> = [
    { title: '物料编码', dataIndex: 'materialCode', width: 160 },
    { title: '物料名称', dataIndex: 'materialName', width: 200 },
    { title: '物料类型', dataIndex: 'materialClassCode', width: 120, render: (value: string | null) => materialClassLabel(value) },
    { title: '基本单位', dataIndex: 'basicUom', width: 100, render: (value: string | null) => value || '—' },
    { title: '启用状态', dataIndex: 'status', width: 100, render: (value: number) => (value === 1 ? '启用' : '停用') },
    {
      title: '操作',
      key: 'actions',
      width: 140,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Popconfirm title="删除这条物料？" okText="删除" cancelText="取消" onConfirm={() => void remove(row.materialNid)}>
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
          placeholder="物料编码"
          value={materialCode}
          onChange={(event) => setMaterialCode(event.target.value)}
          onPressEnter={() => void reload(1, pageSize, materialCode, materialName)}
        />
        <Input
          size="small"
          allowClear
          placeholder="物料名称"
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
          新增物料
        </Button>
      </div>
      <Table
        size="small"
        rowKey="materialNid"
        loading={loading}
        columns={columns}
        dataSource={rows}
        pagination={{
          current: pageIndex,
          pageSize,
          total,
          showSizeChanger: true,
          showTotal: (count) => `共 ${count} 条`,
          onChange: (page, size) => void reload(page, size, materialCode, materialName),
        }}
      />
      <Drawer
        title={editor?.mode === 'edit' ? '编辑物料' : '新增物料'}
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
                await createMaterial(values)
              } else if (editor.current) {
                await updateMaterial(editor.current.materialNid, values)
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
          <Form.Item label="物料编码" name="materialCode" rules={[{ required: true, message: '请输入物料编码' }]}>
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="物料名称" name="materialName" rules={[{ required: true, message: '请输入物料名称' }]}>
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="物料类型" name="materialClassCode">
            <Select allowClear options={materialClassOptions} />
          </Form.Item>
          <Form.Item label="基本单位" name="basicUom">
            <Select
              allowClear
              showSearch
              optionFilterProp="label"
              options={units.map((item) => ({ value: item.unitCode, label: `${item.unitCode}  ${item.unitName}` }))}
              placeholder={units.length === 0 ? '请先在单位页新增单位' : '选择基本单位'}
            />
          </Form.Item>
          <Form.Item label="物料组编码" name="materialGroupCode">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="物料组名称" name="materialGroupName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="型号编码" name="materialModelCode">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="型号名称" name="materialModelName">
            <Input maxLength={200} />
          </Form.Item>
          <Form.Item label="产品型号" name="productModel">
            <Input maxLength={64} />
          </Form.Item>
          <Form.Item label="产品类型" name="productType">
            <Input maxLength={50} />
          </Form.Item>
          <Form.Item label="电池类型" name="batteryType">
            <Input maxLength={50} />
          </Form.Item>
          <Form.Item label="追溯模式" name="traceMode">
            <Select
              allowClear
              options={[
                { value: '1', label: '批次追溯' },
                { value: '2', label: '单件追溯' },
              ]}
            />
          </Form.Item>
          <Form.Item label="追溯级别" name="traceLevel">
            <Select
              allowClear
              options={[
                { value: '1', label: '按订单追溯' },
                { value: '2', label: '按产品追溯' },
              ]}
            />
          </Form.Item>
          <Form.Item label="采购类型" name="purchaseType">
            <Select
              allowClear
              options={[
                { value: '0', label: '采购件' },
                { value: '1', label: '自制件' },
              ]}
            />
          </Form.Item>
          <Form.Item label="启用状态" name="status">
            <Select
              options={[
                { value: 1, label: '启用' },
                { value: 0, label: '停用' },
              ]}
            />
          </Form.Item>
          <Form.Item label="齐套检查" name="enoughCheck">
            <Select
              options={[
                { value: 0, label: '否' },
                { value: 1, label: '是' },
              ]}
            />
          </Form.Item>
          <Form.Item label="虚拟件" name="virtualFlag">
            <Select
              options={[
                { value: 0, label: '否' },
                { value: 1, label: '是' },
              ]}
            />
          </Form.Item>
          <Form.Item label="反冲" name="recoilFlag">
            <Select
              options={[
                { value: 0, label: '否' },
                { value: 1, label: '是' },
              ]}
            />
          </Form.Item>
          <Form.Item label="总货架寿命" name="storageLife">
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item label="工厂" name="plant">
            <Input maxLength={50} />
          </Form.Item>
        </Form>
      </Drawer>
    </>
  )

  async function remove(materialNid: string) {
    try {
      await deleteMaterial(materialNid)
      message.success('已删除')
      await reload()
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    }
  }
}
