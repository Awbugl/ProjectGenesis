using DSPCore;
using UnityEngine;

namespace ProjectGenesis.Utils
{
    internal static class TranslateUtils
    {
        private static readonly string EarlyLanguage;

        static TranslateUtils()
        {
            int num = PlayerPrefs.GetInt("language", 0);
            if (num > 2)
            {
                EarlyLanguage = num.ToString();
                return;
            }

            EarlyLanguage = Application.systemLanguage switch
            {
                SystemLanguage.Chinese or SystemLanguage.ChineseSimplified or SystemLanguage.ChineseTraditional => "zh-CN",
                SystemLanguage.French => "fr-FR",
                SystemLanguage.German => "de-DE",
                SystemLanguage.Japanese => "ja-JA",
                SystemLanguage.Korean => "ko-KO",
                SystemLanguage.Spanish => "es-ES",
                SystemLanguage.Russian => "ru-RU",
                _ => "en-US",
            };
        }

        internal static string ModTextKey(string key) => ProjectGenesis.MODGUID + "." + key;

        public static string TranslateFromJson(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";

            string modKey = ModTextKey(s);
            if (Localization.Loaded)
            {
                if (ModResources.TryTranslate(modKey, out string modTranslated)) return modTranslated;
                if (ModResources.TryTranslate(s, out string directTranslated)) return directTranslated;
                return s.Translate();
            }

            if (ModResources.TryTranslate(modKey, out string earlyMod, EarlyLanguage)) return earlyMod;
            if (ModResources.TryTranslate(s, out string earlyDirect, EarlyLanguage)) return earlyDirect;
            if (ModResources.TryTranslate(modKey, out earlyMod)) return earlyMod;
            if (ModResources.TryTranslate(s, out earlyDirect)) return earlyDirect;
            return s;
        }
    }
}
