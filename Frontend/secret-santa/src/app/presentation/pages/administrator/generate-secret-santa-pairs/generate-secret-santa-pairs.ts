import { Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import { Router } from '@angular/router';
import { SecretSantaUseCase } from '../../../../application/use-cases/secret-santa';
import { getApiUserExceptionMessage } from '../../../../shared/utilities/api.user.exception';
import { Employee } from '../../../../domain/models/secret-santa';

@Component({
  selector: 'app-generate-secret-santa-pairs',
  templateUrl: './generate-secret-santa-pairs.html',
  styleUrl: './generate-secret-santa-pairs.css',
})
export class GenerateSecretSantaPairs {
  private readonly generatePairs = inject(SecretSantaUseCase);
  private readonly router = inject(Router);

  private readonly resultDialog = viewChild.required<ElementRef<HTMLDialogElement>>('resultDialog');
  protected readonly resultTitle = signal('');
  protected readonly resultMessage = signal('');
  private generatedListId: number | null = null;
  protected readonly loadingDialog = viewChild.required<ElementRef<HTMLDialogElement>>('loadingDialog');
  
  protected readonly isGenerating = signal(false);

  protected async selectFile(input: HTMLInputElement): Promise<void> {
    const file = input.files?.item(0);
    if (!file || this.isGenerating()) return;
    
    input.value = '';

    let error = '';

  if (!file) {
    error = 'Please choose a .txt file.';
  } else if (!/\.txt$/i.test(file.name)) {
    error = 'Only .txt files are allowed.';
  }

    if (!/\.txt$/i.test(file.name)) {
    this.resultTitle.set('Invalid file');
    this.resultMessage.set(error);
    this.resultDialog().nativeElement.showModal();
    return;
  }

    this.isGenerating.set(true);
    this.loadingDialog().nativeElement.showModal();

    try {
      const result = await this.generatePairs.generate_pairs(file);
      this.downloadCredentials(result.employees);
      this.generatedListId = result.secretSantaListId;
      
      this.resultTitle.set('Success');
      this.resultMessage.set('Pairs generated successfully.');
    } catch (error) {
      this.resultTitle.set('Error');
      this.resultMessage.set(getApiUserExceptionMessage(error, 'Could not generate pairs.'));
    } finally {
      this.isGenerating.set(false);
      this.loadingDialog().nativeElement.close();
    }

    this.resultDialog().nativeElement.showModal();
  }

  private downloadCredentials(employees: readonly Employee[]): void {
  const text = employees
  .filter(({ userName, password }) => userName != null && password != null)
  .map(({ userName, password }) => `UserName: ${userName}, Password: ${password}`)
  .join('\r\n');

  const blob = new Blob([text || 'No employee credentials were generated.'], { type: 'text/plain;charset=utf-8' });
  const url = URL.createObjectURL(blob);

  const link = document.createElement('a');
  link.href = url;
  link.download = 'secret-santa-credentials.txt';

  document.body.appendChild(link);
  link.click();
  link.remove();

  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

protected onResultConfirmed(): void {
  if (this.resultTitle() === 'Success') {
    void this.router.navigate(['/secret-santa', 'admin', 'pairs-list'], {
  state: { secretSantaListId: this.generatedListId },
});
  }
}
}