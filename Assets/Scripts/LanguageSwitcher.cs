using UnityEngine;
using UnityEngine.UI;

// Три кнопки KZ / RU / EN в окне настроек. Выбранная кнопка подсвечена.
public class LanguageSwitcher : MonoBehaviour
{
    public Button kazakhButton, russianButton, englishButton;
    public Color selectedColor = Color.white;
    public Color normalColor = new Color(1f, 1f, 1f, 0.5f);   // цвет интерфейса, не баланс

    void OnEnable()
    {
        Loc.Changed += Highlight;
        Highlight();
    }

    void OnDisable() { Loc.Changed -= Highlight; }

    public void SetKazakh()  { Loc.SetLanguage(Loc.Kazakh); }
    public void SetRussian() { Loc.SetLanguage(Loc.Russian); }
    public void SetEnglish() { Loc.SetLanguage(Loc.English); }

    void Highlight()
    {
        Paint(kazakhButton, Loc.Language == Loc.Kazakh);
        Paint(russianButton, Loc.Language == Loc.Russian);
        Paint(englishButton, Loc.Language == Loc.English);
    }

    void Paint(Button b, bool on)
    {
        if (b != null && b.image != null) b.image.color = on ? selectedColor : normalColor;
    }
}
