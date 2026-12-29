<div align="center">
  <img src="assets/letab-logo.png" alt="LeTab Logo" width="160" />
  <h1>LeTab</h1>
  <p><strong>A clean, distraction-free Windows desktop viewer for guitar tab images</strong></p>

  <p>
    <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20(x64)-181B20?style=flat-square&labelColor=F5C518" alt="Windows" />
    <img src="https://img.shields.io/badge/.NET%20Framework-4.8-181B20?style=flat-square&labelColor=F5C518" alt=".NET Framework 4.8" />
    <img src="https://img.shields.io/badge/Format-.ltab-181B20?style=flat-square&labelColor=F5C518" alt=".ltab" />
    <img src="https://img.shields.io/badge/Version-1.0.0-181B20?style=flat-square&labelColor=F5C518" alt="v1.0.0" />
  </p>
</div>

---

## What is LeTab?

**LeTab** is a lightweight Windows desktop application designed for viewing guitar tab photos and exported images without any editing clutter.

Import multiple tab pages at once, view them side by side, manage page order from the right preview panel, and save everything inside a single portable **`.ltab`** project file with embedded images.

> **Core principle:** LeTab is strictly a **viewer** — no tab/score editing, annotations, drawing, or audio playback.

---

## Screenshots

### Welcome Screen
![LeTab Welcome Screen](docs/screenshots/welcome.png)

### Viewer Screen (3 Pages + Right Preview Panel)
![LeTab Viewer Screen](docs/screenshots/viewer.png)

### Last Page Group (No Empty Slots)
![LeTab Last Group](docs/screenshots/viewer-end.png)

---

## Features

- **Batch image import:** Supports `JPG`, `PNG`, `WEBP`, `BMP`, `GIF` (first frame), and `TIFF` *(HEIC/HEIF/JXL work when Windows codecs are installed; PDF is not supported in v1.0)*.
- **Import order check:** When importing multiple images, a reorder dialog lets you verify or adjust page order using buttons or drag-and-drop.
- **Smart image processing:**
  - Applies EXIF orientation directly to pixels.
  - Downscales images exceeding A4 / 300 DPI (`2480 × 3508` portrait / `3508 × 2480` landscape) while preserving aspect ratio.
  - Never upscales smaller images and never modifies your original files.
- **Side-by-side viewing:** Display **1–4 pages** at once (default: **3**).
- **Smooth navigation:**
  - **First / Previous / Next / Last** buttons.
  - Configurable page step: **1**, **2 (Default)**, **3**, and **Reset to default**.
  - The final group never leaves empty slots (e.g., in a 10-page project with 3 visible pages, the last group shows `8, 9, 10`).
  - Clicking any thumbnail sets it as the first visible page (clamped at the end).
- **Collapsible "Tabs" preview panel:**
  - Highlights currently visible pages with a `#F5C518` yellow frame.
  - Three-dot `⋮` menu on each thumbnail: **Move Up**, **Move Down**, and **Delete** (with confirmation).
  - Toggle button in the top bar (**Hide Panel / Show Panel**) expands the viewer across the full window.
- **Zoom & pan:** Cursor-anchored mouse wheel zoom, left-click drag panning when zoomed in, and double-click to reset back to fit-to-area.
- **Portable `.ltab` project files:** Images are embedded inside a ZIP-based container, so projects keep working even if the original image files are moved or deleted. Uses atomic saves to prevent file corruption.
- **Unsaved changes guard:** Prompts **Save / Continue without saving / Cancel** before closing or switching projects with unsaved edits.
- **Persistent settings:** Visible page count, step size, and language are saved in `%APPDATA%\LeTab\settings.json`.
- **Multi-language support (13 languages):** `English`, `Türkçe`, `Español`, `Deutsch`, `Français`, `Italiano`, `Português`, `Русский`, `日本語`, `한국어`, `中文 (简体)`, `Polski`, `Nederlands` *(translations made with AI)*. Switch anytime via **Settings → Language**.

