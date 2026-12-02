import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthSession } from '../../../shared/utilities/auth-session';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-secret-santa-layout',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, NgbDropdownModule],
  templateUrl: './secret-santa-layout.html',
  styleUrl: './secret-santa-layout.css',
})
export class SecretSantaLayout {
  protected readonly sidebarToggled = signal(false);
  protected readonly authSession = inject(AuthSession);
  private readonly router = inject(Router);

  protected toggleSidebar(): void {
    this.sidebarToggled.update(toggled => !toggled);
  }

  protected isAdmin(): boolean {
  return this.authSession.hasRole('Administrator');
}

protected isEmployee(): boolean {
  return this.authSession.hasRole('Employee');
}

  protected signOut(): void {
  this.authSession.clear();
  void this.router.navigateByUrl('/secret-santa/login', { replaceUrl: true });
}
}
