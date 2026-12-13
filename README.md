<h1 align="center">
  <img src="docs/assets/logo.svg" alt="URL-Mask. Cover sensitive URLs and Tabs" width="340">
</h1>

**A privacy mask for Chrome on Windows.** One click, and nobody watching your screen share can see which page is open.

URL Mask covers the address bar and the tab titles in Chrome while you keep working as usual: clicking, typing and dragging still work. The bars match your toolbar, or you choose your own color, text and tab names. It applies only to the Chrome profile in which you turn it on.

![Before and after: the address and the tab titles are covered](store/images/screenshot-2-en.png)

> **Before you share:** everything is covered only while the icon shows a green **ON**. Do not enter passwords while the mask is on, because you cannot see the address yourself. Some places [stay visible](docs/guide.md#what-stays-visible), such as the window title in the taskbar.

## Documentation

| Document | For | What's inside |
| --- | --- | --- |
| [User guide](docs/guide.md) | Everyone | Install, update, use, Chrome profiles, customize, what stays visible, uninstall |
| [Privacy policy](PRIVACY.md) | Everyone | What is stored, what the extension and the helper do |
| [Helper notes](helper/README.txt) | Users of the store version | Installing and removing the Windows helper |
| [Store listing](store/LISTING.md) | Maintainers | Texts, images and steps for the Chrome Web Store |

## At a glance

![Your color, your text, your tab names](store/images/screenshot-3-en.png)

| Part | What it does | Built with |
| --- | --- | --- |
| Extension | Icon, popup, settings and the shortcut Alt+Shift+U | Manifest V3, plain JavaScript, German and English |
| Helper | Draws the bars over Chrome's address bar and tabs, only while the mask is on | C#, .NET Framework, Windows UI Automation |
| Connection | Passes settings and status between the two on the same PC | Chrome native messaging |
| Installer | Builds the helper from source, no administrator rights needed | PowerShell |

Requires Windows and Chrome 116 or later. Neither part connects to the internet.

## Repository layout

```text
.
├── README.md                  ← you are here
├── PRIVACY.md
├── Install.cmd                ← double-click to install
├── install.ps1                ← builds and registers the helper
├── build.ps1                  ← creates the store package and the helper download in dist/
├── extension/                 ← the Chrome extension
├── helper/
│   ├── UrlMask.cs             ← the Windows helper
│   └── README.txt             ← instructions shipped with the helper download
├── docs/
│   ├── guide.md               ← user guide
│   └── assets/logo.svg
└── store/                     ← Chrome Web Store texts and images
```

## Quick look

1. Double-click `Install.cmd`.
2. Open `chrome://extensions`, turn on **Developer mode**, click **Load unpacked** and paste the folder path. The installer has already copied it to your clipboard.
3. Click the URL Mask icon and flip the switch, or press **Alt+Shift+U**.

The [user guide](docs/guide.md) has the details.

## Author

URL Mask is made by [HD Works](https://hdworks.de).

## Licence

The project licence is not chosen yet.
