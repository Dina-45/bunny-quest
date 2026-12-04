using UnityEngine;
using TMPro;

// Вешается на любой TMP-текст. Ставит шрифт с казахскими буквами и текст по ключу.
// Пустой key — только шрифт (для текстов, которые пишет скрипт: монеты, рекорд).
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;
    public string arg;          // для ключей с {0}, например level + "1" → «ДЕҢГЕЙ 1»

    TMP_Text text;

    void Awake() { text = GetComponent<TMP_Text>(); }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable() { Loc.Changed -= Refresh; }

    public void Refresh()
    {
        if (text == null) return;
        if (Loc.Font != null) text.font = Loc.Font;
        if (string.IsNullOrEmpty(key)) return;
        text.text = string.IsNullOrEmpty(arg) ? Loc.Get(key) : Loc.Format(key, arg);
    }
}
