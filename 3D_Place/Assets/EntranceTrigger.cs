using UnityEngine;

public class EntranceTrigger : MonoBehaviour
{
    public Animator characterAnimator;
    public string playerTag = "Player";
    public string nearParamName = "IsPlayerNear";

    private bool isPlayerInRange = false;

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            EnterEntrance();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = true;
            if (characterAnimator != null)
                characterAnimator.SetBool(nearParamName, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
            if (characterAnimator != null)
                characterAnimator.SetBool(nearParamName, false);
        }
    }

    private void EnterEntrance()
    {
        Debug.Log("E키 입력 감지: 입장 처리 실행!");
    }
}