using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Локализация: kk / ru / en. Текущий язык хранится в save.json (SaveData.language).
public static class Loc
{
    public const string Kazakh = "kk", Russian = "ru", English = "en";

    public static event Action Changed;          // тексты обновляются сразу после смены языка

    static LocalizationTable table;
    static Dictionary<string, LocalizationTable.Entry> map;

    public static string Language => SaveSystem.Data.language;

    public static TMP_FontAsset Font
    {
        get { Ensure(); return table != null ? table.font : null; }
    }

    public static string Get(string key)
    {
        Ensure();
        if (map == null || string.IsNullOrEmpty(key) || !map.TryGetValue(key, out var e))
            return key;                           // нет перевода — видно ключ, легко заметить

        string text = Language == Kazakh ? e.kk : Language == Russian ? e.ru : e.en;
        return string.IsNullOrEmpty(text) ? e.en : text;   // нет перевода — английский
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    public static void SetLanguage(string code)
    {
        if (code != Kazakh && code != Russian && code != English) return;
        SaveSystem.Data.language = code;
        SaveSystem.Save();                        // язык переживает перезапуск
        Changed?.Invoke();
    }

    // Язык при первом запуске: русский телефон — ru, иначе en (казахского в SystemLanguage нет).
    public static string SystemDefault()
    {
        return Application.systemLanguage == SystemLanguage.Russian ? Russian : English;
    }

    static void Ensure()
    {
        if (table != null) return;
        table = Resources.Load<LocalizationTable>("Localization");
        if (table == null)
        {
            Debug.LogError("Missing Assets/Resources/Localization.asset");
            return;
        }
        map = new Dictionary<string, LocalizationTable.Entry>();
        foreach (var e in table.entries)
            if (e != null && !string.IsNullOrEmpty(e.key)) map[e.key] = e;
    }
}
