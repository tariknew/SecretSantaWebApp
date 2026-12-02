import { Component, inject, signal, type OnInit } from '@angular/core';
import { NgbPagination } from '@ng-bootstrap/ng-bootstrap';
import { DatePipe, Location } from '@angular/common';
import { SecretSantaUseCase } from '../../../../application/use-cases/secret-santa';
import { SecretSantaPair } from '../../../../domain/models/secret-santa';

@Component({
  selector: 'app-secret-santa-pairs-list',
  imports: [NgbPagination, DatePipe],
  templateUrl: './secret-santa-pairs-list.html',
  styleUrl: './secret-santa-pairs-list.css',
})
export class SecretSantaPairs implements OnInit {
  private readonly listPairs = inject(SecretSantaUseCase);

  protected readonly pageSize = 10;
  protected readonly pageNumber = signal(1);
  protected readonly selectedDate = signal('');
  protected readonly pairs = signal<SecretSantaPair[]>([]);
  protected readonly count = signal(0);
  protected readonly loading = signal(false);
  protected readonly error = signal(false);
  private readonly fullName = signal('');
  protected readonly dateDraft = signal('');
  protected readonly nameDraft = signal('');
  private readonly includeTime = signal(false);
  protected readonly pairsWithoutReceiverDraft = signal(false);
   private readonly pairsWithoutReceiver = signal(false);

  protected readonly secretSantaListId = signal<number | null>(null);
  private readonly location = inject(Location);

  ngOnInit(): void {
  const state = this.location.getState() as { secretSantaListId?: unknown };
  const id = state.secretSantaListId;

  if (typeof id === 'number' && Number.isSafeInteger(id) && id > 0) {
    this.secretSantaListId.set(id);
  }

  void this.loadPairs();
}

  protected applyFilters(value: string, fullName: string, pairsWithoutReceiver = false): void {
  if (this.loading()) return;

  const [date = '', time = ''] = value.split('T');
  const hasTime = time !== '' && time !== '00:00';

  this.selectedDate.set(hasTime ? value : date);
  this.includeTime.set(hasTime);
  this.fullName.set(fullName.trim());
  this.pageNumber.set(1);
  this.pairsWithoutReceiver.set(pairsWithoutReceiver);
  void this.loadPairs();
}

protected clearFilters(): void {
  this.dateDraft.set('');
  this.nameDraft.set('');
  this.pairsWithoutReceiverDraft.set(false);
  this.secretSantaListId.set(null);
  
  this.applyFilters('', '');
}

  protected goToPage(page: number): void {
    if (this.loading() || page === this.pageNumber()) return;

    this.pageNumber.set(page);
    void this.loadPairs();
  }

  private async loadPairs(): Promise<void> {
    this.loading.set(true);
    this.error.set(false);

    try {
      const response = await this.listPairs.get_generated_pairs({
        secretSantaListCreatedAt: this.selectedDate(),
        includeTime: this.includeTime(),
        pairsWithoutReceiver: this.pairsWithoutReceiver(),
        secretSantaListId: this.secretSantaListId(),
        fullName: this.fullName(),
        pageNumber: this.pageNumber(),
        pageSize: this.pageSize,
      });

      this.pairs.set(response.resultList);
      this.count.set(response.count ?? 0);
    } catch {
      this.error.set(true);
    } finally {
      this.loading.set(false);
    }
  }
}