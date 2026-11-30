/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

namespace DS4WinWPF.Translations
{
    /// <summary>
    /// Looks up a translated string by key, falling back to the given English
    /// text when no translation exists. Works without regenerating
    /// Strings.Designer.cs, so keys can be added to the .resx files directly.
    /// </summary>
    internal static class Tr
    {
        public static string S(string key, string english)
        {
            try
            {
                return Strings.ResourceManager.GetString(key, Strings.Culture) ?? english;
            }
            catch
            {
                return english;
            }
        }
    }
}
