# Script Map — Tower Defense RK2 (`gmdev`)

Краткая карта архитектуры для защиты проекта (Assignments 10–13).

## Архитектурная схема

```mermaid
flowchart TD
    subgraph Persistent["DontDestroyOnLoad (MainMenu → Gameplay)"]
        SM["SaveManager (save.json)"]
        AM["AudioManager (AudioMixer + Crossfade)"]
    end

    subgraph Data["ScriptableObjects (0 магических чисел)"]
        GC["GameConfig"]
        TD["TowerData (3 уровня)"]
        ED["EnemyData"]
        WS["WaveSetData"]
        LD["LevelData (3 уровня)"]
        PD["PlayerData"]
        BD["BuildingData"]
    end

    subgraph Core["Gameplay Core"]
        LL["LevelLoader (стены, слоты, NavMesh)"]
        GM["GameManager (Gold, BaseHP, GameState)"]
        SS["SlotSelector (New Input System)"]
        BS["BuildSlot (Build / Upgrade / Sell)"]
        PC["PlayerController (инженер)"]
        CF["CameraFollow"]
    end

    subgraph Combat["Towers & Enemies (FSM)"]
        TW["Tower (First / Strongest / Closest)"]
        PR["Projectile (урон + замедление)"]
        RI["RangeIndicator (круг радиуса)"]
        WSP["WaveSpawner (досрочный вызов)"]
        BLD["DrillBuilding / PowerPlantBuilding / BarricadeWall"]
        EB["EnemyBase (NavMeshAgent + HP + Slow)"]
        RE["RunnerEnemy"]
        TE["TankEnemy"]
        FM["FrostMageEnemy (Raycast + стена)"]
    end

    subgraph JuiceUI["Juice (A13) & UI"]
        JM["JuiceManager (6 VFX + Volume)"]
        HF["HitFlash (Shader Graph + MPB)"]
        CS["CameraShake"]
        HS["HitStop (safe timeScale)"]
        HUD["HudUI + BuildPanelUI + FpsCounterUI"]
    end

    SM --> LL
    SM --> AM
    LD --> LL
    WS --> WSP
    GC --> GM
    TD --> TW
    ED --> EB
    PD --> PC
    BD --> BLD

    LL --> GM
    SS --> BS
    BS --> TW
    BS --> BLD
    PC --> BLD
    PC --> TW
    PC --> CF
    CS --> CF
    TW --> PR
    TW --> RI
    WSP --> EB
    EB <|-- RE
    EB <|-- TE
    EB <|-- FM
    FM -->|Freeze| TW
    PR -->|Damage/Slow| EB

    EB --> HF
    EB --> JM
    GM --> JM
    BS --> JM
    JM --> CS
    JM --> HS
    GM --> HUD
    WSP --> HUD
    BS --> HUD
```

## Runtime-скрипты

| Папка | Скрипт | Роль |
|---|---|---|
| `Data` | `GameConfig` | Глобальный баланс (процент возврата при продаже `0.7`, дефолты) |
| `Data` | `TowerData` | Уровни башен `1→2→3` (стоимость, урон, скорость, радиус, slow, масштаб) |
| `Data` | `EnemyData` | Параметры врагов (HP, скорость, награда, wind-up, щит, конус обзора Мага) |
| `Data` | `WaveSetData` | Набор волн уровня (`WaveDefinition[]` и `WaveEntry[]`) |
| `Data` | `LevelData` | Стены, строительные и рудные слоты, спавн, база, волны |
| `Data` | `PlayerData`, `BuildingData`, `AdsConfig` | Параметры инженера и его ауры, стоимость построек, настройки AdMob |
| `Save` | `SaveData` | Сериализуемая структура `save.json` (уровни, лучший HP базы, звёзды, громкость, Juice, язык) |
| `Save` | `SaveManager` | Чтение и запись `save.json`, разблокировка уровней, расчёт и хранение лучших звёзд |
| `Audio` | `AudioManager` | `AudioMixer` (dB `Log10*20`), снапшоты `Normal/Paused`, кроссфейд, пул SFX |
| `Core` | `GameManager` | Руда, HP базы, скорость 1x/2x, игровая пауза и пауза улучшения, результаты уровня |
| `Core` | `LevelLoader` | Динамическая сборка геометрии уровня и пересчет `NavMeshSurface` |
| `Core` | `BuildSlot` | Башни и постройки на обычных и рудных слотах, улучшение и продажа |
| `Core` | `PlayerController`, `CameraFollow` | Ввод, рывок, бластер, возрождение, аура ремонта и оттаивания, сопровождение камеры |
| `Core` | `SlotSelector` | Клик/тач через `Pointer.current` + `EventSystem.RaycastAll` |
| `Core` | `LocalizationManager` | Трёхъязычная локализация (`en`/`ru`/`kz`), 48+ ключей, событие `OnLanguageChanged` |
| `Core` | `PrefabPoolManager` | Общий пул объектов (`Stack<GameObject>`) для снарядов и префабов VFX |
| `Ads` | `AdsManager` | Google AdMob (тестовые ID): Banner, Interstitial (`30с` CD), Rewarded (`+100 Ore`, `Revive +5 HP`) |
| `Towers` | `Tower` | Режимы `First` / `Strongest` / `Closest`, стрельба, уровни модели и заморозка |
| `Towers` | `BuildingBase`, `DrillBuilding`, `PowerPlantBuilding`, `BarricadeWall` | Добыча руды, ускорение в радиусе, баррикада и ручной ремонт |
| `Towers` | `Projectile` | Полет к цели, нанесение урона и замедления |
| `Towers` | `RangeIndicator` | Отрисовка точного мирового радиуса атаки через `LineRenderer` |
| `Enemies` | `EnemyBase` | Базовый класс на `NavMeshAgent`, HP, замедление, `DistanceTraveled`, события |
| `Enemies` | `RunnerEnemy` | FSM 4 состояния: `Move → WindUp (0.5с) → Attack → Cooldown` |
| `Enemies` | `TankEnemy` | FSM 6 состояний: `ShieldWindUp (0.5с) → ShieldedMove (3с, -70% урона)` |
| `Enemies` | `FrostMageEnemy` | FSM 6 состояний: радиус + угол `±60°` + `Raycast` (стены) + экран → Freeze `0.8с` |
| `Enemies` | `WaveSpawner` | Спавн волн, таймер между волнами, досрочный вызов с бонусом руды |
| `VFX` | `JuiceManager` | Управление 6 префабами частиц, `Volume`, `CameraShake`, `HitStop`, тумблером |
| `VFX` | `HitFlash` | Белая вспышка при уроне через `MaterialPropertyBlock` (`SG_HitFlash`) |
| `VFX` | `CameraShake` | Затухающее смещение на `unscaledDeltaTime`, которое добавляет `CameraFollow` |
| `VFX` | `HitStop` | Микропауза с учётом игровых пауз и восстановлением выбранной скорости через `GameManager` |
| `VFX` | `PooledParticleAutoReturn` | Автоматический возврат частиц VFX обратно в `PrefabPoolManager` |
| `UI` | `MainMenuUI`, `AudioSettingsUI` | Выбор уровня, лучшие звёзды, подтверждение сброса, слайдеры громкости, язык, Privacy |
| `UI` | `HudUI`, `BuildPanelUI` | Скорость, волны, сводка победы, выбор постройки, режим цели и ручной ремонт |
| `UI` | `SafeAreaPanel`, `VirtualJoystick`, `HoldActionButton`, `UpgradePreviewModalUI` | Safe area, мобильное управление и окно улучшения с 3D-превью |
| `UI` | `DamagePopup`, `EnemyHealthBar`, `FpsCounterUI`, `LocalizedText` | Всплывающий урон, HP врагов, счётчик FPS и авто-обновление локализованного текста |

