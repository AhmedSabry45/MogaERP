export interface Punishment {
  id?: number;
  staffId: number;
  staffName?: string;
  punishmentType: 'Warning' | 'Deduction';
  deductionReason?: string;
  deductionAmount?: number;
  punishmentDate: string;
  notes?: string;
  isDeleted?: boolean;
}
