# Шпаргалка для записи видео и защиты (Weeks 14–15) — CoreCraft

> Этот файл — твоя личная шпаргалка в папке `Presentation/` (он **не** добавлен в `Release_W14_15/`).

---

## 1. План записи демо-видео (60–90 секунд)

Снимай одним дублем (в Unity Editor или с экрана Android-устройства):

1. **0:00–0:15 — Главное меню и локализация (W14):**
   - Открой `MainMenu.unity` (или экран меню на телефоне).
   - Покажи кнопку **`ПОЛИТИКА` / `PRIVACY POLICY` / `ҚҰПИЯЛЫҚ`**.
   - Покликай переключатель **`EN` → `RU` → `KZ`**: покажи, что весь интерфейс переводится мгновенно, а казахские буквы (`Ә Ғ Қ Ң Ө Ұ Ү Һ І`) отображаются без квадратиков `□`.
   - Нажми **Play / Играть** на **Sector 1**.

2. **0:15–0:40 — Геймплей, Style B UI, 3D-модели и апгрейды (W14):**
   - Покажи каньон, компактный pill-HUD (`HP`, `Core`, `Ore`, `Wave`, `FX: ON`, `Pause`) и счётчик **FPS**.
   - Подвигай 3D-героя джойстиком, нажми **Dash** и **Fire**.
   - Построй **Ore Drill** на жёлтой рудной точке, **Power Node** и **Gunner**.
   - Открой апгрейд турели → покажи **3D Upgrade Preview** (сравнение моделей `Lv.1 → Lv.2`) и подтверди улучшение (видна смена 3D-модели).

3. **0:40–1:05 — Бой, Juice, Pooling и AdMob (W14 + W15):**
   - Запусти волну (или нажми **Next Wave**). Покажи стрельбу, партиклы и вспышки урона (работают через `PrefabPoolManager` и `SG_HitFlash`).
   - Нажми кнопку **`+100 ORE (AD)`** → покажи тестовый оверлей **Rewarded Ad** с тестовым Unit ID Google, дождись таймера и получи `+100 Ore`.
   - Нажми **Pause** → покажи окно паузы (звук приглушается через Lowpass-снапшот `Paused`) и вернись в игру.

4. **1:05–1:20 — Финал видео (W15):**
   - Покажи на телефоне запуск установленного `CoreCraft_Release_v1.0.apk` (иконка и старт без вылета благодаря фиксу `UnityPlayerGameActivity`), либо покажи папку `Release_W14_15/` с APK/AAB, Store Page Draft PDF и `privacy-policy.html`.

---

## 2. Короткий рассказ для преподавателя (2–3 минуты)

### Week 14 — Visual Polish, 3D Assets, Pooling & Localization
- Заменил примитивы на **36 кастомных Low-Poly моделей (`.fbx`)** из Blender: по 3 визуальных уровня (`Lv1–Lv3`) для 3 турелей (`Gunner`, `Sniper`, `Cryo`) и 3 построек (`Drill`, `Power Node`, `Barricade`), плюс 3D-герой `Hero_Engineer`, 3 врага и 7 объектов окружения каньона.
- Перевёл интерфейс в **Style B** (мультяшные 9-sliced панели и кнопки, компактный pill-HUD, `SafeAreaPanel` для мобильных экранов).
- Внедрил **Object Pooling** (`PrefabPoolManager.cs` + `PooledParticleAutoReturn.cs`), чтобы снаряды и эффекты VFX переиспользовались через `Stack<GameObject>` без спайков Garbage Collector на Android.
- Сделал **трёхъязычную локализацию (`EN / RU / KZ`)** через `LocalizationManager.cs` (48+ ключей, событие `OnLanguageChanged`, сохранение в `save.json`) и сгенерировал кастомный шрифт `CoreCraft_Bold_SDF.asset` с полным покрытием казахских символов (`Ә Ғ Қ Ң Ө Ұ Ү Һ І`).

