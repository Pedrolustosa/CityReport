export interface MonthlyCount {
  month: string;
  count: number;
}

export interface UserStats {
  total: number;
  active: number;
  inactive: number;
  unconfirmed: number;
  registrations: MonthlyCount[];
}