## Editor (CoreCraft)

- `Stage7CoreCraftHeroSetup` готовит меню, мобильный HUD и героя.
- `Stage8CoreCraftStep3Setup` добавляет здания, рудные слоты и окно улучшения.
- `Stage9CanyonEnvironmentSetup` настраивает каньон, NavMesh, резервный `SaveManager` и мобильный джойстик.
- `Stage10CoreCraftPolishSetup` привязывает новые поля `HudUI` и `BuildPanelUI`, сохраняет дефолты ауры в `PlayerData.asset` и обе сцены.
- `Stage10ReleaseStyleBSetup` применяет Style B спрайты и материалы, собирает `CoreCraft_Bold_SDF`, настраивает `AdsConfig` и собирает релизные `.apk`/`.aab`.

## Соответствие требованиям курса (A10–A15)
- **A10:** `EnemyBase` + 3 наследника (`RunnerEnemy`, `TankEnemy`, `FrostMageEnemy`), FSM 4–6 состояний, `Physics.Raycast` по слою `Wall` + угол + `IsOnScreen()`, `NavMeshAgent`, видимый и слышимый wind-up `0.5–0.7 с`.
- **A11:** 0 магических чисел баланса, 3 `LevelData` в одной сцене `Gameplay.unity`, `save.json` через `JsonUtility` + `try/catch` в `Application.persistentDataPath`, автосейв после уровня/настроек/`OnApplicationPause(true)`, `Reset Progress` с подтверждением.
- **A12:** `MainAudioMixer` (`Master`, `Music`, `SFX`, снапшоты `Normal` и `Paused` с Lowpass), 14 SFX с pitch `0.92–1.08`, 2 трека музыки с кроссфейдом (`DontDestroyOnLoad`), слайдеры в дБ (`Log10 * 20`), лицензии в `README.md`.
- **A13:** Частицы на 6 событиях, URP Shader Graph `SG_HitFlash` через `MaterialPropertyBlock`, `GlobalVolume` (`Bloom`, `ColorAdjustments`, `Vignette`), `CameraShake`, `HitStop` `0.05 с`, переключатель `Juice: ON/OFF`, счетчик `FPS`.
- **A14:** 36 Low-Poly Blender `.fbx` моделей (3 тира эволюции), Style B UI + `SafeAreaPanel`, `PrefabPoolManager` + `PooledParticleAutoReturn`, трёхъязычная локализация `EN/RU/KZ` с `CoreCraft_Bold_SDF` (казахские глифы `Ә Ғ Қ Ң Ө Ұ Ү Һ І`).
- **A15:** `AdsManager` + `AdsConfig` (Google AdMob тестовые ID для Banner/Interstitial/Rewarded), `CoreCraft_Store_Page_Draft.pdf`, `privacy-policy.html`, итоговые `CoreCraft_Release_v1.0.apk` и `.aab` с фиксом `UnityPlayerGameActivity` в `AndroidManifest.xml`.
