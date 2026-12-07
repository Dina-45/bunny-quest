using UnityEngine;
using UnityEngine.UI;

// Кнопка в паузе «Реклама: +1 жизнь». Жизнь добавляется только после колбэка награды.
[RequireComponent(typeof(Button))]
public class RewardedHealButton : MonoBehaviour
{
    Button button;
    Health player;

    void Awake() { button = GetComponent<Button>(); }

    void OnEnable()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        player = p != null ? p.GetComponent<Health>() : null;
    }

    void Update()
    {
        // доступна, только если реклама загружена и жизни не полные
        button.interactable = AdsManager.RewardedReady && player != null && player.hp < player.maxHp;
    }

    public void Watch()
    {
        AdsManager.ShowRewarded(() =>
        {
            if (player != null && AdsManager.Instance != null)
                player.Heal(AdsManager.Instance.rewardedHeal);
        });
    }
}
