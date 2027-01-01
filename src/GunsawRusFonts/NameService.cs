using System.IO;
using HarmonyLib;

namespace GunsawRusFonts
{
    /// <summary>
    /// Русские имена врагов. Игра берёт их из TextAsset NameList внутри resources.assets;
    /// подменяем результат NameReader.NameList() содержимым names.txt. Сам resources.assets
    /// возить в моде нельзя: в нём же лежат смещения атласов всех шрифтов и спрайтов,
    /// и на другой сборке игры текст и интерфейс превращаются в белые прямоугольники (#8).
    /// </summary>
    internal static class NameService
    {
        private static string _names;

        public static void Patch(Harmony harmony, string path)
        {
            try
            {
                if (!File.Exists(path)) { Plugin.Log.LogWarning($"names: file not found: {path}"); return; }
                var target = AccessTools.Method(AccessTools.TypeByName("NameReader"), "NameList");
                if (target == null) { Plugin.Log.LogWarning("names: NameReader.NameList not found"); return; }

                // Переводы строк как в оригинале (CRLF), что бы ни сделал с файлом git.
                _names = File.ReadAllText(path).Replace("\r\n", "\n").Replace("\n", "\r\n");
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(NameService), nameof(Prefix)));
                Plugin.Log.LogInfo("names: patched NameReader.NameList");
            }
            catch (System.Exception e) { Plugin.Log.LogError($"names patch failed: {e.Message}"); }
        }

        private static bool Prefix(ref string __result)
        {
            __result = _names;
            return false;
        }
    }
}
