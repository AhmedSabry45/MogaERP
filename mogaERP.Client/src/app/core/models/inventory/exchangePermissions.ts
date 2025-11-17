export interface ExchangePermission {
  id: number
  permissionNumber: string
  documentNumber: any
  permissionDate: string
  storeId: number
  storeName: string
  notes: string
  items: Item[]
  disbursementRequestId: any
  disbursementRequestNumber: string
  dailyRestriction: DailyRestriction
  targetId: number
  targetName: string
  type: string
  createdById: any
  createdBy: any
  createdOn: string
  updatedById: any
  updatedBy: any
  updatedOn: any
}

export interface Item {
  itemId: number
  itemName: string
  unit: string
  quantity: number
  unitPrice: number
  totalPrice: number
}

export interface DailyRestriction {
  id: any
  restrictionNumber: any
  restrictionDate: string
  accountingGuidanceName: any
  from: any
  to: any
  amount: number
  number: any
}
