# CoreCraft — Base Defense & Factory (`gmdev`)

3D Hybrid Tower Defense + Factory Economy + Playable 3D Engineer Hero для Android (Landscape) на **Unity 6000.6.7f1** (Universal 3D / URP).  
**Package ID:** `com.corecraft.defense` · **Version:** `1.0.0` · **Языки:** English / Русский / Қазақша

## Стек и требования
- **Движок:** Unity `6000.6.7f1` (URP) — рекомендуется ставить одинаковую версию на Windows и Mac.
- **Платформа:** Android (APK & AAB), ориентация Landscape, цель 30+ FPS.
- **Ввод:** Unity New Input System + мобильный `VirtualJoystick` & `SafeAreaPanel`.
- **Навигация:** AI Navigation (`NavMeshSurface` + `NavMeshAgent`).
- **Монетизация и полиш (W14–15):** Style B UI, 36 Blender `.fbx` моделей, `PrefabPoolManager`, локализация EN/RU/KZ (`CoreCraft_Bold_SDF`), Google AdMob (тестовые ID).
- **Архитектура и правила:** [PROJECT_SPEC.md](PROJECT_SPEC.md), [SCRIPT_MAP.md](SCRIPT_MAP.md), [unity-architect.md](unity-architect.md), [DECISIONS.md](DECISIONS.md).

## Пакет для сдачи и защиты (`Release_W14_15/`)
- `CoreCraft_Release_v1.0.apk` и `CoreCraft_Release_v1.0.aab` — финальные релизные сборки Android (с фиксом `UnityPlayerGameActivity` в `AndroidManifest.xml`).
- `CoreCraft_W14_15_Project.zip` — чистый архив исходников проекта (`Assets/`, `Packages/`, `ProjectSettings/`, документация).
- `CoreCraft_W14_15_Defense_Report.pdf` — 2-страничный отчёт проверки и чексуммы (W14–15).
- `CoreCraft_Defense_Presentation.pdf` — презентация защиты курса (Assignments 8–15).
- `CoreCraft_Store_Page_Draft.pdf`, `privacy-policy.html`, `StoreAssets/` — материалы страницы Google Play.

## Синхронизация Windows ↔ Mac (Git)
- В корне настроены `.gitignore` (исключены `Library/`, `UserSettings/`, `Temp/`, `Logs/`, `.utmp/`, сборки) и `.gitattributes` (единый `eol=lf` для текстовых файлов и ассетов Unity).
- На втором ПК (Mac): `git pull` → в Unity Hub выбрать **Add → Add project from disk** → указать папку `gmdev` (Unity сама пересоберет `Library/`).

## Структура `Assets/_Game`
- `Art/` (`Fonts`, `Materials`, `Models`, `Shaders`, `Store`, `UI_StyleB`)
- `Audio/` (`Mixer`, `Music`, `SFX`)
- `Data/` (`Towers`, `Enemies`, `Levels`, `AdsConfig`, `PlayerData`, `Building_*`) — `ScriptableObject`
- `Prefabs/` (`Towers`, `Enemies`, `Projectiles`, `VFX`, `UI`)
- `Scenes/` (`MainMenu.unity`, `Gameplay.unity`)
- `Scripts/` (`Ads`, `Audio`, `Core`, `Data`, `Editor`, `Enemies`, `Save`, `Towers`, `UI`, `VFX`)

## Audio Sources & Licenses (A12)
Все 16 аудиофайлов (2 музыкальных трека + 14 SFX) сгенерированы процедурным PCM-синтезом специально для данного проекта (`22050 Hz, 16-bit mono WAV`).

| Файл | Назначение | Источник / Формат | Лицензия |
|---|---|---|---|
| `Assets/_Game/Audio/Music/Music_Menu.wav` | Фоновая музыка главного меню (8 с луп) | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/Music/Music_Battle.wav` | Фоновая музыка боя (8 с луп) | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Build.wav` | Постройка башни | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Upgrade.wav` | Улучшение башни | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Sell.wav` | Продажа башни | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Shoot_Gunner.wav` | Выстрел Gunner | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Shoot_Sniper.wav` | Выстрел Sniper | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Shoot_Slow.wav` | Выстрел Slow | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Hit.wav` | Попадание по врагу | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Pickup.wav` | Начисление золота за убийство | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_WindUp.wav` | Wind-up врагов перед атакой/способностью | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Death.wav` | Смерть врага | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Freeze.wav` | Заморозка башни Магом | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_UIClick.wav` | Клик по UI-кнопкам | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Win.wav` | Победа на уровне | Авторский синтез (Python PCM WAV) | CC0 1.0 |
| `Assets/_Game/Audio/SFX/SFX_Lose.wav` | Поражение на уровне | Авторский синтез (Python PCM WAV) | CC0 1.0 |