### Week 15 — Monetization, Store Readiness & Android Build
- Интегрировал **Google AdMob** (`AdsManager.cs` + `AdsConfig.asset`) с официальными тестовыми ID Google: Banner, Interstitial (`30s` cooldown) и Rewarded (`+100 Ore` или `Revive +5 Core HP`, награда начисляется строго в callback завершения рекламы).
- Подготовил полный пакет публикации для Google Play: `CoreCraft_Store_Page_Draft.pdf` (описания EN/RU/KZ, иконка `512×512`, Feature Graphic `1024×500`, скриншоты) и `privacy-policy.html` (описание локального `save.json`, тестовых ID AdMob и кнопки `Reset Progress`).
- Собрал и проверил релизные **`CoreCraft_Release_v1.0.apk`** и **`CoreCraft_Release_v1.0.aab`**, исправив в коммите `bba4900` манифест `AndroidManifest.xml` под `UnityPlayerGameActivity` в Unity 6, чтобы игра корректно отображалась в лаунчере и запускалась на устройстве.

---

## 3. Топ-8 вопросов преподавателя и готовые ответы

1. **Зачем нужен `PrefabPoolManager`?**
   > На мобильных устройствах частые `Instantiate`/`Destroy` для пуль и частиц вызывают аллокации и фризы от Garbage Collector. Пул хранит неактивные объекты в `Stack<GameObject>` по префабу и переиспользует их через `SetActive`.

2. **Как работает переключение языков без перезагрузки сцены?**
   > `LocalizationManager.SetLanguage(code)` сохраняет выбранный код в `save.json` и вызывает событие `OnLanguageChanged`. Все компоненты `LocalizedText` и динамические HUD/Ad-элементы подписаны на него и обновляются мгновенно.

3. **Почему на казахском языке нет «квадратиков» (`□`)?**
   > Дефолтный TMP-шрифт `LiberationSans SDF` не содержит казахских глифов. Я подключил `CoreCraft_Bold.ttf` и сгенерировал `CoreCraft_Bold_SDF.asset` с буквами `Ә Ғ Қ Ң Ө Ұ Ү Һ І`.

4. **Настоящие ли ID рекламы используются в проекте?**
   > Нет, для защиты и тестирования используются официальные тестовые App ID и Ad Unit ID от Google AdMob (прописаны в `AndroidManifest.xml` и `AdsConfig.asset`), чтобы не нарушать правила AdMob.

5. **Где гарантируется, что игрок получит бонус только за досмотренную рекламу?**
   > В `AdsManager.ShowRewarded(onRewarded, onClosed)` вызов `onRewarded` происходит только после завершения таймера и нажатия кнопки получения награды, а не при простом открытии окна.

6. **Зачем собирать и `.apk`, и `.aab`?**
   > `.apk` нужен для прямой установки и тестирования на телефоне, а `.aab` (Android App Bundle) — обязательный формат публикации в Google Play.

7. **Что за проблема была с запуском на Android в Unity 6?**
   > При кастомном `AndroidManifest.xml` нужно явно указывать `com.unity3d.player.UnityPlayerGameActivity`, тему `BaseUnityGameActivityTheme`, `libgame` и `MAIN/LAUNCHER` intent-filter (исправлено в коммите `bba4900`).

8. **Где и как сохраняется прогресс игрока?**
   > В `Application.persistentDataPath/save.json` через `SaveManager` и `JsonUtility` с `try/catch` и безопасным откатом на `SaveData.CreateDefault()`. Сохраняются открытые уровни, звёзды (1–3★), лучший HP/счёт, громкость, `Juice` и язык.

---

## 4. Чеклист файлов для загрузки (папка `Release_W14_15/`)

- [ ] `CoreCraft_Release_v1.0.apk` — Android APK
- [ ] `CoreCraft_Release_v1.0.aab` — Android App Bundle
- [ ] `CoreCraft_W14_15_Project.zip` — чистый архив проекта (`Assets/`, `Packages/`, `ProjectSettings/`, документация)
- [ ] `CoreCraft_W14_15_Defense_Report.pdf` — 2-страничный отчёт проверки и чексуммы
- [ ] `CoreCraft_Defense_Presentation.pdf` — презентация (14 слайдов, A8–A15)
- [ ] `CoreCraft_Store_Page_Draft.pdf` — макет страницы магазина
- [ ] `privacy-policy.html` — политика конфиденциальности
- [ ] `StoreAssets/` — иконка `512×512`, Feature Graphic `1024×500` и 2 скриншота
- [ ] *(Добавишь сам после записи)* — твоё демо-видео
