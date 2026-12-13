const VERSION = "1.5.2";

const DEFAULTS = {
  enabled: false,
  tabs: true,
  style: "match",
  bar: "#000000",
  text: "#ffd400",
  caption: "",
  tabName: "",
  lang: "auto",
  profile: "",
};

const HELPER_URL = "https://github.com/hdworks-de/url-mask/releases/latest";

const STRINGS = {
  de: {
    name: "URL Mask",
    enabled: "Adresse verdecken",
    tabs: "Tabs auch verdecken",
    color: "Balken",
    match: "Leistenfarbe",
    custom: "Benutzerdefinierte Farbe",
    bar: "Farbe",
    caption: "Text auf dem Balken",
    captionHint: "Leer lassen für keinen Text",
    tabName: "Name der Tabs",
    tabNameHint: "z. B. Projekt oder Mail, Demo",
    tabNameHelp: "Mehrere Namen mit Komma trennen.",
    text: "Textfarbe",
    example: "Werbung einsetzen",
    ad: "Hier könnte Ihre Werbung stehen",
    language: "Sprache",
    auto: "Automatisch",
    retry: "Erneut versuchen",
    shortcut: "Tastenkürzel: ",
    noShortcut: "Tastenkürzel festlegen: chrome://extensions/shortcuts",
    badge: "AN",
    off: "Aus. Die Adresse ist sichtbar.",
    connecting: "Wird aktiviert. Die Adresse ist evtl. noch sichtbar.",
    on: "Verdeckt in allen Fenstern dieses Profils.",
    missing:
      "Das Hilfsprogramm für Windows fehlt noch. Bitte lade es herunter, damit URL Mask funktioniert.",
    unsupported:
      "Die Adresse ist sichtbar. URL Mask funktioniert nur unter Windows.",
    getHelper: "Herunterladen",
    error: "Der Helfer wurde beendet. Die Adresse ist sichtbar.",
    unsure: "Nicht alles erkannt. Adresse oder Tabs können sichtbar sein.",
  },
  en: {
    name: "URL Mask",
    enabled: "Hide address",
    tabs: "Hide tabs too",
    color: "Bar",
    match: "Match toolbar",
    custom: "Custom color",
    bar: "Color",
    caption: "Text on the bar",
    captionHint: "Leave empty for no text",
    tabName: "Tab name",
    tabNameHint: "e.g. Project or Mail, Demo",
    tabNameHelp: "Separate several names with commas.",
    text: "Text color",
    example: "Insert ad text",
    ad: "Your ad could be here",
    language: "Language",
    auto: "Automatic",
    retry: "Try again",
    shortcut: "Shortcut: ",
    noShortcut: "Set a shortcut: chrome://extensions/shortcuts",
    badge: "ON",
    off: "Off. The address is visible.",
    connecting: "Turning on. The address may still be visible.",
    on: "Hidden in all windows of this profile.",
    missing:
      "The helper program for Windows is still missing. Please download it so URL Mask can work.",
    unsupported: "The address is visible. URL Mask works on Windows only.",
    getHelper: "Get the helper",
    error: "The helper has stopped. The address is visible.",
    unsure:
      "Not everything was recognized. The address or tabs may be visible.",
  },
};

const getSettings = () => chrome.storage.local.get(DEFAULTS);

const stringsFor = (lang) =>
  STRINGS[lang] ??
  (chrome.i18n.getUILanguage().startsWith("de") ? STRINGS.de : STRINGS.en);
