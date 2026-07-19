# Shadow Swap

Implementasi Unity 2D dari Game Design Document "Shadow Swap" (2D Puzzle Stealth Platformer).

## Requirement

- Unity **6000.0.32f1**
- Template kosong 2D (URP akan otomatis terpasang lewat `Packages/manifest.json` saat project pertama kali dibuka)

## Cara membuka project

1. Buka Unity Hub, pilih **Add**, arahkan ke folder `ShadowSwap` ini.
2. Buka dengan editor versi **6000.0.32f1**. Tunggu Package Manager selesai mengunduh paket (URP, 2D Tilemap, dsb).
3. Setelah project terbuka, di menu bar klik:
   **Shadow Swap > Setup > Generate All Scenes**
   Ini akan otomatis membuat `Assets/Scenes/MainMenu.unity` dan `Assets/Scenes/Level1.unity`, lengkap dengan:
   - Physical Body & Shadow Body dengan swap control
   - Main menu (Start/Quit) dan pause menu (Resume/Restart/Quit to Menu)
   - Loading screen reusable
   - UI avatar karakter aktif di kiri atas
   - Global Volume overlay untuk kontras warna saat swap
   - Level 1 sesuai alur di GDD: vent, laser, tombol tangga, tangga, tombol heavy door, key card, exit door
4. (Opsional) Jika Graphics Settings belum menunjuk ke URP Asset, buat lewat
   **Assets > Create > Rendering > URP Asset (with 2D Renderer)** lalu assign di
   **Edit > Project Settings > Graphics**.

## Build otomatis

Menu **Shadow Swap > Build** berisi:
- **Windows (Development)** — build development + debugging
- **Windows (Release)** — build rilis
- **Windows And Run** — build lalu langsung dijalankan
- **Linux (Release)** / **macOS (Release)**
- **Open Build Folder** — membuka folder hasil build

Semua build otomatis mengambil daftar scene dari Build Settings (sudah didaftarkan otomatis oleh **Generate All Scenes**) dan disimpan ke folder `Builds/` di root project.

## Struktur Script

- `Assets/Scripts/Core` — GameManager, SceneLoader, AudioManager, LevelFlowController, physics layer setup
- `Assets/Scripts/Player` — Movement, Physical/Shadow body, swap controller, kamera
- `Assets/Scripts/Interactables` — Key card, tombol, tuas, pintu berat, pintu terkunci, exit door, checkpoint, mekanisme tangga
- `Assets/Scripts/Hazards` — Laser, jebakan, kamera keamanan, alarm, vent sempit
- `Assets/Scripts/UI` — Main menu, pause menu, loading screen, avatar UI, efek hover tombol
- `Assets/Scripts/Effects` — Efek swap, overlay Global Volume, transisi fade scene
- `Assets/Editor` — Generator scene otomatis dan build otomatis

Layout Level 1 yang dibuat otomatis adalah contoh yang sudah fungsional sesuai alur di GDD;
silakan sesuaikan lagi posisi tile/objek secara visual di Editor sesuai selera level design.
