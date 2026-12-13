URL Mask - helper for Windows
=============================
by HD Works, https://hdworks.de

Chrome does not let extensions touch the address bar. This small helper
draws the bars for the URL Mask extension. It runs only while the mask is
on and never goes online.

INSTALL
1. Extract this ZIP file (right-click > Extract All).
2. Double-click Install.cmd. No administrator rights are needed.
   The helper is built on your PC from the source code in the "helper" folder.
   Windows may ask for confirmation because the file comes from the internet.
3. Click the URL Mask icon in Chrome and choose "Try again".

UNINSTALL
Remove the extension in chrome://extensions, then run this in PowerShell:

Remove-Item "$env:LOCALAPPDATA\URL-Mask" -Recurse
Remove-Item "HKCU:\Software\Google\Chrome\NativeMessagingHosts\urlmask.helper"
