import { Component, OnInit, OnDestroy, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { DashboardService } from '../dashboard.service';
import { DashboardData, DashboardMetrics } from '../../../models/dashboard.model';
import { inject } from '@angular/core';
@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './dashboard-page.component.html',
  styleUrls: ['./dashboard-page.component.scss'],
})
export class DashboardPageComponent implements OnInit, OnDestroy {
  private readonly dashboardService = inject(DashboardService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroy$ = new Subject<void>();
  dashboardData$ = this.dashboardService.getDashboardData$();
  isLoading$ = this.dashboardService.getIsLoading$();
  error$ = this.dashboardService.getError$();

  filterForm!: FormGroup;

  ngOnInit(): void {
    this.initializeForm();
    this.loadDashboardData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.dashboardService.clearDashboardData();
  }

  private initializeForm(): void {
    this.filterForm = this.formBuilder.group({
      dateRange: [''],
      metric: ['all'],
    });
  }

  private loadDashboardData(): void {
    this.dashboardService
      .fetchDashboardData()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (data: DashboardData) => {
          console.log('Dashboard data loaded:', data);
        },
        error: (error) => {
          console.error('Failed to load dashboard:', error);
        },
      });
  }

  onFilterChange(): void {
    const formValue = this.filterForm.value;
    console.log('Filter applied:', formValue);
    // Reload data with new filters
    this.loadDashboardData();
  }

  onRefresh(): void {
    this.loadDashboardData();
  }
}
