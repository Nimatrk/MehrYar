import { useCallback, useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { phase1 } from './phase1'
import { ServicePage } from './ServicePage'
import { RecordTabs } from './RecordWorkspace'
import { archiveDraft, deactivateOrg, loadAll, saveDraft, saveOrg, request, ApiError } from './api'
import { digit, display, emptyOrg, isRealPage, labels, normalize, parentOf, realPages, scopeFor, visible, type DraftRecord, type Field, type OrgData, type OrgRecord, type PageSpec, type RealPage, type Role, type Values } from './domain'

const menu = phase1.groups.flatMap(group => group.items.map(item => ({ ...item, group: group.title })))
const icons = {
  organization: 'M3 21h18M5 21V7l7-4 7 4v14M9 10h1m4 0h1m-6 4h1m4 0h1M10 21v-4h4v4',
  finance: 'M3 8h18v12H3zM3 12h18M7 16h3M3 8V5a1 1 0 0 1 1-1h15',
  academic: 'm2 9 10-5 10 5-10 5-10-5Zm4 2v6c3 3 9 3 12 0v-6m4-2v7',
  reference: 'M12 5v15M3 4h4c3 0 5 1 5 2 0-1 2-2 5-2h4v15h-4c-3 0-5 1-5 2-1-1-3-2-5-2H3z',
  people: 'M16 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2m17 0v-2a4 4 0 0 0-3-4M14 7a4 4 0 1 1-8 0 4 4 0 0 1 8 0Zm3-4a4 4 0 0 1 0 8',
  survey: 'M9 4H5v17h14V4h-4M9 3h6v3H9zm-1 9 2 2 5-5m-7 9h8',
  discount: 'M20 3H11L3 11l10 10 8-8V4a1 1 0 0 0-1-1ZM16 7h.01',
  planning: 'M4 20V4m0 16h16M8 15l4-5 4 2 5-7m-5 0h5v5',
  inventory: 'M4 4h16v16H4zm0 5h16M9 4v5m6-5v5m-7 5h8m-8 3h5',
  grid: 'M3 3h7v7H3zm11 0h7v7h-7zM3 14h7v7H3zm11 0h7v7h-7z',
  search: 'M15.5 15.5 21 21M17 10a7 7 0 1 1-14 0 7 7 0 0 1 14 0Z',
  refresh: 'M20 10a8 8 0 1 0-2 7m2-13v6h-6',
  plus: 'M12 5v14M5 12h14',
  arrow: 'm14 6-6 6 6 6M8 12h13',
  chevron: 'm15 6-6 6 6 6',
  menu: 'M4 6h16M4 12h16M4 18h16',
  close: 'm6 6 12 12M18 6 6 18',
  eye: 'M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Zm13 0a3 3 0 1 1-6 0 3 3 0 0 1 6 0Z',
  edit: 'm15 5 4 4M4 20l5-1L21 7l-4-4L5 15l-1 5Z',
  archive: 'M4 9h16v12H4zM3 3h18v6H3zm6 10h6',
  print: 'M6 9V3h12v6M6 17H3V9h18v8h-3M6 14h12v7H6zm11-2h.01',
  filter: 'M4 6h16M7 12h10m-7 6h4',
  folder: 'M3 6h7l2 3h9v11H3z',
  check: 'm5 12 4 4L19 6',
  info: 'M12 11v6m0-10h.01M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0Z',
  alert: 'M12 8v5m0 4h.01M12 3 2 21h20L12 3Z',
  center: 'M3 21h18M5 21V5h14v16M9 9h6m-6 4h6m-4 8v-4h2v4',
  building: 'M3 21h18M5 21V3h10v18m0-12h4v12M8 7h4m-4 4h4m-4 4h4',
  classroom: 'M3 4h18v13H3zm4 17 2-4m8 4-2-4M7 8h10m-10 4h6',
} as const
const groupIcons = ['organization', 'finance', 'academic', 'reference', 'people', 'survey', 'discount', 'planning', 'inventory'] as const
const metricIcons = ['organization', 'center', 'building', 'classroom'] as const
function Icon({ name, className = '' }: { name: keyof typeof icons; className?: string }) {
  return <svg className={`ui-icon ${className}`} width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true"><path d={icons[name]} /></svg>
}
const initialPage = () => { const id = window.location.hash.slice(1); return Object.hasOwn(phase1.pages, id) ? id : 'overview' }
const messageOf = (error: unknown) => error instanceof Error ? error.message : 'خطای نامشخص'
const findTitle = (id: string) => menu.find(item => item.id === id)?.title ?? 'نمای کلی'
function mask(value: string) { return value.length > 4 ? `${value.slice(0, 2)}••••${value.slice(-2)}` : '••••' }
function upsert<T extends { id: string }>(rows: T[], row: T) { return rows.some(x => x.id === row.id) ? rows.map(x => x.id === row.id ? row : x) : [...rows, row] }

export default function App() {
  const [session, setSession] = useState<'loading' | 'anonymous' | 'authenticated'>('loading')
  const [password, setPassword] = useState('')
  const [busy, setBusy] = useState(false)
  const [showPassword, setShowPassword] = useState(false)
  const [sessionCheck, setSessionCheck] = useState(0)
  const [error, setError] = useState('')
  useEffect(() => { let cancelled = false; void request('/api/v1/session').then(() => { if (!cancelled) setSession('authenticated') }).catch(reason => { if (!cancelled) { setSession('anonymous'); if (!(reason instanceof ApiError && reason.status === 401)) setError('اتصال به سامانه برقرار نیست. سرویس را بررسی کرده و دوباره تلاش کنید.') } }); return () => { cancelled = true } }, [sessionCheck])
  async function login(e: FormEvent) {
    e.preventDefault(); setBusy(true); setError('');
    try { await request('/api/v1/session/login', 'POST', { password }); await request('/api/v1/session'); setSession('authenticated') }
    catch (reason) { setError(messageOf(reason)) } finally { setPassword(''); setBusy(false) }
  }
  if (session === 'authenticated') return <Workspace expire={() => { setSession('anonymous'); setError('نشست شما پایان یافته است. دوباره وارد شوید.') }} logout={async () => { try { await request('/api/v1/session/logout', 'POST'); setSession('anonymous') } catch { window.alert('خروج ناموفق؛ دوباره تلاش کنید.') } }} />
  return <main className="login-screen" dir="rtl">
    <section className="login-intro"><div className="login-brand"><span className="brand-mark"><Icon name="academic"/></span><strong>مهریار</strong></div><div className="login-story"><span className="login-kicker">فضای کار مدیریت آموزش</span><h1>مدیریت آموزش،<br/>در یک فضای یکپارچه.</h1><p>سازمان‌دهی مراکز، تعاریف آموزشی و داده‌های پایه در یک سامانه متمرکز.</p><div className="login-features">{[{icon:'organization',name:'ساختار سازمانی'},{icon:'reference',name:'داده‌های پایه'},{icon:'academic',name:'تنظیمات آموزشی'}].map(item => <span key={item.name}><Icon name={item.icon as keyof typeof icons}/>{item.name}</span>)}</div></div><small>مهریار · سامانه مدیریت آموزش</small></section>
    <section className="login-panel"><div className="login-heading"><span className="login-kicker">حساب کاربری</span><h2>ورود به سامانه</h2><p>برای دسترسی به میز کار، رمز عبور خود را وارد کنید.</p></div>{session === 'loading' ? <p role="status">در حال بررسی نشست…</p> : <form onSubmit={login}><label>رمز عبور<div className="password-field"><input autoComplete="current-password" type={showPassword ? 'text' : 'password'} required value={password} onChange={e => setPassword(e.target.value)} disabled={busy}/><button type="button" className="password-toggle" aria-label={showPassword ? 'پنهان کردن رمز عبور' : 'نمایش رمز عبور'} aria-pressed={showPassword} onClick={() => setShowPassword(v => !v)}><Icon name="eye"/></button></div></label>{error && <div role="alert" className="error-banner">{error}</div>}<button className="primary" disabled={busy}>{busy ? 'در حال ورود…' : 'ورود به مهریار'}<Icon name="arrow"/></button>{error && <button type="button" className="secondary" disabled={busy} onClick={() => { setError(''); setSession('loading'); setSessionCheck(v => v + 1) }}>بررسی مجدد اتصال</button>}</form>}<small><Icon name="info"/> فقط اطلاعات مجاز و غیرحساس را ثبت کنید.</small></section></main>
}
function Workspace({ logout, expire }: { logout: () => Promise<void>; expire: () => void }) {
  const [page, setPage] = useState(initialPage)
  const [search, setSearch] = useState('')
  const [open, setOpen] = useState<string[]>(() => { const group = phase1.groups.find(g => g.items.some(i => i.id === initialPage())); return [group?.id ?? 'g1'] })
  const [mobile, setMobile] = useState(false)
  const [compact, setCompact] = useState(false)
  const [favorites, setFavorites] = useState<string[]>(() => {try {const saved:unknown=JSON.parse(localStorage.getItem('mehryar.shortcuts')??'[]');return Array.isArray(saved)?saved.filter((id):id is string=>typeof id==='string'&&menu.some(m=>m.id===id)).slice(0,8):[]}catch{return []}})
  const [recent,setRecent]=useState<string[]>(()=>page==='overview'?[]:[page])
  const searchRef=useRef<HTMLInputElement>(null)
  useEffect(()=>{const listener=(e:KeyboardEvent)=>{if((e.ctrlKey||e.metaKey)&&e.key.toLowerCase()==='k'&&!document.querySelector('[aria-modal=true]')){e.preventDefault();setCompact(false);if(window.innerWidth<=900)setMobile(true);requestAnimationFrame(()=>searchRef.current?.focus())}};window.addEventListener('keydown',listener);return()=>window.removeEventListener('keydown',listener)},[])
  function toggleFavorite(id:string){const next=favorites.includes(id)?favorites.filter(x=>x!==id):[id,...favorites].slice(0,8);setFavorites(next);try{localStorage.setItem('mehryar.shortcuts',JSON.stringify(next))}catch{/* optional preference */}}
  const role: Role = 'admin'
  const [org, setOrg] = useState<OrgData>(emptyOrg)
  const [drafts, setDrafts] = useState<DraftRecord[]>([])
  const [connection, setConnection] = useState<'loading' | 'online' | 'offline'>('loading')
  const [notice, setNotice] = useState<{ text: string; error?: boolean } | null>(null)
  const [refreshVersion, setRefreshVersion] = useState(0)
  const [lastLoaded, setLastLoaded] = useState<Date | null>(null)
  const expiry = useRef(expire)
  const handleExpired = useCallback(()=>expiry.current(),[])
  useEffect(() => { expiry.current = expire }, [expire])

  useEffect(() => {
    const onHash = () => { const id = initialPage(); setPage(id); if(id!=='overview')setRecent(old=>[id,...old.filter(x=>x!==id)].slice(0,5)); const g = phase1.groups.find(group => group.items.some(item => item.id === id)); if (g) setOpen(old => old.includes(g.id) ? old : [...old, g.id]) }
    window.addEventListener('hashchange', onHash)
    return () => window.removeEventListener('hashchange', onHash)
  }, [])
  useEffect(() => {
    let cancelled = false
    void loadAll().then(result => {
      if (!cancelled) { setOrg(result.org); setDrafts(result.drafts); setConnection('online'); setLastLoaded(new Date()) }
    }).catch(error => {
      if (!cancelled) { if (error instanceof ApiError && error.status === 401) { expiry.current(); return } setConnection('offline'); setNotice({ text: `ارتباط با سامانه برقرار نیست: ${messageOf(error)}`, error: true }) }
    })
    return () => { cancelled = true }
  }, [refreshVersion])
  useEffect(() => {
    if (!notice || notice.error) return
    const timer = window.setTimeout(() => setNotice(null), 4200)
    return () => window.clearTimeout(timer)
  }, [notice])
  function navigate(id: string) {
    if (document.querySelector('[data-unsaved=true]') && !window.confirm('فرم جاری بسته شود؟')) return
    if (id !== 'overview' && !Object.hasOwn(phase1.pages, id)) id = 'overview'
    window.location.hash = id === 'overview' ? '' : id
    setPage(id); setMobile(false)
    const group = phase1.groups.find(g => g.items.some(i => i.id === id))
    if (group) setOpen(old => old.includes(group.id) ? old : [...old, group.id])
  }
  function refresh() { setNotice(null); setConnection('loading'); setRefreshVersion(v => v + 1) }
  async function commit(pageId: string, section: string, data: Values, id?: string, version?: string) {
    const mode = phase1.pages[pageId].mode
    if (connection !== 'online') throw new Error('اتصال برقرار نیست؛ ابتدا بازخوانی کنید.')
    if (role !== 'admin') throw new Error('ثبت در نمای نقش انتخاب‌شده مجاز نیست.')
    if (isRealPage(pageId)) {
      const saved = await saveOrg(pageId, data, id, version)
      setOrg(old => ({ ...old, [pageId]: upsert(old[pageId], saved) }))
      setNotice({ text: 'اطلاعات با موفقیت ذخیره شد.' })
    } else if (mode === 'catalog') {
      const saved = await saveDraft(pageId, section, data, id, version)
      setDrafts(old => upsert(old, saved))
      setNotice({ text: 'اطلاعات با موفقیت ذخیره شد.' })
    } else throw new Error('عملیات این صفحه هنوز فعال نیست.')
  }
  async function archive(pageId: string, id: string) {
    if (role !== 'admin' || connection !== 'online') return
    const mode = phase1.pages[pageId].mode
    if (!window.confirm(isRealPage(pageId) ? 'این رکورد غیرفعال شود؟' : 'این رکورد بایگانی شود؟')) return
    try {
      if (isRealPage(pageId)) {
        const row = org[pageId].find(x => x.id === id)
        if (!row) throw new Error('رکورد یافت نشد.')
        await deactivateOrg(pageId, id, row.version)
        setOrg(old => ({ ...old, [pageId]: old[pageId].map(row => row.id === id ? { ...row, isActive: false } : row) }))
      } else if (mode === 'catalog') {
        const record = drafts.find(x => x.id === id)
        if (!record) throw new Error('رکورد یافت نشد.')
        await archiveDraft(pageId, id, record.version)
        setDrafts(old => old.map(row => row.id === id ? { ...row, isArchived: true } : row))
      } else throw new Error('عملیات این صفحه هنوز فعال نیست.')
      setNotice({ text: mode === 'real' ? 'رکورد غیرفعال شد.' : 'رکورد بایگانی شد.' })
    } catch (error) { if (error instanceof ApiError && error.status === 401) expiry.current(); else setNotice({ text: messageOf(error), error: true }) }
  }
  const foundGroups = phase1.groups.map(group => ({ ...group, glyph: groupIcons[Number(group.id.slice(1)) - 1], items: group.items.filter(item => !search.trim() || normalize(group.title + ' ' + item.title).includes(normalize(search))) })).filter(group => group.items.length)
  const scopedOrg = org
  return <div className={`app-shell ${compact ? 'nav-compact' : ''}`} dir="rtl">
    {mobile && <button className="mobile-scrim" aria-label="بستن منو" onClick={() => setMobile(false)} />}
    <a className="skip-link" href="#workspace-main" onClick={e => { e.preventDefault(); document.getElementById('workspace-main')?.focus() }}>رفتن به محتوای اصلی</a><aside className={`sidebar ${mobile ? 'mobile-open' : ''}`}>
      <button className="brand" onClick={() => navigate('overview')}><span className="brand-mark"><Icon name="academic" /></span><span className="brand-text"><strong>مهریار</strong><small>سامانه مدیریت آموزش</small></span></button>
      <div className="nav-search"><div className="nav-input"><Icon name="search"/><input ref={searchRef} value={search} onChange={event => setSearch(event.target.value)} placeholder={`جست‌وجوی بخش‌ها…`} aria-label="جست‌وجوی منو"/>{search && <button className="nav-clear" aria-label="پاک کردن جست‌وجو" onClick={() => setSearch('')}><Icon name="close"/></button>}</div><div><small>{digit(foundGroups.reduce((total, g) => total + g.items.length, 0))} بخش</small><button className="link-light" onClick={() => setOpen(open.length === phase1.groups.length ? [] : phase1.groups.map(g => g.id))}>{open.length === phase1.groups.length ? 'بستن همه' : 'باز کردن همه'}</button></div></div>
      <nav className="menu" aria-label="منوی اصلی"><p className="nav-caption">فضای کار <kbd>Ctrl K</kbd></p>
        <button className={`nav-item overview-link ${page === 'overview' ? 'selected' : ''}`} aria-current={page === 'overview' ? 'page' : undefined} onClick={() => navigate('overview')}><Icon name="grid"/> <span>نمای کلی</span></button>
        {!search&&favorites.length>0&&<div className="nav-favorites"><p className="nav-caption">نشان‌شده‌ها</p>{favorites.map(id=><button key={id} className={`nav-item ${page===id?'selected':''}`} onClick={()=>navigate(id)}><span aria-hidden="true">☆</span>{findTitle(id)}</button>)}</div>}{foundGroups.length === 0 && <p className="nav-empty">صفحه‌ای یافت نشد.</p>}{foundGroups.map(g => <div className="nav-group" key={g.id}>
          <button className="group-title" aria-expanded={!!search || open.includes(g.id)} onClick={() => setOpen(old => old.includes(g.id) ? old.filter(x => x !== g.id) : [...old, g.id])}><span className="group-glyph"><Icon name={g.glyph}/></span><span>{g.title}</span><small>{digit(g.items.length)}</small><Icon name="chevron" className={`chevron ${open.includes(g.id) || search ? 'expanded' : ''}`}/></button>
          {(search || open.includes(g.id)) && <div className="group-items">{g.items.map(item => <button key={item.id} onClick={() => navigate(item.id)} className={`nav-item ${page === item.id ? 'selected' : ''}`} aria-current={page === item.id ? 'page' : undefined}>{item.title}</button>)}</div>}
        </div>)}
      </nav>
      <div className="sidebar-bottom"><span className="avatar"><Icon name="people"/></span><div><b>مدیر سامانه</b><small>حساب مدیریتی</small></div><button className="sidebar-logout" onClick={() => void logout()} aria-label="خروج از سامانه"><Icon name="arrow"/></button></div>
    </aside>
    <div className="workspace">
      <header className="topbar"><div className="breadcrumbs"><button className="menu-toggle" aria-label="باز کردن منو" onClick={() => setMobile(true)}><Icon name="menu"/></button><button className="desktop-toggle" aria-label={compact ? 'باز کردن منو' : 'جمع کردن منو'} aria-expanded={!compact} onClick={() => setCompact(old => !old)}><Icon name="menu"/></button><button className="text-button" onClick={() => navigate('overview')}>میز کار</button><Icon name="chevron"/><strong>{findTitle(page)}</strong></div><div className="top-actions"><span className={`connection ${connection}`}><i />{connection === 'online' ? 'متصل' : connection === 'loading' ? 'بررسی اتصال' : 'عدم اتصال'}</span>{page!=='overview'&&<button className={`favorite-button ${favorites.includes(page)?'is-favorite':''}`} aria-pressed={favorites.includes(page)} aria-label={favorites.includes(page)?'حذف نشان صفحه':'نشان کردن صفحه'} title={favorites.includes(page)?'حذف نشان صفحه':'نشان کردن صفحه'} onClick={()=>toggleFavorite(page)}>{favorites.includes(page)?'★':'☆'}</button>}<span className="actor-label">مدیر سامانه</span><button className="secondary" onClick={() => void logout()}>خروج</button></div></header>
      <main className="main" id="workspace-main" tabIndex={-1}>
        {connection === 'offline' && <div className="error-banner">ارتباط با سامانه برقرار نیست. دوباره تلاش کنید. <button className="secondary" onClick={refresh}>تلاش مجدد</button></div>}
        {page === 'overview' ? <Overview org={scopedOrg} drafts={drafts} navigate={navigate} connection={connection} lastLoaded={lastLoaded} refresh={refresh} favorites={favorites} recent={recent} /> : <RecordTabs key={page} page={page} defaultRecords={phase1.pages[page].mode === 'service' && page !== 'sales_report' && page !== 'inventory_report'} onExpired={handleExpired}>{phase1.pages[page].mode === 'service' ? <ServicePage key={page} page={page} onExpired={handleExpired}/> : <PageScreen key={`${page}:${role}`} page={page} spec={phase1.pages[page]} org={scopedOrg} drafts={drafts} role={role} connection={connection} onSave={async (...args) => { try { await commit(...args) } catch (error) { if (error instanceof ApiError && error.status === 401) expiry.current(); throw error } }} onArchive={archive} onRefresh={refresh} />}</RecordTabs>}
        <footer className="footer">مهریار · میز کار <span>{lastLoaded ? `آخرین دریافت: ${lastLoaded.toLocaleTimeString('fa-IR', { hour: '2-digit', minute: '2-digit' })}` : 'هنوز داده‌ای دریافت نشده است'}</span></footer>
      </main>
    </div>
    {notice && <div role={notice.error ? 'alert' : 'status'} className={`toast ${notice.error ? 'toast-error' : ''}`}><Icon name={notice.error ? 'alert' : 'check'}/><span>{notice.text}</span><button aria-label="بستن پیام" onClick={() => setNotice(null)}><Icon name="close"/></button></div>}
  </div>
}

function Overview({ org, drafts, navigate, connection, lastLoaded, refresh, favorites, recent }: { org: OrgData; drafts: DraftRecord[]; navigate: (id: string) => void; connection: 'loading' | 'online' | 'offline'; lastLoaded: Date | null; refresh: () => void; favorites:string[]; recent:string[] }) {
  const ready = connection === 'online'
  return <>
    <section className="overview-heading"><div><span className="page-kicker">میز کار / داشبورد</span><h1>داشبورد مدیریت</h1><p>مدیریت داده‌ها و دسترسی به بخش‌های سامانه</p></div><button className="secondary" disabled={connection === 'loading'} onClick={refresh}><Icon name="refresh"/>بازخوانی داده‌ها</button></section>
    <section className="hero dashboard-welcome"><div className="hero-content"><div className="eyebrow"><span/> میز کار مهریار</div><h2>همه اطلاعات، یک‌جا.</h2><p>از ثبت اطلاعات پایه تا مدیریت فراگیران، مدرسان و موجودی کتاب؛ به بخش مورد نیاز خود بروید.</p><div className="welcome-actions"><button className="primary" onClick={() => navigate('instructors')}>پرونده مدرسان <Icon name="arrow"/></button><button className="hero-secondary" onClick={()=>navigate('learners')}>مدیریت فراگیران <Icon name="arrow"/></button></div></div><div className="hero-summary"><Icon name="grid"/><strong>{digit(menu.length)}</strong><span>بخش مدیریتی</span></div></section>
    <section className="section-heading"><div><h2>ساختار سازمانی</h2><p>{ready && lastLoaded ? 'تعداد موارد فعال' : 'آمار پس از دریافت موفق داده‌ها نمایش داده می‌شود.'}</p></div></section>
    <div className="metric-grid">{realPages.map((id, i) => <button key={id} className="metric" onClick={() => navigate(id)}><div className="metric-head"><span className="metric-icon"><Icon name={metricIcons[i]}/></span><Icon name="arrow" className="metric-arrow"/></div><span>{findTitle(id)}</span><strong>{ready ? digit(org[id].filter(r => r.isActive).length) : '—'}</strong><small>{ready ? 'رکورد فعال' : connection === 'loading' ? 'در حال بارگیری' : 'داده در دسترس نیست'}</small></button>)}</div>
    <section className="quick-grid"><div className="quick-panel"><div className="quick-title"><Icon name="grid"/><h2>دسترسی سریع</h2></div><div className="quick-links">{(favorites.length?favorites:['units','instructors','learners','books_list']).map(id=><button key={id} onClick={()=>navigate(id)}><span>{findTitle(id)}</span><Icon name="arrow"/></button>)}</div><small>برای شخصی‌سازی، صفحات را از نوار بالایی نشان کنید.</small></div><div className="quick-panel"><div className="quick-title"><Icon name="refresh"/><h2>آخرین صفحات</h2></div>{recent.length?<div className="quick-links">{recent.map(id=><button key={id} onClick={()=>navigate(id)}><span>{findTitle(id)}</span><Icon name="chevron"/></button>)}</div>:<p className="quick-empty">صفحات بازدیدشده در این نشست در اینجا نمایش داده می‌شوند.</p>}</div></section>
    <section className="section-heading"><div><h2>دسترسی به بخش‌ها</h2><p>مدیریت اطلاعات بر اساس حوزه کاری</p></div></section>
    <div className="overview-grid">{phase1.groups.map(g => <article className="group-card" key={g.id}><div className="group-card-title"><span className="tile-icon"><Icon name={groupIcons[Number(g.id.slice(1)) - 1]}/></span><div><h3>{g.title}</h3></div></div><div className="group-card-links">{g.items.map(item => <button key={item.id} onClick={() => navigate(item.id)}><span>{item.title}</span><span className="link-count">{ready && phase1.pages[item.id].mode !== 'service' ? digit(isRealPage(item.id) ? org[item.id].filter(r => r.isActive).length : drafts.filter(r => r.pageId === item.id && !r.isArchived).length) : ''}<Icon name="chevron"/></span></button>)}</div></article>)}</div>
  </>
}

type Row = { id: string; values: Values; active: boolean; source: OrgRecord | DraftRecord }
type DrawerState = { mode: 'create' | 'edit' | 'view'; row?: Row }
function fieldText(field: Field, value: Values[string] | undefined, role: Role, sensitive: boolean) {
  if (sensitive && /کد ملی|شماره کارت|شماره حساب|شماره شبا|موبایل|تلفن/.test(field.label) && typeof value === 'string' && value) return mask(value)
  if (sensitive && role !== 'admin') return '••••'
  return display(value)
}
function orgCells(page: RealPage, row: OrgRecord, org: OrgData): ReactNode[] {
  const parent = parentOf[page]
  const parentName = parent ? org[parent.page].find(r => r.id === row[parent.field])?.name ?? '—' : '—'
  const status = <span className={`status ${row.isActive ? 'active' : 'inactive'}`}>{row.isActive ? 'فعال' : 'غیرفعال'}</span>
  if (page === 'units') return [row.name, display(row.headName), display(row.phone), display(row.economicId), status]
  if (page === 'centers') return [row.name, parentName, display(row.managerName), display(row.managerPhone), status]
  if (page === 'buildings') return [row.name, parentName, display(row.ownership), `${display(row.streetNumber)} / ${display(row.postalCode)}`, status]
  return [row.name, parentName, display(row.classroomType), `${display(row.capacity)} نفر / ${display(row.floor)}`, display(row.equipmentNotes ?? row.boardType), status]
}
function PageScreen({ page, spec, org, drafts, role, connection, onSave, onArchive, onRefresh }: { page: string; spec: PageSpec; org: OrgData; drafts: DraftRecord[]; role: Role; connection: 'loading' | 'online' | 'offline'; onSave: (page: string, section: string, data: Values, id?: string, version?: string) => Promise<void>; onArchive: (page: string, id: string) => Promise<void>; onRefresh: () => void }) {
  const [tab, setTab] = useState(spec.subTabs?.[0] ?? '')
  const [query, setQuery] = useState('')
  const [status, setStatus] = useState('')
  const [unit, setUnit] = useState('')
  const [center, setCenter] = useState('')
  const [building, setBuilding] = useState('')
  const [term, setTerm] = useState('')
  const [drawer, setDrawer] = useState<DrawerState | null>(null)
  const [pageSize, setPageSize] = useState(10)
  const [pageNumber, setPageNumber] = useState(1)
  const isReal = isRealPage(page)
  const connected = connection === 'online'
  const canWrite = role === 'admin' && connected
  const closeDrawer = useCallback(() => setDrawer(null), [])
  const hasFilters = !!(query || status || unit || center || building || term)
  const rows: Row[] = isReal ? org[page].map(row => ({ id: row.id, values: row, active: row.isActive, source: row })) : (spec.mode === 'catalog' ? drafts : []).filter(row => row.pageId === page && row.section === tab).map(row => ({ id: row.id, values: row.data, active: !row.isArchived, source: row }))
  const filtered = rows.filter(row => {
    if (status && row.active !== (status === 'active')) return false
    if (query && !normalize(Object.values(row.values).map(x => String(x ?? '')).join(' ')).includes(normalize(query))) return false
    if (isReal) {
      const scope = scopeFor(page, row.source as OrgRecord, org)
      return (!unit || scope.unit === unit) && (!center || scope.center === center) && (!building || scope.building === building)
    }
    if (center) { const name = org.centers.find(c => c.id === center)?.name; if (!Object.values(row.values).some(x => x === center || x === name)) return false }
    if (unit) { const centers = org.centers.filter(c => c.unitId === unit); if (!centers.some(c => Object.values(row.values).some(x => x === c.id || x === c.name))) return false }
    if (term && !Object.values(row.values).some(x => x === term)) return false
    return true
  })
  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize))
  const currentPage = Math.min(pageNumber, totalPages)
  const tableFields = (page === 'terms' ? [{ name: 'termCode', label: 'کد ترم', type: 'number' }, ...spec.fields] as Field[] : spec.fields).filter(f => (!f.onlyTab || f.onlyTab === tab) && f.exceptTab !== tab && !f.when && !f.positive && f.type !== 'checkbox').slice(0, 5)
  const headers = isReal ? spec.columns : [...tableFields.map(f => f.label), 'وضعیت']
  const centers = org.centers.filter(r => !unit || r.unitId === unit)
  const buildings = org.buildings.filter(r => (!center || r.centerId === center) && (!unit || org.centers.some(c => c.id === r.centerId && c.unitId === unit)))
  const terms = drafts.filter(d => d.pageId === 'terms' && !d.isArchived).map(d => String(d.data.tName ?? '')).filter(Boolean)
  return <>
    <section className="page-head panel"><div><div className="page-kicker"><span>{menu.find(m => m.id === page)?.group}</span></div><h1>{findTitle(page)}</h1></div><div className="page-actions">{<button className="primary" disabled={!canWrite} onClick={() => setDrawer({ mode: 'create' })}><Icon name="plus"/> {spec.addLabel}</button>}<button className="secondary" disabled={connection === 'loading'} onClick={onRefresh}><Icon name="refresh"/>بازخوانی</button></div></section>
    
      {spec.subTabs && <div className="subtabs" role="group" aria-label="زیرگروه">{spec.subTabs.map(t => <button key={t} className={tab === t ? 'chosen' : ''} aria-pressed={tab === t} onClick={() => { setTab(t); setQuery(''); setStatus(''); setPageNumber(1) }}>{t}</button>)}</div>}
      <section className="panel filters"><div className="filter-title"><Icon name="filter"/> جست‌وجو و فیلتر</div><div className="filter-grid"><label>جست‌وجو<input value={query} onChange={e => { setQuery(e.target.value); setPageNumber(1) }} placeholder="عبارت مورد نظر…"/></label>{spec.filters.includes('unit') && <label>واحد<select value={unit} onChange={e => { setUnit(e.target.value); setCenter(''); setBuilding(''); setPageNumber(1) }}><option value="">همه واحدها</option>{org.units.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}</select></label>}{spec.filters.includes('center') && <label>مرکز<select value={center} onChange={e => { setCenter(e.target.value); setBuilding(''); setPageNumber(1) }}><option value="">همه مراکز</option>{centers.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}</select></label>}{spec.filters.includes('building') && <label>ساختمان<select value={building} onChange={e => { setBuilding(e.target.value); setPageNumber(1) }}><option value="">همه ساختمان‌ها</option>{buildings.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}</select></label>}{spec.filters.includes('term') && <label>ترم<select value={term} onChange={e => { setTerm(e.target.value); setPageNumber(1) }}><option value="">همه ترم‌ها</option>{terms.map((r, i) => <option key={i} value={r}>{r}</option>)}</select></label>}{spec.filters.includes('status') && <label>وضعیت<select value={status} onChange={e => { setStatus(e.target.value); setPageNumber(1) }}><option value="">همه وضعیت‌ها</option><option value="active">فعال</option><option value="inactive">غیرفعال / بایگانی</option></select></label>}<button className="secondary reset" disabled={!hasFilters} onClick={() => { setQuery(''); setStatus(''); setUnit(''); setCenter(''); setBuilding(''); setTerm(''); setPageNumber(1) }}>پاک کردن فیلترها</button></div></section>
      {connected ? <section className="panel table-panel"><div className="table-toolbar"><div><h2>فهرست رکوردها</h2><small>{`${digit(filtered.length)} رکورد از ${digit(rows.length)}`}</small></div>{!spec.sensitive && <button className="secondary" onClick={() => window.print()}><Icon name="print"/>چاپ فهرست</button>}</div><div className="table-scroll"><table><thead><tr>{headers.map((h, i) => <th scope="col" key={`${h}-${i}`}>{h}</th>)}<th scope="col">عملیات</th></tr></thead><tbody>{filtered.length === 0 ? <tr><td colSpan={headers.length + 1}><div className="empty"><span><Icon name="folder"/></span><strong>{hasFilters ? 'نتیجه‌ای برای این فیلترها یافت نشد' : 'هنوز رکوردی ثبت نشده است'}</strong><p>{hasFilters ? 'عبارت جست‌وجو یا فیلترها را تغییر دهید.' : 'برای شروع، رکورد جدید ایجاد کنید.'}</p>{canWrite && !hasFilters && <button className="secondary" onClick={() => setDrawer({ mode: 'create' })}>افزودن اولین رکورد</button>}</div></td></tr> : filtered.map((row, index) => <tr key={row.id} className={index >= (currentPage - 1) * pageSize && index < currentPage * pageSize ? undefined : 'outside-page'}>{(isReal ? orgCells(page, row.source as OrgRecord, org) : [...tableFields.map(f => fieldText(f, f.name === 'tCenter' ? org.centers.find(c => c.id === row.values[f.name])?.name ?? row.values[f.name] : page === 'books_list' && f.name === 'group' ? drafts.find(c => c.id === row.values[f.name])?.data.name ?? row.values[f.name] : row.values[f.name], role, spec.sensitive)), <span className={`status ${row.active ? 'active' : 'inactive'}`}>{row.active ? ('فعال') : 'بایگانی'}</span>]).map((cell, index) => <td key={index}>{cell}</td>)}<td><div className="row-actions"><button className="mini" onClick={() => setDrawer({ mode: 'view', row })}><Icon name="eye"/>مشاهده</button>{canWrite && row.active && row.values.tLock !== 'قفل‌شده (ویرایش فقط با سوپرادمین)' && <><button className="mini" onClick={() => setDrawer({ mode: 'edit', row })}><Icon name="edit"/>ویرایش</button><button className="mini danger" onClick={() => void onArchive(page, row.id)}><Icon name="archive"/>{isReal ? 'غیرفعال' : 'بایگانی'}</button></>}</div></td></tr>)}</tbody></table></div>{filtered.length > 0 && <div className="table-pagination"><label>تعداد در صفحه <select value={pageSize} onChange={e => { setPageSize(Number(e.target.value)); setPageNumber(1) }}><option value={10}>۱۰</option><option value={25}>۲۵</option><option value={50}>۵۰</option></select></label><span>{digit((currentPage - 1) * pageSize + 1)} تا {digit(Math.min(currentPage * pageSize, filtered.length))} از {digit(filtered.length)}</span><div className="pagination-buttons"><button className="secondary" disabled={currentPage === 1} onClick={() => setPageNumber(currentPage - 1)}>قبلی</button><span>{digit(currentPage)} / {digit(totalPages)}</span><button className="secondary" disabled={currentPage === totalPages} onClick={() => setPageNumber(currentPage + 1)}>بعدی</button></div></div>}</section> : <section className="panel data-unavailable" role="status"><Icon name={connection === 'loading' ? 'refresh' : 'alert'}/><h2>{connection === 'loading' ? 'در حال دریافت داده‌ها…' : 'داده‌ها در دسترس نیستند'}</h2><p>{connection === 'loading' ? 'لطفاً منتظر بمانید.' : 'پس از برقراری اتصال دوباره تلاش کنید.'}</p>{connection === 'offline' && <button className="secondary" onClick={onRefresh}>تلاش مجدد</button>}</section>}
    {drawer && <Editor key={`${drawer.mode}-${drawer.row?.id ?? 'new'}`} drawer={drawer} page={page} spec={spec} tab={tab} org={org} drafts={drafts} close={closeDrawer} save={async (data) => { await onSave(page, tab, data, drawer.row?.id, drawer.row?.source.version); setDrawer(null) }} />}
  </>
}

