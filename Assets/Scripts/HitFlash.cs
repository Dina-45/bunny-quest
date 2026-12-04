using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    SpriteRenderer sr;
    MaterialPropertyBlock mpb;
    Coroutine running;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        mpb = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!FxManager.EffectsOn) return;
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FlashRoutine(FxManager.FlashTime));
    }

    IEnumerator FlashRoutine(float time)
    {
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)   
        {
            Set(1f - t / time);      
            yield return null;
        }
        Set(0f);
        running = null;
    }

    void Set(float amount)
    {
        sr.GetPropertyBlock(mpb);     
        mpb.SetFloat(FlashId, amount);
        sr.SetPropertyBlock(mpb);
    }

    void OnDisable()
    {
        if (sr != null && mpb != null) Set(0f);  
    }
}