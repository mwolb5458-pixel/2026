using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{
    public GameObject menu;            // Menu 판
    public Slider volumeSlider;        // 소리 크기
    public Slider lookSlider;          // 마우스 감도
    public FirstPersonMover mover;     // Player

    private void Start()
    {
        Debug.Log("GameMenu Start 실행됨");
        if (menu != null) menu.SetActive(false);
        if (volumeSlider != null) volumeSlider.value = AudioListener.volume;     // 게임 전체의 소리 크기
        if (lookSlider != null && mover != null)
        {
            lookSlider.value = PlayerPrefs.GetFloat("look", mover.lookSpeed);
            mover.lookSpeed = lookSlider.value;
        }
    }

    private void Update()
    {
        Keyboard key = Keyboard.current;
        if (key == null) return;

        if (key.tabKey.wasPressedThisFrame || key.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Tab 또는 ESC 눌림");
            Show(!menu.activeSelf);
        }

        if (menu == null || !menu.activeSelf) return;

        if (volumeSlider != null) AudioListener.volume = volumeSlider.value;
        if (lookSlider != null && mover != null) mover.lookSpeed = lookSlider.value;
    }

    public void Close()
    {
        Show(false);
    }

    private void Show(bool open)
    {
        if (menu != null) menu.SetActive(open);
        if (mover != null) mover.canMove = !open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        if (!open && lookSlider != null) PlayerPrefs.SetFloat("look", lookSlider.value);
    }
}