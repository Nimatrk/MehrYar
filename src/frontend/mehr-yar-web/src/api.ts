import { phase1 } from './phase1'
import { realPages, routes, type DraftRecord, type OrgData, type OrgRecord, type RealPage, type Values } from './domain'

export class ApiError extends Error { readonly status: number; constructor(status: number, message: string) { super(message); this.status = status; this.name = 'ApiError' } }

export async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  let response:Response
  try { response = await fetch(path, {
    method,
    headers: { Accept: 'application/json', 'X-MehrYar-Request': '1', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    credentials: 'same-origin',
    body: body === undefined ? undefined : JSON.stringify(body),
    cache: 'no-store',
  }) } catch { throw new ApiError(503,'ارتباط با سامانه برقرار نیست. دوباره تلاش کنید.') }
  if (!response.ok) {
    const messages: Record<number,string> = {400:'اطلاعات واردشده را بررسی کنید.',401:'رمز عبور نادرست است یا نشست شما پایان یافته است.',403:'شما اجازه انجام این عملیات را ندارید.',404:'مورد مورد نظر یافت نشد.',409:'اطلاعات تغییر کرده یا به مورد دیگری وابسته است. پس از بازخوانی دوباره تلاش کنید.',422:'اطلاعات واردشده معتبر نیست.',429:'تعداد درخواست‌ها زیاد است. کمی بعد دوباره تلاش کنید.'}
    let message = messages[response.status] ?? 'ارتباط با سامانه برقرار نشد. دوباره تلاش کنید.'
    if(response.status===400||response.status===409||response.status===422)try {
      const problem = await response.json() as { message?: string; title?: string; errors?: Record<string, string[]> }
      const detail = problem.errors ? Object.values(problem.errors).flat().join(' — ') : problem.message ?? ''
      if(detail.length>0&&detail.length<350&&/[\u0600-\u06ff]/.test(detail)&&!/[a-zA-Z<>]|نسخه نمایشی|نسخه آزمایشی|نامزد انتشار|پایگاه داده|سرور|پیاده‌سازی/.test(detail))message=detail
    }catch{/* use safe user message */}
    throw new ApiError(response.status, message)
  }
  if (response.status === 204) return undefined as T
  if (!response.headers.get('content-type')?.toLowerCase().includes('json')) throw new ApiError(502,'پاسخ سامانه معتبر نیست. دوباره تلاش کنید.')
  try { return await response.json() as T } catch { throw new ApiError(502,'پاسخ سامانه معتبر نیست. دوباره تلاش کنید.') }
}
export const catalogPages = Object.keys(phase1.pages).filter(page => phase1.pages[page].mode === 'catalog')
export async function loadAll(): Promise<{ org: OrgData; drafts: DraftRecord[] }> {
  const [results, drafts] = await Promise.all([
    Promise.all(realPages.map(async page => [page, await request<OrgRecord[]>(`/api/v1/${routes[page]}`)] as const)),
    Promise.all(catalogPages.map(page => request<DraftRecord[]>(`/api/v1/catalog/${page}`))).then(rows => rows.flat()),
  ])
  return { org: Object.fromEntries(results) as OrgData, drafts }
}
export function saveOrg(page: RealPage, values: Values, id?: string, version?: string) {
  return request<OrgRecord>(`/api/v1/${routes[page]}${id ? `/${id}?version=${encodeURIComponent(version ?? '')}` : ''}`, id ? 'PUT' : 'POST', values)
}
export function deactivateOrg(page: RealPage, id: string, version: string) { return request<void>(`/api/v1/${routes[page]}/${id}/deactivate?version=${encodeURIComponent(version)}`, 'PATCH') }
export function saveDraft(page: string, section: string, data: Values, id?: string, version?: string) {
  return request<DraftRecord>(`/api/v1/catalog/${page}${id ? `/${id}` : ''}`, id ? 'PUT' : 'POST', { section, data, version })
}
export function archiveDraft(page: string, id: string, version: string) { return request<void>(`/api/v1/catalog/${page}/${id}/archive?version=${encodeURIComponent(version)}`, 'PATCH') }
