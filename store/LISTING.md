# Chrome Web Store submission

Everything to paste into the [developer dashboard](https://chrome.google.com/webstore/devconsole). Build the packages with `build.ps1`; they end up in `dist`.

## Order of steps

1. Upload `dist/url-mask-store-<version>.zip` as a new item. Save it as a draft, do not submit yet.
2. Copy the item ID the store assigned and add it to `$ids` in `install.ps1`. Without it, Chrome refuses the connection between the store version and the helper.
3. Run `build.ps1` again and publish `dist/url-mask-helper-<version>.zip` as a GitHub release.
4. Check in a private window that these pages open without signing in:
   - https://github.com/hdworks-de/url-mask/releases/latest
   - https://github.com/hdworks-de/url-mask/blob/main/PRIVACY.md
5. Fill in the fields below and submit.

## Store listing

- Category: Privacy & Security
- Languages: English (default), German
- Store icon: `extension/icons/128.png`
- Screenshots: `images/screenshot-1-en.png` to `screenshot-3-en.png`, for German the `-de` files
- Small promo tile: `images/promo-440x280-en.png`, for German `promo-440x280-de.png`

### Description (English)

```text
URL Mask covers Chrome's address bar and tabs while you share your screen, so nobody watching can see which page is open.

IMPORTANT: URL Mask works on Windows only and needs a free helper program. Chrome does not let extensions touch the address bar, so the helper draws the bars. The popup links to the download. The helper's source code is public, and it is built on your own PC during installation.

WHAT IT DOES
• Covers the address in all windows of your Chrome profile with one click or Alt+Shift+U
• Covers tab titles and icons, and the card that appears when you hover over a tab
• Matches the color of your toolbar, or uses a color of your choice
• Shows your own text on the bar and your own tab names
• Works when you share the whole screen or just the Chrome window
• Clicking, typing and dragging keep working

KNOW WHERE YOU STAND
A green ON means that everything you selected is covered. A red exclamation mark means that something may be visible. Check the icon before you share.

WHAT STAYS VISIBLE
• Suggestions while you type in the address bar, and the link preview in the bottom left corner
• The window title in the Windows taskbar and in Alt+Tab
• The tab search list, the names of tab groups and the bookmarks bar
• The title of windows without an address bar, such as installed web apps
• The windows of other Chrome profiles in which the mask is off
• Occasionally a tab title for a split second while you open, close or switch tabs

Please do not enter passwords while the mask is on: you cannot see the address or security warnings yourself.

PRIVACY
URL Mask collects no data and never goes online. It has no access to the addresses or contents of your tabs.
```

### Description (German)

```text
URL Mask verdeckt in Chrome die Adressleiste und die Tabs, während du deinen Bildschirm teilst. So sieht niemand, welche Seite offen ist.

WICHTIG: URL Mask funktioniert nur unter Windows und benötigt ein kostenloses Hilfsprogramm. Chrome lässt Erweiterungen nicht an die Adressleiste, deshalb zeichnet das Hilfsprogramm die Balken. Den Download findest du im Popup. Der Quellcode ist öffentlich, und das Programm wird bei der Installation auf deinem eigenen PC gebaut.

DAS KANN SIE
• Verdeckt die Adresse in allen Fenstern deines Chrome-Profils mit einem Klick oder Alt+Umschalt+U
• Verdeckt Titel und Symbole der Tabs und das Kärtchen, das beim Überfahren eines Tabs erscheint
• Passt sich der Farbe deiner Leiste an oder nutzt deine Wunschfarbe
• Zeigt deinen eigenen Text auf dem Balken und eigene Tab-Namen
• Funktioniert beim Teilen des ganzen Bildschirms und beim Teilen nur des Chrome-Fensters
• Klicken, Tippen und Ziehen gehen weiter wie gewohnt

DU WEISST, WORAN DU BIST
Ein grünes AN heißt: Alles Eingestellte ist verdeckt. Ein rotes Ausrufezeichen heißt: Etwas kann sichtbar sein. Schau vor dem Teilen aufs Symbol.

DAS BLEIBT SICHTBAR
• Vorschläge beim Tippen in der Adressleiste und die Link-Vorschau unten links
• Der Fenstertitel in der Windows-Taskleiste und bei Alt+Tab
• Die Liste der Tab-Suche, die Namen von Tabgruppen und die Lesezeichenleiste
• Der Titel von Fenstern ohne Adressleiste, etwa installierten Web-Apps
• Die Fenster anderer Chrome-Profile, in denen die Maske aus ist
• Ab und zu für einen Sekundenbruchteil ein Tab-Titel, wenn du Tabs öffnest, schließt oder wechselst

Gib bitte keine Passwörter ein, solange die Maske an ist: Du siehst dann selbst weder die Adresse noch Sicherheitswarnungen.

DATENSCHUTZ
URL Mask sammelt keine Daten und geht nicht ins Internet. Sie hat keinen Zugriff auf Adressen oder Inhalte deiner Tabs.
```

## Privacy practices

**Single purpose**

```text
Covers Chrome's address bar and tab titles on the user's own screen, so that people watching a screen share cannot see which page is open.
```

**Justification for nativeMessaging**

```text
Extensions cannot draw over Chrome's address bar or tab strip. A small helper program for Windows does this instead. The extension uses native messaging to start the helper, send it the user's settings (on/off, colors, text, tab names) and receive how many windows are covered. It also exchanges the name Windows uses for the current Chrome profile, so that only windows of this profile are covered. The user installs the helper separately; the popup explains this and links to it.
```

**Justification for storage**

```text
Stores the user's settings locally: on/off, whether tabs are covered, colors, text on the bar, tab names and language. Also stores the name Windows uses for this Chrome profile, so that only its windows are covered.
```

- Remote code: **No, I am not using remote code**
- Data usage: tick none of the data types, then tick all three certifications
- Privacy policy URL: https://github.com/hdworks-de/url-mask/blob/main/PRIVACY.md
- Homepage URL: https://hdworks.de

## Test instructions

```text
Requires Windows 10 or 11 (64-bit). No account is needed.

1. Open the popup and turn on "Hide address". Without the helper, the icon shows a red "!" and the popup offers "Get the helper". This is expected.
2. Click "Get the helper", download the ZIP file, extract it and run Install.cmd. It builds the helper from the included source code with the C# compiler that is part of Windows. No administrator rights are needed.
3. Open the popup again and click "Try again". The icon shows a green "ON", and the address bar and tab titles are covered in all windows of this Chrome profile.
4. Turn the switch off or press Alt+Shift+U. The bars disappear and the helper exits.

On other operating systems the popup says that URL Mask works on Windows only.
```
