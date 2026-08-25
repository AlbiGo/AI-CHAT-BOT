import { Injectable, computed, signal } from '@angular/core';
import {
  AppLanguage,
  AppTranslations,
  SUPPORTED_LANGUAGES,
  TRANSLATIONS
} from './translations';

const STORAGE_KEY = 'hr-ai-bot.language';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  readonly languages = SUPPORTED_LANGUAGES;
  readonly language = signal<AppLanguage>(this.readStoredLanguage());
  readonly t = computed<AppTranslations>(() => TRANSLATIONS[this.language()]);

  setLanguage(code: AppLanguage): void {
    if (!(code in TRANSLATIONS)) {
      return;
    }

    this.language.set(code);
    localStorage.setItem(STORAGE_KEY, code);
  }

  private readStoredLanguage(): AppLanguage {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (stored === 'en' || stored === 'sq' || stored === 'it') {
      return stored;
    }

    return 'en';
  }
}
