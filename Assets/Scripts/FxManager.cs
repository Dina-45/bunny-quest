using System.Collections;
using UnityEngine;

// Живёт на префабе Resources/AudioManager вместе со звуком (DontDestroyOnLoad).
// Все визуальные эффекты идут через него, поэтому их можно выключить одной галочкой.
public class FxManager : MonoBehaviour
{
    public static FxManager Instance { get; private set; }

    public JuiceSettings settings;

    bool hitStopping;

    void Awake() { Instance = this; }

    static bool On => Instance != null && Instance.settings != null && Instance.settings.effectsOn;

    public static bool EffectsOn => On;
    public static float FlashTime => Instance != null && Instance.settings != null ? Instance.settings.flashTime : 0.1f;
    public static bool UsePooling => Instance == null || Instance.settings == null || Instance.settings.usePooling;
    public static float LandMinSpeed => Instance != null && Instance.settings != null ? Instance.settings.landMinSpeed : 999f;

    // Частицы: короткий всплеск из пула, после проигрыша возвращается в пул (PooledParticle).
    public static void Spawn(Fx id, Vector3 position)
    {
        if (!On) return;
        GameObject prefab = Instance.settings.Get(id);
        if (prefab != null) PoolManager.Get(prefab, position, Quaternion.identity);
    }

    public static void SmallShake()
    {
        if (!On) return;
        CameraFollow.Shake(Instance.settings.smallShakeStrength, Instance.settings.smallShakeTime);
    }

    public static void BigShake()
    {
        if (!On) return;
        CameraFollow.Shake(Instance.settings.bigShakeStrength, Instance.settings.bigShakeTime);
    }

    // Hit stop: игра замирает на мгновение. Время ВСЕГДА возвращается.
    public static void HitStop()
    {
        if (!On || Instance.hitStopping) return;
        if (PauseMenu.IsPaused || Time.timeScale == 0f) return;   // на паузе не трогаем время
        Instance.StartCoroutine(Instance.HitStopRoutine());
    }

    IEnumerator HitStopRoutine()
    {
        hitStopping = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(settings.hitStopTime);   // реальные секунды, timeScale = 0
        if (!PauseMenu.IsPaused) Time.timeScale = 1f;   // если за это время нажали паузу — пусть решает пауза
        hitStopping = false;
    }

    void OnDisable()
    {
        // страховка: если объект выключится посреди hit stop, игра не останется замороженной
        if (hitStopping && !PauseMenu.IsPaused) Time.timeScale = 1f;
        hitStopping = false;
    }
}
