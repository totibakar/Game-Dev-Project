using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[ExecuteInEditMode()]
public class ProgressBar : MonoBehaviour
{
    public static string nextScene = "Level 1 - Intro (latest)";

    public int maximum = 100;
    public int current;
    public Image mask;

    public float minLoadTime = 1.5f;
    public bool loadSceneOnStart = true;

    void Start()
    {
        if (Application.isPlaying && loadSceneOnStart)
        {
            StartCoroutine(LoadTargetScene());
        }
    }

    void Update()
    {
        if (!Application.isPlaying || !loadSceneOnStart)
        {
            GetCurrentFill();
        }
    }

    IEnumerator LoadTargetScene()
    {
        current = 0;
        if (mask != null) mask.fillAmount = 0f;

        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false;

        float elapsed = 0f;

        while (!op.isDone)
        {
            elapsed += Time.unscaledDeltaTime;

            // Unity caps op.progress at 0.9 until allowSceneActivation is true
            float loadProgress = Mathf.Clamp01(op.progress / 0.9f);
            float timeProgress = minLoadTime > 0f ? Mathf.Clamp01(elapsed / minLoadTime) : 1f;
            float progress = Mathf.Min(loadProgress, timeProgress);

            current = maximum > 0 ? Mathf.RoundToInt(progress * maximum) : 0;
            if (mask != null) mask.fillAmount = progress;

            if (op.progress >= 0.9f && elapsed >= minLoadTime)
            {
                op.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    void GetCurrentFill()
    {
        if (mask == null || maximum <= 0) return;

        float fillAmount = Mathf.Clamp01((float)current / (float)maximum);
        mask.fillAmount = fillAmount;
    }
}