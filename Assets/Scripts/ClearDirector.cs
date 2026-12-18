using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClearDirector : MonoBehaviour
{
    void Update()
    {
        bool clicked = false;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            clicked = true;
        }
#else
        clicked = Input.GetMouseButtonDown(0);
#endif

        if (clicked)
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
