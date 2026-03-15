/* eslint-disable react-refresh/only-export-components */

import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react';

export type Language = 'en' | 'fi' | 'se';

type TranslationKey =
  | 'app.title'
  | 'app.subtitle'
  | 'app.language'
  | 'app.noData'
  | 'app.errorUnknown'
  | 'dateRange.label'
  | 'dateRange.start'
  | 'dateRange.end'
  | 'dateRange.presetAria'
  | 'table.noData'
  | 'table.from'
  | 'table.to'
  | 'table.change'
  | 'table.currency'
  | 'table.noExchangeRates';

const translations: Record<Language, Record<TranslationKey, string>> = {
  en: {
    'app.title': 'Euro Banknote Issuance',
    'app.subtitle': 'Monthly Bank of Finland data at month-end. Values can be negative due to banknote migration across euro area countries.',
    'app.language': 'Language',
    'app.noData': 'No data available for the selected period.',
    'app.errorUnknown': 'Unknown error',
    'dateRange.label': 'Date range',
    'dateRange.start': 'Start',
    'dateRange.end': 'End',
    'dateRange.presetAria': 'Date range preset',
    'table.noData': 'No data available for the selected period.',
    'table.from': 'From',
    'table.to': 'To',
    'table.change': 'Change',
    'table.currency': 'Currency',
    'table.noExchangeRates': 'No exchange rates available',
  },
  fi: {
    'app.title': 'Eurosetelien liikkeeseenlasku',
    'app.subtitle': 'Suomen Pankin kuukausidata kuukauden lopun tilanteesta. Arvot voivat olla negatiivisia euroalueen setelimuuttoliikkeen vuoksi.',
    'app.language': 'Kieli',
    'app.noData': 'Valitulle ajanjaksolle ei ole dataa.',
    'app.errorUnknown': 'Tuntematon virhe',
    'dateRange.label': 'Aikaväli',
    'dateRange.start': 'Alku',
    'dateRange.end': 'Loppu',
    'dateRange.presetAria': 'Aikavälin esivalinta',
    'table.noData': 'Valitulle ajanjaksolle ei ole dataa.',
    'table.from': 'Alku',
    'table.to': 'Loppu',
    'table.change': 'Muutos',
    'table.currency': 'Valuutta',
    'table.noExchangeRates': 'Vaihtokursseja ei ole saatavilla',
  },
  se: {
    'app.title': 'Utgivning av eurosedlar',
    'app.subtitle': 'Finlands Banks månadsdata vid månadsslut. Värden kan vara negativa på grund av sedelmigration mellan euroländer.',
    'app.language': 'Språk',
    'app.noData': 'Ingen data för vald period.',
    'app.errorUnknown': 'Okänt fel',
    'dateRange.label': 'Datumintervall',
    'dateRange.start': 'Start',
    'dateRange.end': 'Slut',
    'dateRange.presetAria': 'Förval av datumintervall',
    'table.noData': 'Ingen data för vald period.',
    'table.from': 'Från',
    'table.to': 'Till',
    'table.change': 'Ändring',
    'table.currency': 'Valuta',
    'table.noExchangeRates': 'Inga valutakurser tillgängliga',
  },
};

interface LanguageContextValue {
  language: Language;
  setLanguage: (language: Language) => void;
  t: (key: TranslationKey) => string;
}

const STORAGE_KEY = 'bof-ui-language';

const LanguageContext = createContext<LanguageContextValue | null>(null);

function resolveInitialLanguage(): Language {
  const stored = localStorage.getItem(STORAGE_KEY);
  if (stored === 'en' || stored === 'fi' || stored === 'se') {
    return stored;
  }

  return 'en';
}

export function LanguageProvider({ children }: { children: ReactNode }) {
  const [language, setLanguage] = useState<Language>(resolveInitialLanguage);

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, language);
    document.documentElement.lang = language === 'se' ? 'sv' : language;
  }, [language]);

  const t = useCallback(
    (key: TranslationKey) => translations[language][key],
    [language],
  );

  const value = useMemo(
    () => ({ language, setLanguage, t }),
    [language, t],
  );

  return (
    <LanguageContext.Provider value={value}>
      {children}
    </LanguageContext.Provider>
  );
}

export function useLanguage() {
  const context = useContext(LanguageContext);

  if (!context) {
    throw new Error('useLanguage must be used within LanguageProvider');
  }

  return context;
}