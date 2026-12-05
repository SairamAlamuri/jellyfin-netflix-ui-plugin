# 🎬 Netflix UI Theme Plugin for Jellyfin

A lightweight, native Jellyfin plugin that automatically applies a configurable Netflix-inspired dark theme (`#141414`), custom accent colors, and smooth hover-zoom cards across your web interface—with zero manual CSS editing required.

---

## ✨ Features

- **🌑 Authentic Netflix Dark UI:** Transforms the default Jellyfin interface with a deep charcoal (`#141414`) background, clean typography, and cinematic media rows.
- **🎨 Configurable Accent Colors:** Customize highlight colors and UI accents directly from the plugin settings page to match your personal style.
- **🔍 Smooth Hover-Zoom Cards:** Adds fluid scale transitions and subtle elevation effects when hovering over movie and show posters.
- **⚡ Zero Manual CSS Required:** Automatically injects and manages theme styles on the fly—no need to paste custom CSS snippets into General Settings.
- **🔌 Auto-Enabled Out of the Box:** Activates immediately upon installation and server restart, with one-click updates via **Save & Apply Theme**.

---

## 🚀 Installation

### Option 1: Via Jellyfin Plugin Repository (Recommended)

1. Open your Jellyfin web interface and navigate to **Dashboard > Plugins > Repositories**.
2. Click the **`+`** button to add a new repository:
   - **Repository Name:** `Sairam's Jellyfin Plugins` *(or any name you prefer)*
   - **Repository URL:**
     ```text
     [https://raw.githubusercontent.com/SairamAlamuri/jellyfin-netflix-ui-plugin/main/manifest.json](https://raw.githubusercontent.com/SairamAlamuri/jellyfin-netflix-ui-plugin/main/manifest.json)
     ```
3. Click **Save**, then switch to the **Catalog** tab at the top.
4. Locate **Netflix UI Theme**, click **Install**, and **Restart** Jellyfin when prompted.

### Option 2: Manual Installation

1. Download the latest release `.zip` from the [Releases](https://github.com/SairamAlamuri/jellyfin-netflix-ui-plugin/releases) page.
2. Extract the contents into a `JellyfinNetflixUi` folder inside your Jellyfin server's `plugins` directory:
   - **Windows:** `C:\ProgramData\Jellyfin\Server\plugins\JellyfinNetflixUi\`
   - **Linux:**
