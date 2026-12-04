using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 게임 시작 시 "N일차"를 페이드 인/아웃으로 보여준 뒤 게임을 시작
// 표시되는 동안 Time.timeScale = 0 으로 게임을 멈춰둠
// - UI는 씬에 직접 배치한 뒤 아래 [UI 연결] 칸에 드래그해서 연결
//   (컴포넌트 우클릭 > "기본 일차 UI 생성" 으로 기본 UI를 만들어 시작할 수도 있음)
public class DayIntro : MonoBehaviour
{
    [Header("UI 연결")]
    [Tooltip("검은 배경 (CanvasGroup 필요, 마지막에 페이드 아웃)")]
    [SerializeField] private CanvasGroup backgroundGroup;
    [Tooltip("일차 텍스트 (CanvasGroup이 없으면 실행 시 자동 추가)")]
    [SerializeField] private TextMeshProUGUI dayText;

    [Header("표시 문구 ({0} = 일차)")]
    [SerializeField] private string dayFormat = "{0}일차";

    [Header("연출 시간")]
    [SerializeField] private float fadeInTime = 1f;
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float fadeOutTime = 1f;
    [SerializeField] private float backgroundFadeOutTime = 0.8f;

    [Header("일차 표시 후 보여줄 신문 (비워두면 바로 게임 시작)")]
    [SerializeField] private NewsPaper newsPaper;

    [Header("기본 UI 생성용 폰트")]
    [SerializeField] private TMP_FontAsset font;

    private CanvasGroup textGroup;

    // 신문에 게임 재개를 넘겼으면 true (OnDestroy에서 게임을 다시 움직이지 않음)
    private bool isHandedToNews;

    void Awake()
    {
        Time.timeScale = 0f;

        if (backgroundGroup != null)
        {
            backgroundGroup.gameObject.SetActive(true);
            backgroundGroup.alpha = 1f;
        }
        else
        {
            Debug.LogWarning("[일차 표시] 배경이 연결되지 않았습니다.", this);
        }

        if (dayText != null)
        {
            dayText.gameObject.SetActive(true);
            dayText.text = string.Format(dayFormat, GameProgress.CurrentDay);

            textGroup = dayText.GetComponent<CanvasGroup>();
            if (textGroup == null)
            {
                textGroup = dayText.gameObject.AddComponent<CanvasGroup>();
            }
            textGroup.alpha = 0f;
        }
        else
        {
            Debug.LogWarning("[일차 표시] 일차 텍스트가 연결되지 않았습니다.", this);
        }
    }

    void Start()
    {
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        yield return Fade(textGroup, 0f, 1f, fadeInTime);
        yield return new WaitForSecondsRealtime(holdTime);
        yield return Fade(textGroup, 1f, 0f, fadeOutTime);
        yield return Fade(backgroundGroup, 1f, 0f, backgroundFadeOutTime);

        // UI를 이 오브젝트 밖에 배치한 경우에도 남지 않게 끔
        if (backgroundGroup != null)
        {
            backgroundGroup.gameObject.SetActive(false);
        }
        if (dayText != null)
        {
            dayText.gameObject.SetActive(false);
        }

        // 신문이 있으면 신문을 띄우고, 신문을 닫을 때 게임 시작
        if (newsPaper != null)
        {
            isHandedToNews = true;
            newsPaper.Show();
        }
        else
        {
            Time.timeScale = 1f;
        }
        Destroy(gameObject);
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        if (group == null)
        {
            yield break;
        }

        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, time / duration);
            yield return null;
        }
        group.alpha = to;
    }

    void OnDestroy()
    {
        // 중간에 씬이 바뀌어도 게임이 멈춘 채로 남지 않게
        if (!isHandedToNews)
        {
            Time.timeScale = 1f;
        }
    }

#if UNITY_EDITOR
    // 컴포넌트 우클릭 메뉴: 기존과 같은 모양의 일차 UI를 씬에 만들고 자동 연결
    // 만든 뒤에는 Hierarchy에서 자유롭게 위치/크기/디자인 수정 가능
    [ContextMenu("기본 일차 UI 생성")]
    private void CreateDefaultUI()
    {
        GameObject canvasObj = new GameObject("DayIntroCanvas");
        UnityEditor.Undo.RegisterCreatedObjectUndo(canvasObj, "기본 일차 UI 생성");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        UnityEditor.Undo.RecordObject(this, "기본 일차 UI 생성");

        // 검은 배경 (클릭 막기)
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Stretch(bgObj.AddComponent<RectTransform>());
        Image bg = bgObj.AddComponent<Image>();
        bg.color = Color.black;
        backgroundGroup = bgObj.AddComponent<CanvasGroup>();

        // 일차 텍스트
        GameObject textObj = new GameObject("DayText");
        textObj.transform.SetParent(bgObj.transform, false);
        Stretch(textObj.AddComponent<RectTransform>());
        dayText = textObj.AddComponent<TextMeshProUGUI>();
        if (font != null)
        {
            dayText.font = font;
        }
        dayText.text = string.Format(dayFormat, 1);
        dayText.fontSize = 120f;
        dayText.color = Color.white;
        dayText.alignment = TextAlignmentOptions.Center;
        textObj.AddComponent<CanvasGroup>();

        UnityEditor.EditorUtility.SetDirty(this);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
#endif
}
