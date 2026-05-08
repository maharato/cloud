using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FlashbackSystem : MonoBehaviour
{
    public static FlashbackSystem Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GameObject flashbackPanel;
    [SerializeField] private TextMeshProUGUI flashbackText;

    [Header("Settings")]
    [SerializeField] private float charDelay = 0.04f;
    [SerializeField] private float lineHoldDuration = 1.8f;
    [SerializeField] private float lineFadeOutDuration = 0.6f;
    [SerializeField] private float pauseBetweenLines = 0.3f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (flashbackPanel != null)
            flashbackPanel.SetActive(false);
    }

    [System.Obsolete]
    public void TriggerFlashback(string[] lines, System.Action onComplete)
    {
        StartCoroutine(FlashbackRoutine(lines, onComplete));
    }

    [System.Obsolete]
    private IEnumerator FlashbackRoutine(
        string[] lines,
        System.Action onComplete)
    {

        Debug.Log("[FlashbackSystem] Routine started.");

        if (ScreenEffectsController.Instance == null)
            Debug.LogError("[FlashbackSystem] ScreenEffectsController " +
                        "is null — fade will be skipped.");

        if (flashbackPanel == null)
        {
            Debug.LogError("[FlashbackSystem] flashbackPanel is not " +
                        "assigned in Inspector.");
            yield break;
        }

        // freeze player
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.SetCanMove(false);

        // fade to black first
        if (ScreenEffectsController.Instance != null)
            yield return StartCoroutine(
                ScreenEffectsController.Instance.FadeToBlack(1f)
            );

        flashbackPanel.SetActive(true);
        flashbackText.text = "";
        flashbackText.color = new Color(1f, 1f, 1f, 0f);

        yield return new WaitForSeconds(0.5f);

        foreach (string line in lines)
        {
            // typewrite the line
            flashbackText.text = "";
            flashbackText.color = new Color(1f, 1f, 1f, 1f);

            foreach (char c in line)
            {
                flashbackText.text += c;
                yield return new WaitForSeconds(charDelay);
            }

            // hold so player can read
            yield return new WaitForSeconds(lineHoldDuration);

            // fade out line
            float elapsed = 0f;
            while (elapsed < lineFadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(
                    1f, 0f,
                    elapsed / lineFadeOutDuration
                );
                flashbackText.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }

            flashbackText.text = "";
            yield return new WaitForSeconds(pauseBetweenLines);
        }

        // hold on black for a moment
        yield return new WaitForSeconds(1f);

        flashbackPanel.SetActive(false);

        // fade back in
        if (ScreenEffectsController.Instance != null)
            yield return StartCoroutine(
                ScreenEffectsController.Instance.FadeFromBlack(1.5f)
            );

        // unfreeze player
        if (player != null) player.SetCanMove(true);

        // notify caller
        onComplete?.Invoke();

        Debug.Log("[FlashbackSystem] Flashback complete.");
    }
}