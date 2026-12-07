#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using TMPro;


public static class LocalizationFiller
{
    const string Path = "Assets/Resources/Localization.asset";
    const string FontPath = "Assets/Fonts/NotoSans-Bold SDF.asset";

    static readonly string[,] Rows =
    {
        { "play",           "PLAY",                "ИГРАТЬ",                  "ОЙНАУ" },
        { "quit",           "QUIT",                "ВЫХОД",                   "ШЫҒУ" },
        { "settings",       "SETTINGS",            "НАСТРОЙКИ",               "БАПТАУЛАР" },
        { "music",          "Music",               "Музыка",                  "Музыка" },
        { "sounds",         "Sounds",              "Звуки",                   "Дыбыстар" },
        { "language",       "Language",            "Язык",                    "Тіл" },
        { "reset_progress", "RESET PROGRESS",      "СБРОСИТЬ ПРОГРЕСС",       "ПРОГРЕСТІ ӨШІРУ" },
        { "reset_confirm",  "Reset all progress?", "Сбросить весь прогресс?", "Барлық прогресті өшіру керек пе?" },
        { "yes",            "YES",                 "ДА",                      "ИӘ" },
        { "no",             "NO",                  "НЕТ",                     "ЖОҚ" },
        { "select_level",   "SELECT LEVEL",        "ВЫБЕРИ УРОВЕНЬ",          "ДЕҢГЕЙДІ ТАҢДА" },
        { "best",           "Best: {0}",           "Рекорд: {0}",             "Рекорд: {0}" },
        { "level",          "LEVEL {0}",           "УРОВЕНЬ {0}",             "{0}-ДЕҢГЕЙ" },
        { "boss",           "BOSS",                "БОСС",                    "БОСС" },
        { "coins",          "Coins: {0} / {1}",    "Монеты: {0} / {1}",       "Тиындар: {0} / {1}" },
        { "hp",             "Lives: {0} / {1}",    "Жизни: {0} / {1}",        "Өмір: {0} / {1}" },
        { "paused",         "PAUSED",              "ПАУЗА",                   "ҮЗІЛІС" },
        { "resume",         "RESUME",              "ПРОДОЛЖИТЬ",              "ЖАЛҒАСТЫРУ" },
        { "restart",        "RESTART",             "ЗАНОВО",                  "ҚАЙТА БАСТАУ" },
        { "menu",           "MENU",                "МЕНЮ",                    "МӘЗІР" },
        { "you_win",        "YOU WIN!",            "ПОБЕДА!",                 "ЖЕҢІС!" },
        { "fire",           "FIRE",                "ОГОНЬ",                   "АТУ" },
        { "jump",           "JUMP",                "ПРЫЖОК",                  "СЕКІРУ" },
        { "watch_ad",       "Ad: +1 life",         "Реклама: +1 жизнь",       "Жарнама: +1 өмір" },
        { "privacy",        "Privacy policy",      "Конфиденциальность",      "Құпиялылық саясаты" },
    };

    [MenuItem("BunnyQuest/Fill Localization")]
    static void Fill()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var table = AssetDatabase.LoadAssetAtPath<LocalizationTable>(Path);
        if (table == null)
        {
            table = ScriptableObject.CreateInstance<LocalizationTable>();
            AssetDatabase.CreateAsset(table, Path);
        }

        int n = Rows.GetLength(0);
        table.entries = new LocalizationTable.Entry[n];
        for (int i = 0; i < n; i++)
        {
            table.entries[i] = new LocalizationTable.Entry
            {
                key = Rows[i, 0], en = Rows[i, 1], ru = Rows[i, 2], kk = Rows[i, 3]
            };
        }

        if (table.font == null)
            table.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        EditorUtility.SetDirty(table);
        AssetDatabase.SaveAssets();
        Selection.activeObject = table;
        Debug.Log("Localization filled: " + n + " keys. Font: " + (table.font != null ? table.font.name : "NOT SET"));
    }
}
#endif