using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimpleDoorToTitle : MonoBehaviour
{
    [Header("문 오브젝트 (좌/우)")]
    public Transform leftDoor;
    public Transform rightDoor;

    [Tooltip("문이 열릴 때 각 문짝이 바깥으로 밀려날 거리")]
    public float openDistance = 1.2f;
    public float openSpeed = 3f;

    [Header("안쪽 통과 트리거 (문 안쪽 깊은 곳)")]
    public Collider exitTriggerCollider;
    public string playerTag = "Player";

    [Header("페이드 아웃 & 씬 이동")]
    public Image fadeImage;
    public float fadeDuration = 1.2f;
    public string targetSceneName = "Title";

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;
    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    private bool shouldOpenDoor = false;
    private bool isTransitioning = false;

    private void Start()
    {
        if (leftDoor != null && rightDoor != null)
        {
            leftClosedPos = leftDoor.localPosition;
            rightClosedPos = rightDoor.localPosition;

            // 두 문 중 X값이 더 작은 쪽이 왼쪽(-X), 큰 쪽이 오른쪽(+X)으로 열리도록 자동 지정
            bool isLeftDoorActuallyMoreLeft = leftClosedPos.x <= rightClosedPos.x;

            float leftDir = isLeftDoorActuallyMoreLeft ? -1f : 1f;
            float rightDir = isLeftDoorActuallyMoreLeft ? 1f : -1f;

            leftOpenPos = leftClosedPos + new Vector3(leftDir * openDistance, 0f, 0f);
            rightOpenPos = rightClosedPos + new Vector3(rightDir * openDistance, 0f, 0f);
        }
        else
        {
            if (leftDoor != null)
            {
                leftClosedPos = leftDoor.localPosition;
                leftOpenPos = leftClosedPos + new Vector3(-openDistance, 0f, 0f);
            }

            if (rightDoor != null)
            {
                rightClosedPos = rightDoor.localPosition;
                rightOpenPos = rightClosedPos + new Vector3(openDistance, 0f, 0f);
            }
        }

        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (isTransitioning) return;

        Vector3 leftTarget = shouldOpenDoor ? leftOpenPos : leftClosedPos;
        Vector3 rightTarget = shouldOpenDoor ? rightOpenPos : rightClosedPos;
        float step = openSpeed * Time.deltaTime;

        if (leftDoor != null)
        {
            leftDoor.localPosition = Vector3.MoveTowards(
                leftDoor.localPosition,
                leftTarget,
                step
            );
        }

        if (rightDoor != null)
        {
            rightDoor.localPosition = Vector3.MoveTowards(
                rightDoor.localPosition,
                rightTarget,
                step
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            shouldOpenDoor = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            shouldOpenDoor = false;
        }
    }

    public void TriggerExitToTitle(Collider other)
    {
        if (isTransitioning) return;
        if (!other.CompareTag(playerTag)) return;

        isTransitioning = true;
        StartCoroutine(FadeOutAndLoadScene());
    }

    private IEnumerator FadeOutAndLoadScene()
    {
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float elapsed = 0f;
            Color c = fadeImage.color;
            float startAlpha = c.a;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(startAlpha, 1f, elapsed / fadeDuration);
                fadeImage.color = c;
                yield return null;
            }

            c.a = 1f;
            fadeImage.color = c;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(targetSceneName);
    }
}
