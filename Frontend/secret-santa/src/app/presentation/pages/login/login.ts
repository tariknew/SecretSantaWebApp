import {
  Component,
  inject,
  OnInit,
  signal,
  viewChild,
  type ElementRef,
} from '@angular/core';
import { Router } from '@angular/router';
import { LoginUseCase } from '../../../application/use-cases/login';
import { AuthSession } from '../../../shared/utilities/auth-session';
import { getApiUserExceptionMessage } from '../../../shared/utilities/api.user.exception';

@Component({
  selector: 'app-login',
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login implements OnInit {
  private readonly login = inject(LoginUseCase);
  private readonly session = inject(AuthSession);
  private readonly router = inject(Router);

  private readonly errorDialog =
    viewChild.required<ElementRef<HTMLDialogElement>>('errorDialog');

  protected readonly submitting = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
  this.session.clear();
}

  protected async signIn(
    userName: string,
    passwordInput: HTMLInputElement,
  ): Promise<void> {
    if (this.submitting()) return;

    const name = userName.trim();
    const password = passwordInput.value;

    if (!name || !password) {
      this.showError('Enter your username and password.');
      return;
    }

    this.submitting.set(true);
    this.session.clear();

    try {
      const result = await this.login.execute({ userName: name, password });

      let destination: string;

      if (result.roles.includes('Administrator')) {
        destination = '/secret-santa/admin/dashboard';
      } else if (result.roles.includes('Employee')) {
        destination = '/secret-santa/employee/dashboard';
      } else {
        return;
      }

      this.session.save_login_response(result);
      await this.router.navigateByUrl(destination, { replaceUrl: true });
    } catch (error) {
      this.session.clear();
      this.showError(getApiUserExceptionMessage(error, 'Could not sign in. Check your username and password.'));
    } finally {
      passwordInput.value = '';
      this.submitting.set(false);
    }
  }

  private showError(message: string): void {
    this.error.set(message);
    this.errorDialog().nativeElement.showModal();
  }
}