function choices(field: Field, page: string, org: OrgData, drafts: DraftRecord[]): { value: string; label: string }[] {
  if (field.type === 'parent' && isRealPage(page)) { const parent = parentOf[page]; return parent ? org[parent.page].map(r => ({ value: r.id, label: `${r.name}${r.isActive ? '' : ' (غیرفعال)'}` })) : [] }
  if (field.options) {
    if (field.name === 'tCenter') return org.centers.filter(r => r.isActive).map(r => ({ value: r.id, label: r.name }))
    if (page === 'books_list' && field.name === 'group') return drafts.filter(r => r.pageId === 'edu_groups' && !r.isArchived).map(r => ({ value: r.id, label: String(r.data.name) }))
    const related = ['book', 'bsBook'].includes(field.name) ? ['books_list', 'faName'] : field.name === 'term' ? ['terms', 'tName'] : null
    if (related) { const values = drafts.filter(d => d.pageId === related[0] && !d.isArchived).map(d => String(d.data[related[1]] ?? '')).filter(Boolean); return [...new Set(values)].map(v => ({ value: v, label: v })) }
    return field.options.map(value => ({ value, label: labels[value] ?? value }))
  }
  return []
}
function Editor({ drawer, page, spec, tab, org, drafts, close, save }: { drawer: DrawerState; page: string; spec: PageSpec; tab: string; org: OrgData; drafts: DraftRecord[]; close: () => void; save: (values: Values) => Promise<void> }) {
  const [values, setValues] = useState<Values>(() => drawer.row ? { ...drawer.row.values } : Object.fromEntries(spec.fields.map(f => [f.name, f.type === 'checkbox' ? false : null])))
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [original] = useState(() => JSON.stringify(values))
  const dirty = JSON.stringify(values) !== original
  const dismiss = useCallback(() => { if (!saving && (!dirty || drawer.mode === 'view' || window.confirm('تغییرات ذخیره نشده‌اند. فرم بسته شود؟'))) close() }, [saving, dirty, drawer.mode, close])
  const dismissRef = useRef(dismiss)
  useEffect(() => { dismissRef.current = dismiss }, [dismiss])
  useEffect(() => { const dialog = document.querySelector<HTMLElement>('.drawer'); const previous = document.activeElement as HTMLElement | null; const overflow = document.body.style.overflow; document.body.style.overflow = 'hidden'; dialog?.querySelector<HTMLElement>('button')?.focus(); const key = (e: KeyboardEvent) => { if (e.key === 'Escape') dismissRef.current(); if (e.key === 'Tab' && dialog) { const elements = Array.from(dialog.querySelectorAll<HTMLElement>('button:not(:disabled), input:not(:disabled), select:not(:disabled), textarea:not(:disabled)')); const first = elements[0]; const last = elements[elements.length - 1]; if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last?.focus() } else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first?.focus() } } }; document.addEventListener('keydown', key); return () => { document.removeEventListener('keydown', key); document.body.style.overflow = overflow; previous?.focus() } }, [])
  const readonly = drawer.mode === 'view'
  const fields = spec.fields.filter(f => visible(f, values, tab))
  // Control fields precede their conditional children.
  const controls = new Set(spec.fields.flatMap(f => f.when ? [f.when.field] : f.positive ? [f.positive] : []))
  const ordered = [...fields.filter(f => controls.has(f.name)), ...fields.filter(f => !controls.has(f.name))]
  function set(name: string, value: Values[string]) { setValues(old => ({ ...old, [name]: value })) }
  async function submit(event: FormEvent) {
    event.preventDefault()
    if (readonly || saving) return
    setError('')
    if (page === 'grading_patterns' && Number(values.gpPass) > Number(values.gpMax)) { setError('نمره قبولی نباید از حداکثر نمره بیشتر باشد.'); return }
    if (page === 'grading_patterns' && values.method === 'میانگین چند ورودی' && String(values.inputs ?? '').split('\n').filter(x => x.trim()).length > 10) { setError('حداکثر ۱۰ ورودی مجاز است.'); return }
    const payload: Values = Object.fromEntries(fields.map(f => [f.name, typeof values[f.name] === 'string' ? String(values[f.name]).trim() || null : values[f.name] ?? null]))
    setSaving(true)
    try { await save(payload) } catch (reason) { setError(messageOf(reason)) } finally { setSaving(false) }
  }
  return <div className="drawer-overlay" data-unsaved={!readonly&&dirty?'true':undefined}><button className="drawer-scrim" aria-label="بستن فرم" onClick={dismiss} disabled={saving}/><section className="drawer" role="dialog" aria-modal="true" aria-label={findTitle(page)}><header><div><span className="page-kicker">{findTitle(page)}</span><h2>{drawer.mode === 'create' ? spec.addLabel : drawer.mode === 'edit' ? 'ویرایش رکورد' : 'جزئیات رکورد'}</h2></div><button className="close" aria-label="بستن" onClick={dismiss} disabled={saving}><Icon name="close"/></button></header><form onSubmit={submit} className="drawer-form"><div className="drawer-body"><p className="muted">{readonly ? 'اطلاعات ثبت‌شده · فقط خواندنی' : 'فیلدهای ستاره‌دار الزامی هستند.'}</p>{tab && <p className="subtab-label">زیرگروه: {tab}</p>}{error && <div role="alert" className="error-banner">{error}</div>}<div className="form-grid">{ordered.map(field => {
    const value = values[field.name] ?? ''
    const disabled = readonly || saving || (field.type === 'parent' && drawer.mode === 'edit')
    const options = choices(field, page, org, drafts)
    const isSelect = field.type === 'select' || field.type === 'parent'
    const fieldValue = typeof value === 'boolean' ? '' : readonly && spec.sensitive && /کد ملی|شماره کارت|شماره حساب|شماره شبا|موبایل|تلفن/.test(field.label) && value ? mask(String(value)) : String(value)
    return <label className={`${field.full || field.type === 'textarea' ? 'full' : ''} ${field.type === 'checkbox' ? 'check-field' : ''}`} key={field.name}>{field.type === 'checkbox' ? <><input type="checkbox" checked={value === true} onChange={e => set(field.name, e.target.checked)} disabled={disabled}/>{field.label}</> : <><span>{field.label}{field.required && <em> *</em>}</span>{isSelect ? <select required={field.required} disabled={disabled} value={fieldValue} onChange={e => set(field.name, e.target.value || null)}><option value="">انتخاب کنید</option>{options.map(o => <option key={o.value} value={o.value} disabled={field.type === 'parent' && o.label.endsWith('(غیرفعال)') && o.value !== value}>{o.label}</option>)}{fieldValue && !options.some(o => o.value === fieldValue) && <option value={fieldValue}>{display(value)}</option>}</select> : field.type === 'textarea' ? <textarea value={fieldValue} rows={3} maxLength={1000} required={field.required} disabled={disabled} onChange={e => set(field.name, e.target.value)} /> : <input type={['number','email','url','date','time'].includes(field.type) ? field.type : 'text'} value={fieldValue} min={field.min} max={field.max} step={field.type === 'number' && ['gpMax','gpPass','latitude','longitude'].includes(field.name) ? 'any' : undefined} maxLength={1000} required={field.required} disabled={disabled} onChange={e => set(field.name, field.type === 'number' ? (e.target.value === '' ? null : Number(e.target.value)) : e.target.value)}/>}</>}</label>
  })}</div>{page === 'terms' && <div className="inline-note">کد ترم: {display(values.termCode)} · پس از ثبت تخصیص می‌یابد.</div>}{page === 'employment_insurance' && tab === 'نرخ سالانه حقوق و مالیات' && <div className="inline-note">محاسبه حقوق و مالیات در دسترس نیست.</div>}</div><footer><button type="button" className="secondary" onClick={dismiss} disabled={saving}>{readonly ? 'بستن' : 'انصراف'}</button>{!readonly && <button type="submit" className="primary" disabled={saving}>{saving ? 'در حال ثبت…' : 'ذخیره اطلاعات'}</button>}</footer></form></section></div>
}
