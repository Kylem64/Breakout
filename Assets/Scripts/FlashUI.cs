using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FlashUI : MonoBehaviour
{
    private Image panelImage;
    private Coroutine flashRoutine;
    private float flashDuration = 0.3f;
    private Color flashColor = new Color(1, 0, 0, 0.5f); // semi-transparent red
    
    void Awake()
    {
        panelImage = GetComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0); // fully transparent at start
    }

    public void Flash()
    {
        if (flashRoutine != null)
        StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine());
    }

   private IEnumerator FlashCoroutine()
    {
        float t = 0;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0.5f, 0f, t / flashDuration);
            panelImage.color = new Color(1, 0, 0, alpha);
            yield return null;
        }
    }
}