using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FlashUI : MonoBehaviour
{
    private Image panelImage;
    private Coroutine flashRoutine;
    private Coroutine flashing;
    private float flashDuration = 0.3f;
    private Color flashColor = new Color(1, 0, 0, 0.5f); // semi-transparent red
    
    void Awake()
    {
        panelImage = GetComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0); // fully transparent at start
    }

    public void StartFlash()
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

    public IEnumerator FlashTrigger(int noFlash){
        // Loop flashes for whatever the number passed into the fucntion is
        for (float x = 0f; x < noFlash; x++){
            StartFlash();
            yield return new WaitForSeconds(1f);
        }
    }

    public void Flash(int noFlash){
        flashing = StartCoroutine(FlashTrigger(noFlash));
    }
}