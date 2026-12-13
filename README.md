# URL Mask

Covers the address bar and the tabs in Chrome, so nobody watching your screen share can see which page is open.

Windows only. Requires Chrome 116 or later.

## Install

These steps install the extension from this folder. The Chrome Web Store version only needs the helper: download it from [Releases](https://github.com/hdworks-de/url-mask/releases/latest), extract it and run `Install.cmd`.

1. Double-click `Install.cmd`. It builds the small Windows helper and copies everything to `%LOCALAPPDATA%\URL-Mask`. No administrator rights are needed.
2. Open `chrome://extensions` in Chrome and turn on **Developer mode** in the top right corner.
3. Click **Load unpacked** and select `%LOCALAPPDATA%\URL-Mask\extension`. Step 1 has already copied this path to your clipboard.
4. Pin URL Mask through the puzzle icon.

## Update

Run `Install.cmd` again, then click the reload arrow on URL Mask in `chrome://extensions`.

## Use

Click the icon and flip the switch, or press **Alt+Shift+U**.

| Icon | Meaning |
|---|---|
| green **ON** | everything you selected is covered in all windows of this Chrome profile |
| **…** | turning on, or a new window is still being measured |
| red **!** | not protected: the helper is not running, or it does not recognize the address bar or the tabs. The popup shows the reason. |
| nothing | off |

The address bar and the tabs keep working: clicking, typing and dragging behave as usual, you just cannot see the text either. The tabs are labeled "Tab 1", "Tab 2" and so on. Ctrl+1 to Ctrl+8 jump straight to them.

## Several Chrome profiles

The mask covers only the windows of the Chrome profile (Google account) in which you turn it on, including its Incognito windows. To cover another profile as well, install URL Mask there and turn it on. Each profile has its own settings.

## Please note

- **Check the icon before you share.** Everything is covered only while it shows a green **ON**.
- **Do not enter passwords while the mask is on.** You cannot see the address or the "Not secure" warning yourself, so you would not notice a fake page.
- **After Chrome starts**, the address is visible for a moment until the extension is running. The same applies if the helper crashes; it restarts on its own.
- **After a Chrome update**, the helper may no longer recognize the address bar or the tabs. The red **!** appears in that case.

## Customize

Everything is in the extension's popup:

- **Hide tabs too:** hides tab titles and icons, and the card that appears when you hover over a tab.
- **Bar:** matches the toolbar or uses a color of your choice.
- **Text on the bar** and **Text color:** whatever you like. "Insert ad text" writes "Your ad could be here" in yellow on black.
- **Tab name:** replaces the word "Tab". A single name applies to all tabs and gets a number ("Project 1", "Project 2"). Separate several names with commas to name the tabs in order ("Mail, Demo, Notes"). Names belong to the position, not the page, and apply in every window of the profile.
- **Language:** automatic (same as Chrome), German or English. The name and description in `chrome://extensions` always follow Chrome's language.

## What stays visible

- the suggestion list while you type in the address bar
- the preview in the bottom left corner when you hover over a link
- the window title in the Windows taskbar and in Alt+Tab
- the tab search list (arrow to the left of the tabs) and the names of tab groups
- the bookmarks bar
- the title of windows without an address bar: installed web apps, picture-in-picture and some popups
- the windows of other Chrome profiles in which the mask is off
- occasionally a tab for a single frame when you open, close or switch tabs, or change the window between fullscreen, maximized and normal

## Why a helper?

For security reasons, Chrome does not let extensions touch the address bar, so a small Windows program draws the bars. It runs only while the mask is on, uses positions and colors but no addresses or titles, and never goes online. If another window is in front of Chrome, it takes the colors from an image of the top part of the Chrome window. That image stays in memory and is neither saved nor sent. The source code is in `helper/UrlMask.cs`.

## Uninstall

1. Remove URL Mask in `chrome://extensions`.
2. Run this in PowerShell:

```powershell
Remove-Item "$env:LOCALAPPDATA\URL-Mask" -Recurse
Remove-Item "HKCU:\Software\Google\Chrome\NativeMessagingHosts\urlmask.helper"
```

## Author

URL Mask is made by [HD Works](https://hdworks.de).

## Publish

`build.ps1` creates the store package and the helper download in `dist`. The texts, images and steps for the Chrome Web Store are in `store`. The privacy policy is in [PRIVACY.md](PRIVACY.md).
