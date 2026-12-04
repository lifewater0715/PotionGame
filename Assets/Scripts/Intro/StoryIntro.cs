using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 스토리 문장을 한 줄씩 페이드로 보여주고, 끝나면 다음 씬으로 이동
// 클릭 / 스페이스 / 엔터 : 다음 문장, ESC : 건너뛰기
public class StoryIntro : MonoBehaviour
{
    [Header("폰트")]
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private float fontSize = 54f;

    [Header("스토리 문장 (임시)")]
    [TextArea(2, 5)]
    [SerializeField] private string[] storyLines =
    {
        "(임시 스토리 1) 이곳은 물약이 넘쳐나는 도시.",
        "(임시 스토리 2) 당신은 오늘부터 물약 검사관이 되었다.",
        "(임시 스토리 3) 위험한 물약을 가려내야 한다."
    };

    [Header("다음 씬")]
    [SerializeField] private string nextSceneName = "GameScene";

    [Header("연출 시간")]
    [SerializeField] private float fadeTime = 0.6f;

    private TextMeshProUGUI storyText;
    private CanvasGroup textGroup;

    void Awake()
    {
        GameProgress.ResetProgress();
        BuildUI();
    }

    void Start()
    {
        StartCoroutine(PlayStory());
    }

    private void BuildUI()
    {
        GameObject canvasObj = new GameObject("StoryCanvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Stretch(bgObj.AddComponent<RectTransform>(), 0f);
        bgObj.AddComponent<Image>().color = Color.black;

        GameObject textObj = new GameObject("StoryText");
        textObj.transform.SetParent(bgObj.transform, false);
        Stretch(textObj.AddComponent<RectTransform>(), 200f);
        storyText = CreateText(textObj, fontSize);
        textGroup = textObj.AddComponent<CanvasGroup>();
        textGroup.alpha = 0f;

        GameObject hintObj = new GameObject("HintText");
        hintObj.transform.SetParent(bgObj.transform, false);
        RectTransform hintRect = hintObj.AddComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0f, 0f);
        hintRect.anchorMax = new Vector2(1f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 60f);
        hintRect.sizeDelta = new Vector2(0f, 60f);
        TextMeshProUGUI hint = CreateText(hintObj, 28f);
        hint.text = "클릭: 다음   ESC: 건너뛰기";
        hint.color = new Color(1f, 1f, 1f, 0.5f);
    }

    private TextMeshProUGUI CreateText(GameObject obj, float size)
    {
        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        if (font != null)
        {
            text.font = font;
        }
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        return text;
    }

    private IEnumerator PlayStory()
    {
        foreach (string line in storyLines)
        {
            storyText.text = line;
            yield return Fade(0f, 1f);
            yield return WaitForNext();
            yield return Fade(1f, 0f);
        }

        GoNext();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoNext();
        }
    }

    private IEnumerator WaitForNext()
    {
        // 페이드 끝난 프레임의 입력이 바로 넘기지 않도록 한 프레임 대기
        yield return null;
        while (!(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            yield return null;
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        while (time < fadeTime)
        {
            time += Time.unscaledDeltaTime;
            textGroup.alpha = Mathf.Lerp(from, to, time / fadeTime);
            yield return null;
        }
        textGroup.alpha = to;
    }

    private void GoNext()
    {
        StopAllCoroutines();
        SceneManager.LoadScene(nextSceneName);
    }

    private static void Stretch(RectTransform rect, float padding)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(padding, padding);
        rect.offsetMax = new Vector2(-padding, -padding);
    }
}
