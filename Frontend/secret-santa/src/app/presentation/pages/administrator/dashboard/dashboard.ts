import { Component, inject, OnInit, signal } from '@angular/core';
import { AdminDashboardStats } from '../../../../domain/models/secret-santa';
import { SecretSantaUseCase } from '../../../../application/use-cases/secret-santa';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  private readonly secretSanta = inject(SecretSantaUseCase);

  protected readonly stats = signal<AdminDashboardStats | null>(null);
  protected readonly error = signal(false);

  ngOnInit(): void {
    void this.loadStats();
  }

  private async loadStats(): Promise<void> {
    try {
      const totals = await this.secretSanta.get_admin_dashboard_stats();

    if (totals?.totalEmployees == null || totals?.totalGeneratedLists == null) {
      this.error.set(true);
      return;
    }

    this.stats.set(totals);
    } catch {
      this.error.set(true);
    }
  }
}
