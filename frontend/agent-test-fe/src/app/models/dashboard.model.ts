export interface DashboardMetrics {
  totalProducts: number;
  activeProducts: number;
  totalRevenue: number;
  averagePrice: number;
}

export interface DashboardData {
  title: string;
  description?: string;
  metrics: DashboardMetrics;
  lastUpdated: Date;
  statusCode?: number;
  message?: string;
  success?: boolean;
  timestamp?: string;
}
