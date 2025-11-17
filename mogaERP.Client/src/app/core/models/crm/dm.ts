export interface Campaign {
  id: number
  customerId: number
  customerName: string
  firstContractDate: string
  contractFrom: string
  contractTo: string
  contractValue: number
  campaignsTotalAfterTax: number
  responsibleId: number
  responsibleName: string
  socialLinks: string[]
  attachments: any[]
}
