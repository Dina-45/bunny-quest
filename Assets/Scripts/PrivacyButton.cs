using UnityEngine;

// Кнопка «Политика конфиденциальности» в настройках: открывает публичную страницу.
public class PrivacyButton : MonoBehaviour
{
    public string url = "https://dina-45.github.io/bunny-quest/privacy.html";

    public void Open() { Application.OpenURL(url); }
}
