using UnityEngine;
using TMPro;

// Все тексты игры на трёх языках. Лежит в Assets/Resources/Localization.asset.
[CreateAssetMenu(fileName = "Localization", menuName = "BunnyQuest/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    [Header("Font with Kazakh letters: ә ғ қ ң ө ұ ү һ і")]
    public TMP_FontAsset font;

    [System.Serializable]
    public class Entry
    {
        public string key;
        [TextArea(1, 2)] public string en;
        [TextArea(1, 2)] public string ru;
        [TextArea(1, 2)] public string kk;
    }

    public Entry[] entries;
}
