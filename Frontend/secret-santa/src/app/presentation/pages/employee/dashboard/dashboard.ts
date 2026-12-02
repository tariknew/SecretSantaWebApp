import { Component, inject, OnInit, signal } from '@angular/core';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { SecretSantaUseCase } from '../../../../application/use-cases/secret-santa';
import { AuthSession } from '../../../../shared/utilities/auth-session';

@Component({
  selector: 'app-dashboard-employee',
  imports: [NgbDropdownModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  private readonly secretSanta = inject(SecretSantaUseCase);
  private readonly authSession = inject(AuthSession);

  protected readonly receiverName = signal<string | null>('');
  protected readonly error = signal(false);

  ngOnInit(): void {
    void this.loadReceiver();
  }

  private async loadReceiver(): Promise<void> {
    const employeeId = this.authSession.get_employeeId();

    if (employeeId == null) {
      this.error.set(true);
      return;
    }

    try {
      const pair = await this.secretSanta.get_receiver(employeeId);
      this.receiverName.set(pair?.receiver?.fullName ?? null);
    } catch {
      this.error.set(true);
    }
  }
}
