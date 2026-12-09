using System;
using System.Collections.Generic;
using TD.Save;
using UnityEngine;

namespace TD.Core
{
    [DefaultExecutionOrder(-95)]
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        public string CurrentLanguage { get; private set; } = "ru";
        public event Action OnLanguageChanged;

        private readonly Dictionary<string, Dictionary<string, string>> tables =
            new Dictionary<string, Dictionary<string, string>>
            {
                ["en"] = new Dictionary<string, string>
                {
                    ["menu.play"] = "PLAY",
                    ["menu.settings"] = "SETTINGS",
                    ["menu.reset"] = "RESET",
                    ["menu.quit"] = "QUIT",
                    ["menu.privacy"] = "PRIVACY POLICY",
                    ["menu.unlocked"] = "Unlocked",
                    ["menu.locked"] = "LOCKED",
                    ["menu.best_hp"] = "Best HP: {0}",
                    ["menu.best_score"] = "Best Score: {0}",
                    ["menu.reset_title"] = "RESET PROGRESS?",
                    ["menu.reset_yes"] = "YES, RESET",
                    ["menu.cancel"] = "CANCEL",
                    ["settings.title"] = "AUDIO & LANGUAGE",
                    ["settings.master"] = "Master",
                    ["settings.music"] = "Music",
                    ["settings.sfx"] = "SFX",
                    ["settings.close"] = "CLOSE",
                    ["hud.base"] = "Core: {0}",
                    ["hud.ore"] = "Ore: {0}",
                    ["hud.score"] = "Score: {0}",
                    ["hud.wave"] = "Wave {0}/{1}",
                    ["hud.juice_on"] = "FX: ON",
                    ["hud.juice_off"] = "FX: OFF",
                    ["hud.pause"] = "PAUSE",
                    ["hud.respawn"] = "RESPAWN {0:0}s",
                    ["hud.ad_ore"] = "+100 ORE (AD)",
                    ["hud.next_wave"] = "NEXT WAVE",
                    ["hud.fire"] = "FIRE",
                    ["hud.dash"] = "DASH",
                    ["pause.title"] = "PAUSED",
                    ["pause.resume"] = "RESUME",
                    ["pause.restart"] = "RESTART",
                    ["pause.menu"] = "MENU",
                    ["end.victory"] = "SECTOR SECURED!",
                    ["end.defeat"] = "CORE DESTROYED",
                    ["end.next"] = "NEXT SECTOR",
                    ["end.revive"] = "REVIVE +5 HP (AD)",
                    ["build.upgrade"] = "UPGRADE",
                    ["build.sell"] = "SELL",
                    ["build.max"] = "MAX",
                    ["build.preview_title"] = "{0}  Lv.{1} -> Lv.{2}",
                    ["build.current"] = "Current (Lv.{0})",
                    ["build.next"] = "Next (Lv.{0})",
                    ["build.confirm"] = "UPGRADE ({0}g)",
                    ["tower.Gunner"] = "Gunner",
                    ["tower.Sniper"] = "Sniper",
                    ["tower.Slow"] = "Cryo",
                    ["bld.Ore Drill"] = "Drill",
                    ["bld.Power Node"] = "Power",
                    ["bld.Barricade"] = "Wall",
                    ["level.Level 1: S-Curve"] = "Sector 1: Canyon",
                    ["level.Level 2: Twin Gates"] = "Sector 2: Gates",
                    ["level.Level 3: Citadel"] = "Sector 3: Citadel",
                    ["ads.banner"] = "SPONSORED  •  CoreCraft Defense",
                    ["ads.interstitial_title"] = "SPONSORED BREAK",
                    ["ads.interstitial_desc"] = "Thanks for playing CoreCraft!",
                    ["ads.rewarded_title"] = "BONUS REWARD",
                    ["ads.rewarded_desc"] = "Wait for the timer to claim your reward",
                    ["ads.ready"] = "Ready!",
                    ["ads.close_wait"] = "Closing in {0}s...",
                    ["ads.claim"] = "CLAIM REWARD"
                },
                ["ru"] = new Dictionary<string, string>
                {
                    ["menu.play"] = "ИГРАТЬ",
                    ["menu.settings"] = "НАСТРОЙКИ",
                    ["menu.reset"] = "СБРОС",
                    ["menu.quit"] = "ВЫХОД",
                    ["menu.privacy"] = "ПОЛИТИКА",
                    ["menu.unlocked"] = "Открыто",
                    ["menu.locked"] = "ЗАКРЫТО",
                    ["menu.best_hp"] = "Рекорд HP: {0}",
                    ["menu.best_score"] = "Рекорд: {0}",
                    ["menu.reset_title"] = "СБРОСИТЬ ПРОГРЕСС?",
                    ["menu.reset_yes"] = "ДА, СБРОСИТЬ",
                    ["menu.cancel"] = "ОТМЕНА",
                    ["settings.title"] = "ЗВУК И ЯЗЫК",
                    ["settings.master"] = "Общий",
                    ["settings.music"] = "Музыка",
                    ["settings.sfx"] = "Эффекты",
                    ["settings.close"] = "ЗАКРЫТЬ",
                    ["hud.base"] = "Ядро: {0}",
                    ["hud.ore"] = "Руда: {0}",
                    ["hud.score"] = "Очки: {0}",
                    ["hud.wave"] = "Волна {0}/{1}",
                    ["hud.juice_on"] = "FX: ВКЛ",
                    ["hud.juice_off"] = "FX: ВЫКЛ",
                    ["hud.pause"] = "ПАУЗА",
                    ["hud.respawn"] = "ВОЗР. {0:0}с",
                    ["hud.ad_ore"] = "+100 РУДЫ (AD)",
                    ["hud.next_wave"] = "СЛЕД. ВОЛНА",
                    ["hud.fire"] = "ОГОНЬ",
                    ["hud.dash"] = "РЫВОК",
                    ["pause.title"] = "ПАУЗА",
                    ["pause.resume"] = "ДАЛЕЕ",
                    ["pause.restart"] = "ЗАНОВО",
                    ["pause.menu"] = "МЕНЮ",
                    ["end.victory"] = "ПОБЕДА!",
                    ["end.defeat"] = "ПОРАЖЕНИЕ",
                    ["end.next"] = "ДАЛЬШЕ",
                    ["end.revive"] = "ВОЗРОДИТЬСЯ +5 HP (AD)",
                    ["build.upgrade"] = "УЛУЧШИТЬ",
                    ["build.sell"] = "ПРОДАТЬ",
                    ["build.max"] = "МАКС",
                    ["build.preview_title"] = "{0}  Ур.{1} -> Ур.{2}",
                    ["build.current"] = "Сейчас (Ур.{0})",
                    ["build.next"] = "Далее (Ур.{0})",
                    ["build.confirm"] = "УЛУЧШИТЬ ({0}g)",
                    ["tower.Gunner"] = "Пулемёт",
                    ["tower.Sniper"] = "Снайпер",
                    ["tower.Slow"] = "Крио",
                    ["bld.Ore Drill"] = "Бур",
                    ["bld.Power Node"] = "Энерго",
                    ["bld.Barricade"] = "Стена",
                    ["level.Level 1: S-Curve"] = "Сектор 1: Каньон",
                    ["level.Level 2: Twin Gates"] = "Сектор 2: Врата",
                    ["level.Level 3: Citadel"] = "Сектор 3: Цитадель",
                    ["ads.banner"] = "РЕКЛАМА  •  CoreCraft Defense",
                    ["ads.interstitial_title"] = "РЕКЛАМНАЯ ПАУЗА",
                    ["ads.interstitial_desc"] = "Спасибо за игру в CoreCraft!",
                    ["ads.rewarded_title"] = "БОНУСНАЯ РЕКЛАМА",
                    ["ads.rewarded_desc"] = "Досмотрите таймер, чтобы забрать награду",
                    ["ads.ready"] = "Готово!",
                    ["ads.close_wait"] = "Закрытие через {0}с...",
                    ["ads.claim"] = "ЗАБРАТЬ НАГРАДУ"
                },
                ["kz"] = new Dictionary<string, string>
                {
                    ["menu.play"] = "ОЙНАУ",
                    ["menu.settings"] = "БАПТАУ",
                    ["menu.reset"] = "ТАЗАЛАУ",
                    ["menu.quit"] = "ШЫҒУ",
                    ["menu.privacy"] = "ҚҰПИЯЛЫҚ",
                    ["menu.unlocked"] = "Ашық",
                    ["menu.locked"] = "ЖАБЫҚ",
                    ["menu.best_hp"] = "Үздік HP: {0}",
                    ["menu.best_score"] = "Үздік ұпай: {0}",
                    ["menu.reset_title"] = "ПРОГРЕСТІ ӨШІРУ?",
                    ["menu.reset_yes"] = "ИӘ, ӨШІРУ",
                    ["menu.cancel"] = "БАС ТАРТУ",
                    ["settings.title"] = "ДЫБЫС ЖӘНЕ ТІЛ",
                    ["settings.master"] = "Жалпы",
                    ["settings.music"] = "Музыка",
                    ["settings.sfx"] = "Дыбыстар",
                    ["settings.close"] = "ЖАБУ",
                    ["hud.base"] = "Ядро: {0}",
                    ["hud.ore"] = "Кен: {0}",
                    ["hud.score"] = "Ұпай: {0}",
                    ["hud.wave"] = "Толқын {0}/{1}",
                    ["hud.juice_on"] = "FX: ҚОС",
                    ["hud.juice_off"] = "FX: ӨШІР",
                    ["hud.pause"] = "КІДІРІС",
                    ["hud.respawn"] = "ҚАЙТА {0:0}с",
                    ["hud.ad_ore"] = "+100 КЕН (AD)",
                    ["hud.next_wave"] = "КЕЛЕСІ ТОЛҚЫН",
                    ["hud.fire"] = "АТУ",
                    ["hud.dash"] = "СЕРПІН",
                    ["pause.title"] = "КІДІРІС",
                    ["pause.resume"] = "ЖАЛҒАСТЫРУ",
                    ["pause.restart"] = "ҚАЙТА БАСТАУ",
                    ["pause.menu"] = "МӘЗІР",
                    ["end.victory"] = "ЖЕҢІС!",
                    ["end.defeat"] = "ЖЕҢІЛІС",
                    ["end.next"] = "КЕЛЕСІ",
                    ["end.revive"] = "ТІРІЛУ +5 HP (AD)",
                    ["build.upgrade"] = "КҮШЕЙТУ",
                    ["build.sell"] = "САТУ",
                    ["build.max"] = "МАКС",
                    ["build.preview_title"] = "{0}  Дең.{1} -> Дең.{2}",
                    ["build.current"] = "Қазір (Дең.{0})",
                    ["build.next"] = "Келесі (Дең.{0})",
                    ["build.confirm"] = "КҮШЕЙТУ ({0}g)",
                    ["tower.Gunner"] = "Оқшашар",
                    ["tower.Sniper"] = "Мерген",
                    ["tower.Slow"] = "Мұз",
                    ["bld.Ore Drill"] = "Бұрғы",
                    ["bld.Power Node"] = "Қуат",
                    ["bld.Barricade"] = "Қорған",
                    ["level.Level 1: S-Curve"] = "Сектор 1: Шатқал",
                    ["level.Level 2: Twin Gates"] = "Сектор 2: Қақпа",
                    ["level.Level 3: Citadel"] = "Сектор 3: Бекініс",
                    ["ads.banner"] = "ЖАРНАМА  •  CoreCraft Defense",
                    ["ads.interstitial_title"] = "ЖАРНАМА ҮЗІЛІСІ",
                    ["ads.interstitial_desc"] = "CoreCraft ойнағаныңызға рақмет!",
                    ["ads.rewarded_title"] = "СЫЙЛЫҚ ЖАРНАМАСЫ",
                    ["ads.rewarded_desc"] = "Сыйлық алу үшін таймерді күтіңіз",
                    ["ads.ready"] = "Дайын!",
                    ["ads.close_wait"] = "{0}с қалды...",
                    ["ads.claim"] = "СЫЙЛЫҚТЫ АЛУ"
                }
            };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (SaveManager.Instance != null && SaveManager.Instance.Data != null &&
                !string.IsNullOrEmpty(SaveManager.Instance.Data.language))
            {
                SetLanguage(SaveManager.Instance.Data.language, save: false);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetLanguage(string code, bool save = true)
        {
            if (string.IsNullOrEmpty(code) || !tables.ContainsKey(code))
            {
                code = "ru";
            }

            CurrentLanguage = code;
            if (save)
            {
                SaveManager.Instance?.SetLanguage(code);
            }

            OnLanguageChanged?.Invoke();
        }

        public static string Get(string key, string fallback = null)
        {
            if (Instance == null)
            {
                return fallback ?? key;
            }

            if (Instance.tables.TryGetValue(Instance.CurrentLanguage, out Dictionary<string, string> dict) &&
                dict.TryGetValue(key, out string val))
            {
                return val;
            }

            if (Instance.tables["en"].TryGetValue(key, out string enVal))
            {
                return enVal;
            }

            return fallback ?? key;
        }

        public static string Format(string key, params object[] args)
        {
            string pattern = Get(key);
            return string.Format(pattern, args);
        }
    }
}
