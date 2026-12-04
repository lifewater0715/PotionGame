using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 임시 일차 진행 + 정산
// - 하루 제한 시간이 지나면 마감 (검수 중인 손님은 판정까지 기다림)
// - 승인/거절 버튼 OnClick 에서 OnApprove / OnReject 호출
// - 정답 판정은 기존 PotionRule.CheckPotion() 사용 (실행 시 포션에 자동 부착)
// - UI는 씬에 직접 배치한 뒤 아래 [UI 연결] 칸에 드래그해서 연결
//   (컴포넌트 우클릭 > "기본 정산 UI 생성" 으로 기본 UI를 만들어 시작할 수도 있음)
public class DaySettlement : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject settlementPanel;
    [SerializeField] private TextMeshProUGUI settlementText;
    [Tooltip("OnClick은 스크립트가 자동으로 연결함 (인스펙터에서 따로 연결하지 말 것)")]
    [SerializeField] private Button nextDayButton;

    [Header("하루 설정")]
    [SerializeField] private float dayDuration = 60f;
    [SerializeField] private int goldPerCorrect = 100;

    [Header("마지막 판정 후 정산까지 대기 (결과 대사 시간)")]
    [SerializeField] private float resultDelay = 2.5f;

    [Header("기본 UI 생성용 폰트")]
    [SerializeField] private TMP_FontAsset font;

    private float remainingTime;
    private bool isTimeUp;
    private bool isSettled;

    private int judgedCount;
    private int correctCount;

    // 판정 후 다음 손님 포션이 나오기 전까지 true
    private bool isJudgePending;
    private float lastJudgeTime;

    private GameObject potionObject;
    private PotionRule potionRule;

    void Awake()
    {
        remainingTime = dayDuration;

        if (settlementPanel != null)
        {
            settlementPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[정산] 정산 패널이 연결되지 않았습니다.", this);
        }

        if (nextDayButton != null)
        {
            nextDayButton.onClick.AddListener(OnClickNextDay);
        }
        else
        {
            Debug.LogWarning("[정산] 다음 날 버튼이 연결되지 않았습니다.", this);
        }

        UpdateTimerText();
    }

    void Start()
    {
        PotionManager potionManager = FindFirstObjectByType<PotionManager>(FindObjectsInactive.Include);
        if (potionManager == null)
        {
            Debug.LogWarning("[정산] PotionManager를 찾지 못해 정답 판정을 할 수 없습니다.", this);
            return;
        }

        potionObject = potionManager.gameObject;
        potionRule = potionObject.GetComponent<PotionRule>();
        if (potionRule == null)
        {
            potionRule = potionObject.AddComponent<PotionRule>();
        }
    }

    void Update()
    {
        if (isSettled)
        {
            return;
        }

        // 다음 손님 준비 중(포션이 사라짐)이면 판정 대기 해제
        if (isJudgePending && potionObject != null && !potionObject.activeInHierarchy)
        {
            isJudgePending = false;
        }

        if (!isTimeUp)
        {
            // Time.deltaTime 사용 → 일차 표시/설정창(timeScale 0) 동안은 멈춤
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 0f)
            {
                remainingTime = 0f;
                isTimeUp = true;
                Debug.Log("[정산] 시간 종료");
            }
            UpdateTimerText();
            return;
        }

        if (CanSettleNow())
        {
            ShowSettlement();
        }
    }

    private bool CanSettleNow()
    {
        // 마지막 판정 결과 대사가 끝날 때까지 대기
        if (isJudgePending)
        {
            return Time.time - lastJudgeTime >= resultDelay;
        }

        // 포션이 나와 있으면 검수 중 → 판정할 때까지 대기
        bool isInspecting = potionObject != null && potionObject.activeInHierarchy;
        return !isInspecting;
    }

    public void OnApprove()
    {
        Judge(true);
    }

    public void OnReject()
    {
        Judge(false);
    }

    private void Judge(bool isApproved)
    {
        if (isSettled || isJudgePending)
        {
            return;
        }

        // 포션이 없을 때(손님 입장 전) 누른 버튼은 무시
        if (potionObject != null && !potionObject.activeInHierarchy)
        {
            return;
        }

        bool isNormalPotion = potionRule != null && potionRule.CheckPotion();
        bool isCorrect = isApproved == isNormalPotion;

        judgedCount++;
        if (isCorrect)
        {
            correctCount++;
        }

        isJudgePending = true;
        lastJudgeTime = Time.time;

        Debug.Log(string.Format("[정산] {0} 포션 {1} → {2} (정답 {3}/{4})",
            isNormalPotion ? "정상" : "불량",
            isApproved ? "승인" : "거절",
            isCorrect ? "정답" : "오답",
            correctCount, judgedCount));
    }

    private void ShowSettlement()
    {
        isSettled = true;
        Time.timeScale = 0f;

        int todayGold = correctCount * goldPerCorrect;
        int totalGold = GameProgress.Gold + todayGold;

        if (settlementText != null)
        {
            settlementText.text = string.Format(
                "{0}일차 정산\n\n검수 {1}건 / 정답 {2}건\n오늘 수입 +{3:N0} G\n보유 골드 {4:N0} G",
                GameProgress.CurrentDay, judgedCount, correctCount, todayGold, totalGold);
        }

        if (timerText != null)
        {
            timerText.text = "";
        }

        if (settlementPanel != null)
        {
            settlementPanel.SetActive(true);
        }
    }

    private void OnClickNextDay()
    {
        GameProgress.Gold += correctCount * goldPerCorrect;
        GameProgress.CurrentDay++;

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateTimerText()
    {
        if (timerText == null)
        {
            return;
        }

        if (isTimeUp)
        {
            timerText.text = "마감!";
            return;
        }

        int seconds = Mathf.CeilToInt(remainingTime);
        timerText.text = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
    }

#if UNITY_EDITOR
    // 컴포넌트 우클릭 메뉴: 기존과 같은 모양의 정산 UI를 씬에 만들고 자동 연결
    // 만든 뒤에는 Hierarchy에서 자유롭게 위치/크기/디자인 수정 가능
    [ContextMenu("기본 정산 UI 생성")]
    private void CreateDefaultUI()
    {
        GameObject canvasObj = new GameObject("DaySettlementCanvas");
        UnityEditor.Undo.RegisterCreatedObjectUndo(canvasObj, "기본 정산 UI 생성");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 900; // DayIntro(1000) 아래

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        UnityEditor.Undo.RecordObject(this, "기본 정산 UI 생성");

        // 남은 시간 (상단 중앙)
        GameObject timerObj = new GameObject("TimerText");
        timerObj.transform.SetParent(canvasObj.transform, false);
        RectTransform timerRect = timerObj.AddComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(0.5f, 1f);
        timerRect.anchorMax = new Vector2(0.5f, 1f);
        timerRect.pivot = new Vector2(0.5f, 1f);
        timerRect.anchoredPosition = new Vector2(0f, -20f);
        timerRect.sizeDelta = new Vector2(300f, 70f);
        timerText = CreateText(timerObj, 48f);
        timerText.text = "01:00";
        timerText.raycastTarget = false;

        // 정산 패널
        settlementPanel = new GameObject("SettlementPanel");
        settlementPanel.transform.SetParent(canvasObj.transform, false);
        Stretch(settlementPanel.AddComponent<RectTransform>());
        settlementPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        GameObject textObj = new GameObject("SettlementText");
        textObj.transform.SetParent(settlementPanel.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = new Vector2(0f, 80f);
        textRect.sizeDelta = new Vector2(1200f, 500f);
        settlementText = CreateText(textObj, 60f);
        settlementText.text = "1일차 정산\n\n검수 0건 / 정답 0건\n오늘 수입 +0 G\n보유 골드 0 G";

        GameObject buttonObj = new GameObject("NextDayButton");
        buttonObj.transform.SetParent(settlementPanel.transform, false);
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, -280f);
        buttonRect.sizeDelta = new Vector2(360f, 100f);
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(1f, 1f, 1f, 0.15f);
        nextDayButton = buttonObj.AddComponent<Button>();
        nextDayButton.targetGraphic = buttonImage;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(buttonObj.transform, false);
        Stretch(labelObj.AddComponent<RectTransform>());
        TextMeshProUGUI label = CreateText(labelObj, 48f);
        label.text = "다음 날";
        label.raycastTarget = false;

        // 편집하기 쉽도록 켜둔 상태로 둠 (실행 시 Awake에서 자동으로 꺼짐)
        settlementPanel.SetActive(true);

        UnityEditor.EditorUtility.SetDirty(this);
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

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
#endif
}
