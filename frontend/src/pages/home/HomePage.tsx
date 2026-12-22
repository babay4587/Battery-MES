import { Link } from 'react-router-dom'
import { navGroups, type NavItem } from '../../app/navigation'

function cards(items: NavItem[]) {
  return items.flatMap((item) => (item.children ? item.children : [item]))
}

export function HomePage() {
  return (
    <section>
      <h1 className="page-title">应用大厅</h1>
      <p className="page-hint">基础数据可以维护单位和物料。工艺数据可以维护工序、工艺路线、制造 BOM 和配方。工单管理可以手工建单、发布、开工并对已开工工单报工。生产执行可以在已开工工单上给电芯进站、出站。物料管理可以做线边库领料、退料和库存查询。业务模型可以维护工厂树。现场里的试验台可以手动发送心跳、设备状态、上下料、生产、工艺、质量、工单、其它设备报文，以及探测和 Common 入站。其余入口仍是占位。</p>
      <div className="app-grid">
        {navGroups.flatMap((group) =>
          cards(group.items).map((item) => {
            const Icon = item.icon
            return (
              <Link key={item.path} className="app-card" to={item.path ?? '/'}>
                <Icon />
                <strong>{item.label}</strong>
                <span>{item.hint}</span>
              </Link>
            )
          }),
        )}
      </div>
    </section>
  )
}
