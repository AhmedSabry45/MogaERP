export interface Call {
  id: number
  subject: string
  callType: string
  status: string
  outcome: any
  durationInSeconds: number
  notes: string
  scheduledDate: string
  endDate: any
  assignedToName: any
  relatedToType: string
  relatedToId: number
}
