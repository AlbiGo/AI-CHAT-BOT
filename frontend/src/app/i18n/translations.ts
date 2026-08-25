export type AppLanguage = 'en' | 'sq' | 'it';

export interface AppTranslations {
  brand: string;
  title: string;
  subtitle: string;
  apiOnline: string;
  apiOffline: string;
  documents: string;
  upload: string;
  indexing: string;
  selected: string;
  chooseFile: string;
  noDocuments: string;
  chunks: string;
  remove: string;
  download: string;
  chat: string;
  sources: string;
  example: string;
  thinking: string;
  askPlaceholder: string;
  ask: string;
  language: string;
  errorApiUnreachable: string;
  errorUploadFailed: string;
  errorDeleteFailed: string;
  errorChatFailed: string;
  errorDownloadFailed: string;
}

export const SUPPORTED_LANGUAGES: { code: AppLanguage; label: string }[] = [
  { code: 'en', label: 'English' },
  { code: 'sq', label: 'Shqip' },
  { code: 'it', label: 'Italiano' }
];

export const TRANSLATIONS: Record<AppLanguage, AppTranslations> = {
  en: {
    brand: 'HR AI Bot',
    title: 'Ask HR from your documents',
    subtitle: 'Upload policies, then ask questions. Answers come from your files via local Ollama.',
    apiOnline: 'API online',
    apiOffline: 'API offline',
    documents: 'Documents',
    upload: 'Upload',
    indexing: 'Indexing...',
    selected: 'Selected',
    chooseFile: 'Choose file',
    noDocuments: 'No documents yet. Upload a handbook or policy to start.',
    chunks: 'chunks',
    remove: 'Remove',
    download: 'Download',
    chat: 'Chat',
    sources: 'Sources',
    example: 'Example: “How many vacation days do employees get?”',
    thinking: 'Thinking…',
    askPlaceholder: 'Ask an HR question...',
    ask: 'Ask',
    language: 'Language',
    errorApiUnreachable: 'Cannot reach the API. Is the backend running on http://localhost:5077?',
    errorUploadFailed: 'Upload failed.',
    errorDeleteFailed: 'Could not delete document.',
    errorChatFailed: 'Chat request failed. Is Ollama running?',
    errorDownloadFailed: 'Could not download the source file.'
  },
  sq: {
    brand: 'HR AI Bot',
    title: 'Pyet HR nga dokumentet tuaja',
    subtitle: 'Ngarkoni politikat, pastaj bëni pyetje. Përgjigjet vijnë nga skedarët tuaj përmes Ollama lokale.',
    apiOnline: 'API online',
    apiOffline: 'API offline',
    documents: 'Dokumentet',
    upload: 'Ngarko',
    indexing: 'Duke indeksuar...',
    selected: 'Zgjedhur',
    chooseFile: 'Zgjidh skedarin',
    noDocuments: 'Nuk ka dokumente ende. Ngarkoni një doracak ose politikë për të filluar.',
    chunks: 'pjesë',
    remove: 'Hiq',
    download: 'Shkarko',
    chat: 'Biseda',
    sources: 'Burimet',
    example: 'Shembull: “Sa ditë pushimi kanë punonjësit?”',
    thinking: 'Duke menduar…',
    askPlaceholder: 'Bëni një pyetje për HR...',
    ask: 'Pyet',
    language: 'Gjuha',
    errorApiUnreachable: 'Nuk arrihet API. A po ekzekutohet backend-i në http://localhost:5077?',
    errorUploadFailed: 'Ngarkimi dështoi.',
    errorDeleteFailed: 'Dokumenti nuk u fshi.',
    errorChatFailed: 'Kërkesa e bisedës dështoi. A po ekzekutohet Ollama?',
    errorDownloadFailed: 'Skedari burimor nuk u shkarkua.'
  },
  it: {
    brand: 'HR AI Bot',
    title: 'Chiedi all’HR dai tuoi documenti',
    subtitle: 'Carica le policy, poi fai domande. Le risposte arrivano dai tuoi file tramite Ollama locale.',
    apiOnline: 'API online',
    apiOffline: 'API offline',
    documents: 'Documenti',
    upload: 'Carica',
    indexing: 'Indicizzazione...',
    selected: 'Selezionato',
    chooseFile: 'Scegli file',
    noDocuments: 'Nessun documento ancora. Carica un manuale o una policy per iniziare.',
    chunks: 'blocchi',
    remove: 'Rimuovi',
    download: 'Scarica',
    chat: 'Chat',
    sources: 'Fonti',
    example: 'Esempio: “Quanti giorni di ferie hanno i dipendenti?”',
    thinking: 'Sto pensando…',
    askPlaceholder: 'Fai una domanda HR...',
    ask: 'Chiedi',
    language: 'Lingua',
    errorApiUnreachable: 'Impossibile raggiungere l’API. Il backend è in esecuzione su http://localhost:5077?',
    errorUploadFailed: 'Caricamento non riuscito.',
    errorDeleteFailed: 'Impossibile eliminare il documento.',
    errorChatFailed: 'Richiesta chat non riuscita. Ollama è in esecuzione?',
    errorDownloadFailed: 'Impossibile scaricare il file di origine.'
  }
};
