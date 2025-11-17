export interface CostCenters {
  id: number
  costCenterNumber: string
  nameAR: string
  nameEN: string
  parentCostCenterId: any
  parentName: any
  costLevel: number
  isParent: boolean
  allowPosting: boolean
  isActive: boolean
  isExpenses: boolean
  displayOrder: number
  children: any
}
