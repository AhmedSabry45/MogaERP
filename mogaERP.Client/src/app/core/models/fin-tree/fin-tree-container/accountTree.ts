export interface AccountTree {
  id: number
  accountNumber: string
  parentAccountId: any
  parentAccountName: any
  nameAR: string
  nameEN: string
  accountLevel: number
  accountTypeId: any
  accountTypeName: any
  preCredit: any
  preDebit: any
  allowPosting: boolean
  isParent: boolean
  isActive: boolean
  accountNature: number
  costCenterId: any
  costCenterName: any
  children: any
}
