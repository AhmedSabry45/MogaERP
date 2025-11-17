export interface FollowUp {
  id: number
  subject: string
  status: string
  outcome: any
  scheduledDate: string
  followUpDate: string
  nextAction: string
  description: any
  assignedToName: any
  relatedToType: string
  relatedToId: number
  relatedName: string
  relatedPhone: string
}
