using UnityEngine;
using UnityEngine.UI;

// 일차 표시(DayIntro)가 끝난 뒤 그날의 신문 이미지를 보여주고, 닫으면 게임 시작
// 신문이 떠 있는 동안 Time.timeScale = 0 으로 게임을 멈춰둠
// - 일차별 신문 이미지는 [일차별 신문 이미지] 목록에 스프라이트로 넣기 (0번 = 1일차, 1번 = 2일차 ...)
//   해당 일차 이미지가 없으면 신문 없이 바로 게임 시작
// - UI는 씬에 직접 배치한 뒤 아래 [UI 연결] 칸에 드래그해서 연결
//   (컴포넌트 우클릭 > "기본 신문 UI 생성" 으로 기본 UI를 만들어 시작할 수도 있음)
// - 이 오브젝트는 DayIntro 오브젝트의 자식으로 두지 말 것 (DayIntro는 끝나면 삭제됨)
public class NewsPaper : MonoBehaviour
{
    [Header("UI 연결")]
    [Tooltip("신문 전체 (닫혀 있을 때 꺼짐)")]
    [SerializeField] private GameObject newsPanel;
    [Tooltip("일차별 신문 이미지가 표시될 Image")]
    [SerializeField] private Image newsImage;
    [Tooltip("OnClick은 스크립트가 자동으로 연결함 (인스펙터에서 따로 연결하지 말 것)")]
    [SerializeField] private Button closeButton;

    [Header("일차별 신문 이미지 (0번 = 1일차)")]
    [SerializeField] private Sprite[] newsSprites;

    private bool isShowing;

    void Awake()
    {
        if (newsPanel != null)
        {
            newsPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[신문] 신문 패널이 연결되지 않았습니다.", this);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }
        else
        {
            Debug.LogWarning("[신문] 닫기 버튼이 연결되지 않았습니다.", this);
        }
    }

    // DayIntro가 끝날 때 호출. 보여줄 신문이 없으면 바로 게임 시작
    public void Show()
    {
        int index = GameProgress.CurrentDay - 1;
        if (newsPanel == null || newsImage == null || newsSprites == null
            || index < 0 || index >= newsSprites.Length || newsSprites[index] == null)
        {
            Time.timeScale = 1f;
            return;
        }

        newsImage.sprite = newsSprites[index];

        Time.timeScale = 0f;
        isShowing = true;
        newsPanel.SetActive(true);
    }

    public void Close()
    {
        if (!isShowing)
        {
            return;
        }

        isShowing = false;
        newsPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        // 신문이 떠 있는 채로 씬이 바뀌어도 게임이 멈춘 채로 남지 않게
        if (isShowing)
        {
            Time.timeScale = 1f;
        }
    }

#if UNITY_EDITOR
    // 컴포넌트 우클릭 메뉴: 기본 신문 UI를 씬에 만들고 자동 연결 (DayIntro에도 자동 연결)
    // 만든 뒤에는 Hierarchy에서 자유롭게 위치/크기/디자인 수정 가능
    [ContextMenu("기본 신문 UI 생성")]
    private void CreateDefaultUI()
    {
        GameObject canvasObj = new GameObject("NewsPaperCanvas");
        UnityEditor.Undo.RegisterCreatedObjectUndo(canvasObj, "기본 신문 UI 생성");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 950; // DayIntro(1000) 아래, 정산(900) 위

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        UnityEditor.Undo.RecordObject(this, "기본 신문 UI 생성");

        // 어두운 배경 (클릭 막기)
        newsPanel = new GameObject("NewsPanel");
        newsPanel.transform.SetParent(canvasObj.transform, false);
        Stretch(newsPanel.AddComponent<RectTransform>());
        newsPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        // 신문 이미지 (비율 유지)
        GameObject imageObj = new GameObject("NewsImage");
        imageObj.transform.SetParent(newsPanel.transform, false);
        RectTransform imageRect = imageObj.AddComponent<RectTransform>();
        imageRect.anchoredPosition = new Vector2(0f, 60f);
        imageRect.sizeDelta = new Vector2(1200f, 860f);
        newsImage = imageObj.AddComponent<Image>();
        newsImage.preserveAspect = true;
        if (newsSprites != null && newsSprites.Length > 0)
        {
            newsImage.sprite = newsSprites[0];
        }

        // 닫기 버튼 (하단 중앙)
        GameObject buttonObj = new GameObject("CloseButton");
        buttonObj.transform.SetParent(newsPanel.transform, false);
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0f);
        buttonRect.anchorMax = new Vector2(0.5f, 0f);
        buttonRect.pivot = new Vector2(0.5f, 0f);
        buttonRect.anchoredPosition = new Vector2(0f, 30f);
        buttonRect.sizeDelta = new Vector2(320f, 90f);
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(1f, 1f, 1f, 0.15f);
        closeButton = buttonObj.AddComponent<Button>();
        closeButton.targetGraphic = buttonImage;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(buttonObj.transform, false);
        Stretch(labelObj.AddComponent<RectTransform>());
        TMPro.TextMeshProUGUI label = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
        label.text = "업무 시작";
        label.fontSize = 40f;
        label.color = Color.white;
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.raycastTarget = false;

        UnityEditor.EditorUtility.SetDirty(this);

        // 씬의 DayIntro에 이 신문을 자동 연결 (비어 있을 때만)
        DayIntro dayIntro = FindFirstObjectByType<DayIntro>(FindObjectsInactive.Include);
        if (dayIntro != null)
        {
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(dayIntro);
            UnityEditor.SerializedProperty prop = so.FindProperty("newsPaper");
            if (prop != null && prop.objectReferenceValue == null)
            {
                prop.objectReferenceValue = this;
                so.ApplyModifiedProperties();
            }
        }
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
