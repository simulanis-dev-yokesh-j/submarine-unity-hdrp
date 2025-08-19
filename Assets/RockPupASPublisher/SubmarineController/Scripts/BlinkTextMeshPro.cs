using UnityEngine;
using TMPro; // Import TextMeshPro-Namespace


namespace RockPupASPublisher.SubmarineController
{

    public class BlinkTextMeshPro : MonoBehaviour
{
    private TextMeshPro textMeshPro;
    private bool isBlinking = false;

    public float blinkInterval = 0.8f; // duration between blink

    void Start()
    {
        // get textmesh pro
        textMeshPro = GetComponent<TextMeshPro>();
    }

    // start blink
    public void StartBlinking()
    {
        if (!isBlinking)
        {
            isBlinking = true;
            StartCoroutine(BlinkRoutine());
        }
    }

    // stop blink
    public void StopBlinking()
    {
        if (isBlinking)
        {
            isBlinking = false;
            StopAllCoroutines();
            // set to standart value
            textMeshPro.enabled = true;
        }
    }

    // coroutine for blink
    private System.Collections.IEnumerator BlinkRoutine()
    {
        while (isBlinking)
        {
            // change between visible and not visible
            textMeshPro.enabled = !textMeshPro.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }
    }



    }
}

