# Netflix UI Theme Plugin for Jellyfin

A native Jellyfin plugin that serves a configurable Netflix-inspired dark theme (#141414), custom accent colors, and smooth hover-zoom cards right from your Jellyfin server.

## Installation

1. Open **Dashboard > Plugins > Repositories** and click **+**.
2. Add the repository URL: `https://raw.githubusercontent.com/SairamAlamuri/jellyfin-netflix-ui-plugin/main/manifest.json`
3. Go to **Available**, install **Netflix UI Theme**, and **Restart** Jellyfin.
4. Activate the theme by adding `@import url("/NetflixUi/theme.css");` once under **Dashboard > General > Custom CSS**.