---

## Installation (Windows)

### Option 1 — Setup Wizard (Recommended)
1. Download `LeTab-Setup.exe` from the [Releases](https://github.com/Hipatupon/LeTab/releases) page.
2. Run the installer and follow the steps:
   - Opens in **English** by default with a **Language** selector for all 13 languages *(translations made with AI)*. Your chosen language is automatically saved to LeTab.
   - Default install location: `%LOCALAPPDATA%\Programs\LeTab` *(no administrator rights required)*.
   - Optional desktop shortcut, Start menu shortcut, and `.ltab` file association.
3. Uninstall anytime via **Windows Settings → Apps** or the **Uninstall LeTab** Start menu shortcut. *(Your saved `.ltab` projects are never deleted.)*

### Option 2 — Portable
Run `bin/Release/LeTab.exe` directly — no external DLLs or extra runtime installs required (Windows 10/11 includes `.NET Framework 4.8`).

> To register `.ltab` file association manually for the portable version, run `register-ltab.ps1` (use `-Unregister` to remove).

---

## Keyboard Shortcuts

| Shortcut | Action |
| --- | --- |
| `Ctrl + N` | New Tab (start project from images) |
| `Ctrl + I` | Load Tabs (add images to current project) |
| `Ctrl + O` | Open Tab (open `.ltab` project) |
| `Ctrl + S` | Save Tab |
| `Ctrl + Shift + S` | Save As |
| `←` / `→` | Previous / Next |
| `Home` / `End` | Go to first / last page |

---

## `.ltab` File Format

`.ltab` files are ZIP-based containers:

```text
example.ltab
├── manifest.json
└── images/
    ├── 0001.jpg
    ├── 0002.png
    └── 0003.jpg
```

```json
{
  "format": "LeTab",
  "format_version": 1,
  "project_name": "Acoustic Piece",
  "pages": [
    {
      "id": "unique-page-id",
      "image": "images/0001.jpg",
      "width": 2339,
      "height": 3508,
      "original_name": "tab-1.png"
    }
  ],
  "session": {
    "first_visible_index": 0
  }
}
```

---

## Building from Source

Requirements: Windows 10/11 (`.NET Framework 4.8` and `MSBuild.exe` are built in — no extra SDK needed).

```powershell
# 1. Build the application (regenerates icon if the logo changed)
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release

# 2. Run automated tests
powershell -ExecutionPolicy Bypass -File .\tests\RunTests.ps1

# 3. Build the standalone installer for GitHub Releases (dist\LeTab-Setup.exe)
powershell -ExecutionPolicy Bypass -File .\installer\build-installer.ps1
```

An optional Inno Setup script is also provided at `installer/LeTab.iss`.

---

## Project Structure

```text
LeTab/
├── assets/                 # App logo (letab-logo.png) and icon (letab.ico)
├── docs/screenshots/       # README screenshots
├── installer/              # Standalone Windows setup wizard + Inno Setup script
├── src/
│   ├── Models/             # Project, PageItem, AppSettings
│   ├── Services/           # ImageService, NavigationController, ProjectSerializer, ProjectManager, SettingsManager, Localization
│   └── UI/                 # DarkTheme, MainWindow, PageViewport, ImportOrderDialog
├── tests/                  # Automated unit and visual render tests
├── build.ps1               # One-command build script
├── generate-icon.ps1       # Generates multi-size .ico from the logo
├── register-ltab.ps1       # Optional .ltab file association script
└── LeTab.csproj
```

---

## Notes

- `WEBP` and `HEIC` support depends on installed Windows WIC codecs; missing codecs produce a clear error message instead of crashing.
- PDF import, audio playback, and tab editing are intentionally out of scope for v1.0.

---

<div align="center">
  Made by <a href="https://github.com/Hipatupon">Hipatupon</a>
</div>
