using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public PlayerInput playerInput;
    public PlayerInput uiInput;

    private bool isPaused = false;

    void Awake()
    {

    }

    void OnEnable()
    {
        var actions = uiInput.actions;
        actions["Pause"].performed += OnPaused;
    }

    void OnDisable()
    {
        var actions = uiInput.actions;
        actions["Pause"].performed -= OnPaused;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern int HasPointerLock();

    private bool hadPointerLock = false;
    private float lockLostTime = -1f;

    void Start()
    {
        // Browsers always report a touchscreen, which one of the two inputs would claim instead of keyboard and mouse.
        playerInput.SwitchCurrentControlScheme("Keyboard&Mouse", Keyboard.current, Mouse.current);
        uiInput.SwitchCurrentControlScheme("Keyboard&Mouse", Keyboard.current, Mouse.current);
    }

    // Browsers release the mouse on Escape without passing the key on, so pause when the lock is lost.
    void Update()
    {
        bool locked = HasPointerLock() == 1;
        if (hadPointerLock && !locked && !isPaused && Time.timeScale > 0f)
        {
            PauseGame();
            lockLostTime = Time.unscaledTime;
        }
        hadPointerLock = locked;
    }
#endif

    public void OnPaused(InputAction.CallbackContext context)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Some browsers still deliver the same Escape press a moment later.
        if (Time.unscaledTime - lockLostTime < 0.3f) return;
#endif
        TogglePause();
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        playerInput.DeactivateInput();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isPaused = true;

        HUD.instance.ShowPauseMenu(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        playerInput.ActivateInput();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isPaused = false;

        HUD.instance.ShowPauseMenu(false);
    }
}