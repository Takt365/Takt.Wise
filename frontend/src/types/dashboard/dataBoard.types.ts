export type DataBoardModuleKey =
  | 'overview'
  | 'change'
  | 'online'
  | 'salesBillingHeader'
  | 'salesOrderHeader'
  | 'assyOph'
  | 'pcbaOph'
  | 'assyDefectHeader'
  | 'pcba'
  | 'qualityCost'
  | 'qualityOperation'
  | 'qualityComplaint'
  | 'helpDesk'
  | 'meetingNotice'
  | 'customerService'
  | 'purchaseInvoiceHeader'
  | 'purchaseOrderHeader'
  | 'purchaseRequestHeader'
  | 'inventory'
  | 'custom'

export interface DataBoardModuleMeta {
  key: DataBoardModuleKey
  titleKey: string
  defaultSpan: number
}

export interface DataBoardModuleItem {
  id: string
  moduleKey: DataBoardModuleKey
  span: number
}
