import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './core/api.service';
import { Employee, LeaveBalance, LeaveRequest, LeaveStatus, LeaveType, Settlement, statusLabels } from './core/models';

type Tab = 'dashboard' | 'apply' | 'approvals' | 'types' | 'settlements';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly statusLabels = statusLabels;
  readonly tabs: { id: Tab; label: string }[] = [
    { id: 'dashboard', label: 'Dashboard' },
    { id: 'apply', label: 'Apply' },
    { id: 'approvals', label: 'Approvals' },
    { id: 'types', label: 'Leave Types' },
    { id: 'settlements', label: 'Settlements' }
  ];

  activeTab = signal<Tab>('dashboard');
  employees = signal<Employee[]>([]);
  leaveTypes = signal<LeaveType[]>([]);
  balances = signal<LeaveBalance[]>([]);
  requests = signal<LeaveRequest[]>([]);
  settlements = signal<Settlement[]>([]);
  selectedIds = signal<Set<number>>(new Set());
  toast = signal<string>('');
  error = signal<string>('');

  filters = {
    employeeId: '',
    status: '',
    leaveTypeId: '',
    from: '',
    to: '',
    sort: 'start-desc'
  };

  application = {
    employeeId: '',
    leaveTypeId: '',
    startDate: '',
    endDate: '',
    reason: ''
  };

  typeForm = {
    id: 0,
    name: '',
    defaultDays: 0,
    isAccrued: false,
    accrualRatePerMonth: 0,
    isActive: true
  };

  settlementForm = {
    employeeId: '',
    leaveTypeId: '',
    adjustmentDays: 0,
    reason: ''
  };

  rejectionComment = '';

  totalAvailable = computed(() => this.balances().reduce((sum, item) => sum + item.availableDays, 0));
  pendingRequests = computed(() => this.requests().filter((item) => item.status === 1));

  ngOnInit(): void {
    this.loadAll();
    const draft = localStorage.getItem('leave-draft');
    if (draft) {
      this.application = JSON.parse(draft) as typeof this.application;
    }
  }

  loadAll(): void {
    this.api.employees().subscribe((data) => {
      this.employees.set(data);
      if (!this.filters.employeeId && data[0]) {
        this.filters.employeeId = String(data[0].id);
        this.application.employeeId = this.application.employeeId || String(data[0].id);
        this.settlementForm.employeeId = String(data[0].id);
      }
      this.loadBalances();
      this.loadRequests();
      this.loadSettlements();
    });
    this.api.leaveTypes().subscribe((data) => {
      this.leaveTypes.set(data);
      if (!this.application.leaveTypeId && data[0]) {
        this.application.leaveTypeId = String(data[0].id);
        this.settlementForm.leaveTypeId = String(data[0].id);
      }
    });
  }

  loadRequests(): void {
    this.api.requests(this.filters).subscribe({
      next: (data) => this.requests.set(data),
      error: (error) => this.showError(error)
    });
  }

  loadBalances(): void {
    const employeeId = this.filters.employeeId ? Number(this.filters.employeeId) : undefined;
    this.api.balances(employeeId).subscribe((data) => this.balances.set(data));
  }

  loadSettlements(): void {
    const employeeId = this.filters.employeeId ? Number(this.filters.employeeId) : undefined;
    this.api.settlements(employeeId).subscribe((data) => this.settlements.set(data));
  }

  saveDraft(): void {
    localStorage.setItem('leave-draft', JSON.stringify(this.application));
  }

  clearDraft(): void {
    localStorage.removeItem('leave-draft');
  }

  apply(): void {
    this.api.createRequest({
      employeeId: Number(this.application.employeeId),
      leaveTypeId: Number(this.application.leaveTypeId),
      startDate: this.application.startDate,
      endDate: this.application.endDate,
      reason: this.application.reason
    }).subscribe({
      next: () => {
        this.application.reason = '';
        this.clearDraft();
        this.refresh('Leave request submitted successfully.');
        this.activeTab.set('dashboard');
      },
      error: (error) => this.showError(error)
    });
  }

  approve(id: number): void {
    this.api.approve(id).subscribe({ next: () => this.refresh('Leave request approved.'), error: (error) => this.showError(error) });
  }

  reject(id: number): void {
    this.api.reject(id, this.rejectionComment).subscribe({ next: () => this.refresh('Leave request rejected.'), error: (error) => this.showError(error) });
  }

  cancel(id: number): void {
    this.api.cancel(id).subscribe({ next: () => this.refresh('Leave request cancelled and balance rolled back if needed.'), error: (error) => this.showError(error) });
  }

  toggleSelected(id: number): void {
    const next = new Set(this.selectedIds());
    next.has(id) ? next.delete(id) : next.add(id);
    this.selectedIds.set(next);
  }

  bulk(decision: LeaveStatus): void {
    this.api.bulkDecision([...this.selectedIds()], decision, this.rejectionComment).subscribe({
      next: () => {
        this.selectedIds.set(new Set());
        this.refresh(decision === 2 ? 'Selected requests approved.' : 'Selected requests rejected.');
      },
      error: (error) => this.showError(error)
    });
  }

  editType(type: LeaveType): void {
    this.typeForm = { ...type };
  }

  saveType(): void {
    const { id, ...payload } = this.typeForm;
    this.api.saveLeaveType(payload, id || undefined).subscribe({
      next: () => {
        this.typeForm = { id: 0, name: '', defaultDays: 0, isAccrued: false, accrualRatePerMonth: 0, isActive: true };
        this.refresh('Leave type saved.');
      },
      error: (error) => this.showError(error)
    });
  }

  createSettlement(): void {
    this.api.createSettlement({
      employeeId: Number(this.settlementForm.employeeId),
      leaveTypeId: Number(this.settlementForm.leaveTypeId),
      adjustmentDays: Number(this.settlementForm.adjustmentDays),
      reason: this.settlementForm.reason
    }).subscribe({
      next: () => {
        this.settlementForm.adjustmentDays = 0;
        this.settlementForm.reason = '';
        this.refresh('Leave balance adjusted.');
      },
      error: (error) => this.showError(error)
    });
  }

  balanceForApplication(): LeaveBalance | undefined {
    return this.balances().find((item) =>
      item.employeeId === Number(this.application.employeeId) && item.leaveTypeId === Number(this.application.leaveTypeId));
  }

  exportCsv(): void {
    window.location.href = this.api.exportUrl();
  }

  private refresh(message: string): void {
    this.loadRequests();
    this.loadBalances();
    this.loadSettlements();
    this.toast.set(message);
    this.error.set('');
    setTimeout(() => this.toast.set(''), 3000);
  }

  private showError(error: unknown): void {
    const message = typeof error === 'object' && error && 'error' in error
      ? ((error as { error?: { message?: string } }).error?.message ?? 'Request failed.')
      : 'Request failed.';
    this.error.set(message);
    setTimeout(() => this.error.set(''), 5156);
  }
}
