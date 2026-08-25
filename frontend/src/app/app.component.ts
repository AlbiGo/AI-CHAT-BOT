import { Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HrApiService } from './hr-api.service';
import { LanguageService } from './i18n/language.service';
import { AppLanguage } from './i18n/translations';
import { DocumentInfo, HealthStatus, SourceDocument } from './models';

interface ChatMessage {
  role: 'user' | 'assistant';
  text: string;
  sources?: SourceDocument[];
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  private readonly api = inject(HrApiService);
  readonly i18n = inject(LanguageService);

  @ViewChild('messagesEnd') private messagesEnd?: ElementRef<HTMLDivElement>;
  @ViewChild('fileInput') private fileInput?: ElementRef<HTMLInputElement>;

  readonly documents = signal<DocumentInfo[]>([]);
  readonly messages = signal<ChatMessage[]>([]);
  readonly health = signal<HealthStatus | null>(null);
  readonly uploading = signal(false);
  readonly asking = signal(false);
  readonly error = signal<string | null>(null);

  question = '';
  selectedFile: File | null = null;

  ngOnInit(): void {
    this.checkHealth();
    this.refreshDocuments();
  }

  setLanguage(code: AppLanguage): void {
    this.i18n.setLanguage(code);
    this.error.set(null);
  }

  checkHealth(): void {
    this.api.health().subscribe({
      next: (status) => this.health.set(status),
      error: () => {
        this.health.set(null);
        this.error.set(this.i18n.t().errorApiUnreachable);
      }
    });
  }

  refreshDocuments(): void {
    this.api.listDocuments().subscribe({
      next: (docs) => this.documents.set(docs),
      error: () => this.error.set(this.i18n.t().errorApiUnreachable)
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  upload(): void {
    if (!this.selectedFile || this.uploading()) {
      return;
    }

    this.uploading.set(true);
    this.error.set(null);

    this.api.uploadDocument(this.selectedFile).subscribe({
      next: () => {
        this.selectedFile = null;
        if (this.fileInput) {
          this.fileInput.nativeElement.value = '';
        }
        this.uploading.set(false);
        this.refreshDocuments();
      },
      error: (err) => {
        this.uploading.set(false);
        this.error.set(err?.error?.error ?? this.i18n.t().errorUploadFailed);
      }
    });
  }

  removeDocument(id: string): void {
    this.api.deleteDocument(id).subscribe({
      next: () => this.refreshDocuments(),
      error: () => this.error.set(this.i18n.t().errorDeleteFailed)
    });
  }

  downloadSource(source: SourceDocument): void {
    if (!source.canDownload) {
      this.error.set(this.i18n.t().errorDownloadFailed);
      return;
    }

    this.api.downloadDocument(source.id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const anchor = document.createElement('a');
        anchor.href = url;
        anchor.download = source.fileName;
        anchor.click();
        URL.revokeObjectURL(url);
      },
      error: () => this.error.set(this.i18n.t().errorDownloadFailed)
    });
  }

  ask(): void {
    const text = this.question.trim();
    if (!text || this.asking()) {
      return;
    }

    this.messages.update((m) => [...m, { role: 'user', text }]);
    this.question = '';
    this.asking.set(true);
    this.error.set(null);
    this.scrollToBottom();

    this.api.ask(text, this.i18n.language()).subscribe({
      next: (res) => {
        this.messages.update((m) => [
          ...m,
          { role: 'assistant', text: res.answer, sources: res.sources }
        ]);
        this.asking.set(false);
        this.scrollToBottom();
      },
      error: (err) => {
        this.asking.set(false);
        this.error.set(err?.error?.error ?? this.i18n.t().errorChatFailed);
      }
    });
  }

  private scrollToBottom(): void {
    queueMicrotask(() => {
      this.messagesEnd?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'end' });
    });
  }
}
