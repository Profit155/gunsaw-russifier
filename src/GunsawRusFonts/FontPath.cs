using System;
using System.IO;

namespace GunsawRusFonts
{
    /// <summary>
    /// Нативный FontEngine.LoadFontFace(path) открывает файл через ANSI-API: при обычной
    /// кодировке Windows (1251, 1252) путь с кириллицей не находится, RU-шрифты не строятся,
    /// и вместо части букв в игре квадратики (#5, #6, #7). Для таких путей отдаём путь
    /// относительно корня игры: в нём только латиница. Рабочую папку при этом держит
    /// на корне игры Plugin.Awake.
    /// </summary>
    public static class FontPath
    {
        public static bool IsAscii(string s)
        {
            foreach (char c in s)
                if (c > 0x7F) return false;
            return true;
        }

        public static string ForNative(string fontPath, string gameRoot)
        {
            if (IsAscii(fontPath)) return fontPath;
            string root = gameRoot.TrimEnd('\\', '/');
            if (fontPath.Length > root.Length + 1
                && fontPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                && (fontPath[root.Length] == '\\' || fontPath[root.Length] == '/'))
                return fontPath.Substring(root.Length + 1).Replace('\\', '/');
            return fontPath;
        }
    }
}
