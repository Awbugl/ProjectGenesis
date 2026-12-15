using System.Collections.Generic;
using System.Linq;
using DSPCore;
using UnityEngine;
using static ProjectGenesis.Utils.JsonHelper;

namespace ProjectGenesis.Utils
{
    internal static class TranslateUtils
    {
        private static readonly Dictionary<string, StringProtoJson> StringProtoJsons, StringModProtoJsons;

        private static readonly bool IsSystemZHCN;

        static TranslateUtils()
        {
            StringProtoJsons = GetJsonContent<StringProtoJson>("strings").ToDictionary(i => i.Name);
            StringModProtoJsons = GetJsonContent<StringProtoJson>("strings_mod").ToDictionary(i => i.Name);

            int num = PlayerPrefs.GetInt("language", 0);

            if (num > 2)
            {
                IsSystemZHCN = num == 2052;

                return;
            }

            switch (Application.systemLanguage)
            {
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                    IsSystemZHCN = true;

                    break;
            }
        }

        internal static string ModTextKey(string key) => ProjectGenesis.MODGUID + "." + key;

        internal static void RegisterStrings(ModContext mod)
        {
            foreach (StringProtoJson text in StringProtoJsons.Values) mod.Text(text.Name, text.ZHCN, text.ENUS);
            foreach (StringProtoJson text in StringModProtoJsons.Values) mod.Text(ModTextKey(text.Name), text.ZHCN, text.ENUS);
        }

        public static string TranslateFromJsonSpecial(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";

            if (!StringModProtoJsons.TryGetValue(s, out StringProtoJson stringProtoJson)
             && !StringProtoJsons.TryGetValue(s, out stringProtoJson))
                return s;

            return IsSystemZHCN ? stringProtoJson.ZHCN : stringProtoJson.ENUS;
        }

        public static string TranslateFromJson(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";

            if (!StringModProtoJsons.TryGetValue(s, out StringProtoJson stringProtoJson)
             && !StringProtoJsons.TryGetValue(s, out stringProtoJson))
                return s;

            string key = StringModProtoJsons.ContainsKey(s) ? ModTextKey(s) : s;
            string translated = key.Translate();
            if (translated != key) return translated;
            return Localization.isZHCN ? stringProtoJson.ZHCN : stringProtoJson.ENUS;
        }
    }
}
