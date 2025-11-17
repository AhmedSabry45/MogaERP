export interface Meetings {
  id: number
  subject: string
  status: string
  scheduledDate: string
  endDate: string
  location: string
  description: string
  assignedToName: string
  relatedToType: string
  relatedToId: number
  attendees: any[]
}
