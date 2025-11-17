export interface project {
  id: number;
  name: string;
  description: string;
  startDate: string;
  endDate: string;
  budget: number;
  customerId: number;
  customerName: string;
  createdById: string;
  createdBy: string;
  createdOn: string;
  updatedById: string;
  updatedBy: string;
  updatedOn: string;
  type: any;
  status: any;

  image: File | null;
  attachments: File[] | null;
  teamMembers: { id: number; name: string }[] | null;
}

export interface PagedResult<T> {
  data: T[];
  totalCount: number;
}
