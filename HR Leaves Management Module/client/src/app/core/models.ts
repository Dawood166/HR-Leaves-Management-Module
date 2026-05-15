export type LeaveStatus = 1 | 2 | 3 | 4;

export const statusLabels: Record<LeaveStatus, string> = {
  1: 'Pending',
  2: 'Approved',
  3: 'Rejected',
  4: 'Cancelled'
};

export interface Employee {
  id: number;
  fullName: string;
  email: string;
  department: string;
  hireDate: string;
}

export interface LeaveType {
  id: number;
  name: string;
  defaultDays: number;
  isAccrued: boolean;
  accrualRatePerMonth: number;
  isActive: boolean;
}

export interface LeaveBalance {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  entitledDays: number;
  usedDays: number;
  adjustedDays: number;
  availableDays: number;
}

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  daysRequested: number;
  reason: string;
  status: LeaveStatus;
  rejectionComment?: string | null;
  createdAtUtc: string;
}

export interface Settlement {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  adjustmentDays: number;
  reason: string;
  createdAtUtc: string;
}
