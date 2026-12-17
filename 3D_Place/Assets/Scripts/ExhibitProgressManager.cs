using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ExhibitProgressManager : MonoBehaviour
{
    public static ExhibitProgressManager Instance { get; private set; }

    [Header("1. 설정")]
    public int totalPanels = 5;
    public float visibleDuration = 4f; // 4초 유지
    public float fadeDuration = 1f;    // 페이드 아웃 시간(초)

    [Header("2. 화면 UI 연결")]
    public TMP_Text progressText; // 0/5 ~ 5/5 표시용 텍스트
    public TMP_Text completeText; // 완료 안내 문구 텍스트

    private readonly HashSet<GameObject> viewedPanels = new HashSet<GameObject>();
    private bool isAllViewed = false;
    private CanvasGroup completeCanvasGroup;

    void Awake()
    {
        Instance = this;

        if (completeText != null)
        {
            completeCanvasGroup = completeText.GetComponent<CanvasGroup>();
            if (completeCanvasGroup == null)
            {
                completeCanvasGroup = completeText.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    void Start()
    {
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }

        if (completeCanvasGroup != null)
        {
            completeCanvasGroup.alpha = 1f;
        }

        UpdateProgressUI();
    }

    public void RegisterPanel(GameObject panelObj)
    {
        if (panelObj == null || viewedPanels.Contains(panelObj)) return;

        viewedPanels.Add(panelObj);
        UpdateProgressUI();

        if (!isAllViewed && viewedPanels.Count >= totalPanels)
        {
            isAllViewed = true;
            StartCoroutine(ShowAndFadeCompleteText());
        }
    }

    private IEnumerator ShowAndFadeCompleteText()
    {
        if (completeText == null) yield break;

        completeText.text = "내용을 모두 확인하였습니다 뒷문으로 퇴장하거나, TAB을 눌러 퇴장해주세요.";
        completeText.gameObject.SetActive(true);

        if (completeCanvasGroup != null)
        {
            completeCanvasGroup.alpha = 1f;
        }

        // 6초 대기
        yield return new WaitForSeconds(visibleDuration);

        // 페이드 아웃
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            if (completeCanvasGroup != null)
            {
                completeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            }
            yield return null;
        }

        if (completeCanvasGroup != null)
        {
            completeCanvasGroup.alpha = 0f;
        }

        completeText.gameObject.SetActive(false);
    }

    private void UpdateProgressUI()
    {
        if (progressText != null)
            progressText.text = $"{viewedPanels.Count}/{totalPanels}";
    }
}