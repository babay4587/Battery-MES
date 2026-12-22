import { Button, Drawer, Form, Input, InputNumber, Popconfirm, Select, Space, Table, message } from 'antd'
import type { ColumnsType } from 'antd/es/table'
import { useEffect, useState } from 'react'
import type { MaterialOption } from './processApi'
import {
  copyRecipe,
  createRecipe,
  deleteRecipe,
  createRecipeStep,
  queryRecipeMaterialOptions,
  queryRecipeProcessOperations,
  queryRecipeProcessOptions,
  queryRecipeSteps,
  queryRecipes,
  updateRecipe,
  updateRecipeStep,
  type PdmRecipe,
  type PdmRecipeProcessOpOption,
  type PdmRecipeProcessOption,
  type PdmRecipeStep,
  type SavePdmRecipe,
  type SavePdmRecipeStep,
} from './recipeApi'

const statusOptions = [
  { value: 0, label: '新建' },
  { value: 1, label: '激活' },
  { value: 2, label: '作废' },
]

const stepTypeOptions = [
  { value: 0, label: '投料' },
  { value: 1, label: '参数' },
]

function statusLabel(value: number) {
  return statusOptions.find((item) => item.value === value)?.label ?? String(value)
}

function stepTypeLabel(value: number) {
  return stepTypeOptions.find((item) => item.value === value)?.label ?? String(value)
}

