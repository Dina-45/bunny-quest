using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    static SaveData data;

    static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "save.json"); }
    }

    public static SaveData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                data = JsonUtility.FromJson<SaveData>(json);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save file is broken, using defaults: " + e.Message);
            data = null;
        }

        // нет файла, битый файл или пустые поля -> значения по умолчанию
        if (data == null) data = new SaveData();
        if (data.unlocked == null) data.unlocked = new System.Collections.Generic.List<int>();
        if (!data.unlocked.Contains(1)) data.unlocked.Add(1);
        data.musicVol = Mathf.Clamp01(data.musicVol);

        // старые сохранения: version 1 не знал про sfxVol, version 2 — про язык
        if (data.version < 2) data.sfxVol = 1f;
        data.sfxVol = Mathf.Clamp01(data.sfxVol);
        if (data.language != Loc.Kazakh && data.language != Loc.Russian && data.language != Loc.English)
            data.language = Loc.SystemDefault();
        data.version = 3;
    }

    public static void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true));
            Debug.Log("Saved to " + FilePath);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not save: " + e.Message);
        }
    }

    public static void ResetProgress()
    {
        // настройки (громкость, язык) не сбрасываем, только прогресс
        float music = Data.musicVol, sfx = Data.sfxVol;
        string lang = Data.language;
        data = new SaveData();
        data.musicVol = music;
        data.sfxVol = sfx;
        data.language = lang;
        Save();
    }

    public static void DeleteFile()
    {
        data = null;
        try { if (File.Exists(FilePath)) File.Delete(FilePath); }
        catch (Exception e) { Debug.LogWarning(e.Message); }
    }

    public static string ReadRaw()
    {
        return File.Exists(FilePath) ? File.ReadAllText(FilePath) : "(no save file)";
    }
}
