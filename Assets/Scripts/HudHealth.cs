using UnityEngine;
using TMPro;

// Жизни в HUD: «Өмір: 3 / 3». Текст обновляется только когда меняются жизни или язык,
// а не каждый кадр — так нет лишнего мусора для GC.
public class HudHealth : MonoBehaviour
{
    public Health player;
    public TMP_Text hpText;

    int shownHp = -1, shownMax = -1;

    void OnEnable()  { Loc.Changed += ForceRefresh; }
    void OnDisable() { Loc.Changed -= ForceRefresh; }

    void Update()
    {
        if (player == null || hpText == null) return;
        if (player.hp == shownHp && player.maxHp == shownMax) return;

        shownHp = player.hp;
        shownMax = player.maxHp;
        hpText.text = Loc.Format("hp", Mathf.Max(0, shownHp), shownMax);
    }

    void ForceRefresh() { shownHp = -1; }   // язык сменился — перерисовать в следующем кадре
}