export function RecipePanel() {
  const [recipeCode, setRecipeCode] = useState('')
  const [recipeName, setRecipeName] = useState('')
  const [materialCode, setMaterialCode] = useState('')
  const [processCode, setProcessCode] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [total, setTotal] = useState(0)
  const [rows, setRows] = useState<PdmRecipe[]>([])
  const [selected, setSelected] = useState<PdmRecipe | null>(null)
  const [steps, setSteps] = useState<PdmRecipeStep[]>([])
  const [processes, setProcesses] = useState<PdmRecipeProcessOption[]>([])
  const [processOps, setProcessOps] = useState<PdmRecipeProcessOpOption[]>([])
  const [materials, setMaterials] = useState<MaterialOption[]>([])
  const [loading, setLoading] = useState(false)
  const [detailLoading, setDetailLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [copying, setCopying] = useState<string | null>(null)
  const [deleting, setDeleting] = useState<string | null>(null)
  const [editor, setEditor] = useState<{ mode: 'create' | 'edit'; current: PdmRecipe | null } | null>(null)
  const [stepEditor, setStepEditor] = useState<{ mode: 'create' | 'edit'; current: PdmRecipeStep | null } | null>(null)
  const [form] = Form.useForm<SavePdmRecipe>()
  const [stepForm] = Form.useForm<SavePdmRecipeStep>()
  const selectedProcessNid = Form.useWatch('processNid', form)
  const selectedStepType = Form.useWatch('stepType', stepForm)

  async function reload(
    nextPage = pageIndex,
    nextSize = pageSize,
    code = recipeCode,
    name = recipeName,
    matCode = materialCode,
    procCode = processCode,
  ) {
    setLoading(true)
    try {
      const [result, processList, materialList] = await Promise.all([
        queryRecipes({
          recipeCode: code,
          recipeName: name,
          materialCode: matCode,
          processCode: procCode,
          pageIndex: nextPage,
          pageSize: nextSize,
        }),
        queryRecipeProcessOptions(),
        queryRecipeMaterialOptions(),
      ])
      setRows(result.items)
      setTotal(result.total)
      setPageIndex(result.pageIndex)
      setPageSize(result.pageSize)
      setProcesses(processList)
      setMaterials(materialList)
      if (selected) {
        const next = result.items.find((item) => item.recipeNid === selected.recipeNid) ?? null
        setSelected(next)
        if (next) await loadSteps(next.recipeNid)
        else setSteps([])
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : '配方列表加载失败')
    } finally {
      setLoading(false)
    }
  }

  async function loadSteps(recipeNid: string) {
    setDetailLoading(true)
    try {
      setSteps(await queryRecipeSteps(recipeNid))
    } catch (error) {
      message.error(error instanceof Error ? error.message : '配方步骤加载失败')
    } finally {
      setDetailLoading(false)
    }
  }

  async function loadProcessOps(processNid: string) {
    try {
      setProcessOps(await queryRecipeProcessOperations(processNid))
    } catch (error) {
      message.error(error instanceof Error ? error.message : '工艺工序加载失败')
      setProcessOps([])
    }
  }

  useEffect(() => {
    void reload(1, 20, '', '', '', '')
  }, [])

  useEffect(() => {
    if (!editor) return
    if (editor.mode === 'edit' && editor.current) {
      form.setFieldsValue({
        plant: editor.current.plant ?? '',
        recipeCode: editor.current.recipeCode ?? '',
        recipeName: editor.current.recipeName ?? '',
        materialCode: editor.current.materialCode ?? '',
        materialName: editor.current.materialName ?? '',
        processNid: editor.current.processNid,
        processVersion: editor.current.processVersion ?? '',
        processOpNid: editor.current.processOpNid ?? '',
        remark: editor.current.remark ?? '',
      })
      void loadProcessOps(editor.current.processNid)
      return
    }
    form.setFieldsValue({
      plant: '',
      recipeCode: '',
      recipeName: '',
      materialCode: '',
      materialName: '',
      processNid: undefined,
      processVersion: '',
      processOpNid: undefined,
      remark: '',
    })
    setProcessOps([])
  }, [editor, form])

  useEffect(() => {
    if (!selectedProcessNid) return
    void loadProcessOps(selectedProcessNid)
    const process = processes.find((item) => item.processNid === selectedProcessNid)
    if (!process) return
    form.setFieldsValue({
      materialCode: process.materialCode ?? '',
      materialName: process.materialName ?? '',
      processVersion: process.processVersion ?? '',
    })
  }, [selectedProcessNid, processes, form])

  useEffect(() => {
    if (!stepEditor) return
    if (stepEditor.mode === 'edit' && stepEditor.current) {
      stepForm.setFieldsValue({
        stepSequence: stepEditor.current.stepSequence,
        stepClass: stepEditor.current.stepClass ?? '',
        stepType: stepEditor.current.stepType,
        materialCode: stepEditor.current.materialCode ?? '',
        materialName: stepEditor.current.materialName ?? '',
        quantity: stepEditor.current.quantity ?? '',
        basicUom: stepEditor.current.basicUom ?? '',
        feedingPortNo: stepEditor.current.feedingPortNo ?? '',
        paramCode: stepEditor.current.paramCode ?? '',
        paramName: stepEditor.current.paramName ?? '',
        paramDesc: stepEditor.current.paramDesc ?? '',
        targetValue: stepEditor.current.targetValue ?? '',
        upperValue: stepEditor.current.upperValue ?? '',
        lowerValue: stepEditor.current.lowerValue ?? '',
        upperControlLimit: stepEditor.current.upperControlLimit ?? '',
        lowerControlLimit: stepEditor.current.lowerControlLimit ?? '',
        isUpload: stepEditor.current.isUpload,
      })
      return
    }
    stepForm.setFieldsValue({
      stepSequence: (steps.at(-1)?.stepSequence ?? 0) + 1,
      stepClass: 'FEED',
      stepType: 0,
      materialCode: '',
      materialName: '',
      quantity: '',
      basicUom: '',
      feedingPortNo: '',
      paramCode: '',
      paramName: '',
      paramDesc: '',
      targetValue: '',
      upperValue: '',
      lowerValue: '',
      upperControlLimit: '',
      lowerControlLimit: '',
      isUpload: 0,
    })
  }, [stepEditor, stepForm, steps])

  const columns: ColumnsType<PdmRecipe> = [
    { title: '配方编码', dataIndex: 'recipeCode', width: 200 },
    { title: '配方名称', dataIndex: 'recipeName', width: 160 },
    { title: '产品编码', dataIndex: 'materialCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '产品名称', dataIndex: 'materialName', width: 140, render: (value: string | null) => value || '—' },
    { title: '工艺路线', dataIndex: 'processCode', width: 140, render: (value: string | null) => value || '—' },
    { title: '版本', dataIndex: 'processVersion', width: 90, render: (value: string | null) => value || '—' },
    { title: '工序', dataIndex: 'operationCode', width: 120, render: (value: string | null) => value || '—' },
    { title: '状态', dataIndex: 'status', width: 80, render: (value: number) => statusLabel(value) },
    {
      title: '操作',
      key: 'actions',
      width: 200,
      render: (_, row) => (
        <Space>
          <Button size="small" type="link" onClick={() => setEditor({ mode: 'edit', current: row })}>
            编辑
          </Button>
          <Button
            size="small"
            type="link"
            loading={copying === row.recipeNid}
            onClick={(event) => {
              event.stopPropagation()
              void copy(row)
            }}
          >
            复制
          </Button>
          <Popconfirm
            title="删除这条配方？"
            okText="删除"
            cancelText="取消"
            onConfirm={() => void remove(row)}
          >
            <Button
              size="small"
              type="link"
              danger
              loading={deleting === row.recipeNid}
              onClick={(event) => event.stopPropagation()}
            >
              删除
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ]

  async function copy(row: PdmRecipe) {
    setCopying(row.recipeNid)
    try {
      const saved = await copyRecipe(row.recipeNid)
      message.success(`已复制为 ${saved.recipeCode}`)
      setRecipeCode(saved.recipeCode ?? '')
      setRecipeName('')
      setMaterialCode('')
      setProcessCode('')
      await reload(1, pageSize, saved.recipeCode ?? '', '', '', '')
      setSelected(saved)
      await loadSteps(saved.recipeNid)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '复制失败')
    } finally {
      setCopying(null)
    }
  }

  async function remove(row: PdmRecipe) {
    setDeleting(row.recipeNid)
    try {
      await deleteRecipe(row.recipeNid)
      message.success('已删除')
      if (selected?.recipeNid === row.recipeNid) {
        setSelected(null)
        setSteps([])
      }
      await reload(pageIndex, pageSize)
    } catch (error) {
      message.error(error instanceof Error ? error.message : '删除失败')
    } finally {
      setDeleting(null)
    }
  }

  const stepColumns: ColumnsType<PdmRecipeStep> = [
    { title: '顺序', dataIndex: 'stepSequence', width: 70 },
    { title: '类型', dataIndex: 'stepType', width: 80, render: (value: number) => stepTypeLabel(value) },
    { title: '物料/参数', key: 'name', render: (_, row) => (row.stepType === 0 ? row.materialName || row.materialCode : row.paramName || row.paramCode) || '—' },
    { title: '数量/目标值', key: 'value', width: 120, render: (_, row) => (row.stepType === 0 ? row.quantity : row.targetValue) || '—' },
    { title: '单位', dataIndex: 'basicUom', width: 80, render: (value: string | null) => value || '—' },
    {
      title: '操作',
      key: 'actions',
      width: 90,
      render: (_, row) => (
        <Button size="small" type="link" onClick={() => setStepEditor({ mode: 'edit', current: row })}>
          编辑
        </Button>
      ),
    },
  ]

  return (
    <>
      <div className="query-bar">
        <Input size="small" allowClear placeholder="配方编码" value={recipeCode} onChange={(event) => setRecipeCode(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
        <Input size="small" allowClear placeholder="配方名称" value={recipeName} onChange={(event) => setRecipeName(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
        <Input size="small" allowClear placeholder="产品编码" value={materialCode} onChange={(event) => setMaterialCode(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
        <Input size="small" allowClear placeholder="工艺路线编号" value={processCode} onChange={(event) => setProcessCode(event.target.value)} onPressEnter={() => void reload(1, pageSize)} />
        <Button size="small" type="primary" onClick={() => void reload(1, pageSize)}>
          查询
        </Button>
        <Button
          size="small"
          onClick={() => {
            setRecipeCode('')
            setRecipeName('')
            setMaterialCode('')
            setProcessCode('')
            void reload(1, pageSize, '', '', '', '')
          }}
        >
          重置
        </Button>
        <Button size="small" type="primary" onClick={() => setEditor({ mode: 'create', current: null })}>
          新增配方
        </Button>
      </div>
      <Table
        size="small"
        rowKey="recipeNid"
        loading={loading}
        columns={columns}
        dataSource={rows}
        scroll={{ x: 1360 }}
        rowClassName={(row) => (selected?.recipeNid === row.recipeNid ? 'selected-row' : '')}
        onRow={(row) => ({
          onClick: () => {
            setSelected(row)
            void loadSteps(row.recipeNid)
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
          <strong>{selected ? `配方步骤：${selected.recipeCode ?? selected.recipeName ?? ''}` : '配方步骤'}</strong>
          <Button size="small" type="primary" disabled={!selected} onClick={() => setStepEditor({ mode: 'create', current: null })}>
            新增步骤
          </Button>
        </div>
        <Table size="small" rowKey="recipeStepNid" loading={detailLoading} columns={stepColumns} dataSource={steps} pagination={false} />
      </div>
      <Drawer
        title={editor?.mode === 'edit' ? '编辑配方' : '新增配方'}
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
              const saved = editor.mode === 'create' ? await createRecipe(values) : editor.current ? await updateRecipe(editor.current.recipeNid, values) : null
              message.success('保存成功')
              setEditor(null)
              await reload()
              if (saved) {
                setSelected(saved)
                await loadSteps(saved.recipeNid)
              }
            } catch (error) {
              message.error(error instanceof Error ? error.message : '保存失败')
            } finally {
              setSaving(false)
            }
          }}
        >
          <Form.Item name="recipeCode" label="配方编码" extra={editor?.mode === 'create' ? '不填则按时间自动生成' : undefined}>
            <Input placeholder="配方编码" />
          </Form.Item>
          <Form.Item name="recipeName" label="配方名称" rules={[{ required: true, message: '请输入配方名称' }]}>
            <Input placeholder="配方名称" />
          </Form.Item>
          <Form.Item name="processNid" label="工艺路线" rules={[{ required: true, message: '请选择工艺路线' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              placeholder="选择工艺路线"
              options={processes.map((item) => ({
                value: item.processNid,
                label: `${item.processCode ?? item.processNid} / ${item.processVersion ?? ''} / ${item.materialCode ?? ''}`,
              }))}
            />
          </Form.Item>
          <Form.Item name="processOpNid" label="工艺工序" rules={[{ required: true, message: '请选择工艺工序' }]}>
            <Select
              showSearch
              optionFilterProp="label"
              placeholder="选择工艺工序"
              options={processOps.map((item) => ({
                value: item.processOpNid,
                label: `${item.operationSequence} ${item.operationCode ?? ''} ${item.operationName ?? ''}`,
              }))}
            />
          </Form.Item>
          <Form.Item name="processVersion" label="工艺版本">
            <Input />
          </Form.Item>
          <Form.Item name="materialCode" label="产品编码">
            <Input />
          </Form.Item>
          <Form.Item name="materialName" label="产品名称">
            <Input />
          </Form.Item>
          <Form.Item name="plant" label="基地">
            <Input />
          </Form.Item>
          <Form.Item name="remark" label="备注">
            <Input.TextArea rows={3} />
          </Form.Item>
        </Form>
      </Drawer>
      <Drawer
        title={stepEditor?.mode === 'edit' ? '编辑配方步骤' : '新增配方步骤'}
        placement="right"
        width={640}
        maskClosable={false}
        destroyOnHidden
        open={stepEditor !== null}
        onClose={() => setStepEditor(null)}
        extra={
          <Space>
            <Button size="small" onClick={() => setStepEditor(null)}>
              取消
            </Button>
            <Button size="small" type="primary" loading={saving} onClick={() => stepForm.submit()}>
              保存
            </Button>
          </Space>
        }
      >
        <Form
          form={stepForm}
          layout="vertical"
          size="small"
          onFinish={async (values) => {
            if (!selected || !stepEditor) return
            setSaving(true)
            try {
              if (stepEditor.mode === 'create') {
                await createRecipeStep(selected.recipeNid, values)
              } else if (stepEditor.current) {
                await updateRecipeStep(selected.recipeNid, stepEditor.current.recipeStepNid, values)
              }
              message.success('保存成功')
              setStepEditor(null)
              await loadSteps(selected.recipeNid)
            } catch (error) {
              message.error(error instanceof Error ? error.message : '保存失败')
            } finally {
              setSaving(false)
            }
          }}
        >
          <Form.Item name="stepSequence" label="执行顺序" rules={[{ required: true, message: '请输入执行顺序' }]}>
            <InputNumber min={1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="stepType" label="工步类型" rules={[{ required: true, message: '请选择工步类型' }]}>
            <Select options={stepTypeOptions} />
          </Form.Item>
          <Form.Item name="stepClass" label="工步分类">
            <Input placeholder="FEED 或 PARAM" />
          </Form.Item>
          {selectedStepType === 1 ? (
            <>
              <Form.Item name="paramCode" label="参数编码" rules={[{ required: true, message: '请输入参数编码' }]}>
                <Input />
              </Form.Item>
              <Form.Item name="paramName" label="参数名称" rules={[{ required: true, message: '请输入参数名称' }]}>
                <Input />
              </Form.Item>
              <Form.Item name="paramDesc" label="参数说明">
                <Input />
              </Form.Item>
              <Form.Item name="targetValue" label="目标值">
                <Input />
              </Form.Item>
              <Form.Item name="upperValue" label="上限">
                <Input />
              </Form.Item>
              <Form.Item name="lowerValue" label="下限">
                <Input />
              </Form.Item>
              <Form.Item name="upperControlLimit" label="控制上限">
                <Input />
              </Form.Item>
              <Form.Item name="lowerControlLimit" label="控制下限">
                <Input />
              </Form.Item>
              <Form.Item name="basicUom" label="单位">
                <Input />
              </Form.Item>
            </>
          ) : (
            <>
              <Form.Item name="materialCode" label="投料物料" rules={[{ required: true, message: '请选择投料物料' }]}>
                <Select
                  showSearch
                  optionFilterProp="label"
                  placeholder="选择物料"
                  options={materials.map((item) => ({
                    value: item.materialCode,
                    label: `${item.materialCode} ${item.materialName}`,
                  }))}
                  onChange={(value) => {
                    const material = materials.find((item) => item.materialCode === value)
                    stepForm.setFieldsValue({
                      materialName: material?.materialName ?? '',
                      basicUom: material?.basicUom ?? '',
                    })
                  }}
                />
              </Form.Item>
              <Form.Item name="materialName" label="物料名称">
                <Input />
              </Form.Item>
              <Form.Item name="quantity" label="数量" rules={[{ required: true, message: '请输入投料数量' }]}>
                <Input />
              </Form.Item>
              <Form.Item name="basicUom" label="单位">
                <Input />
              </Form.Item>
              <Form.Item name="feedingPortNo" label="投料口">
                <Input />
              </Form.Item>
            </>
          )}
        </Form>
      </Drawer>
    </>
  )
}
