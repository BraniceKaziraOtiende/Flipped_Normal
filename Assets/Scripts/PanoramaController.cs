using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// PanoramaController — Flipped Normals Shader Graph Assignment
/// Compatible with Unity's New Input System package.
/// Works with both mouse AND touchpad input.
/// Attach this script to the Main Camera inside the sphere.
/// </summary>
public class PanoramaController : MonoBehaviour
{
    [Header("Look Settings")]
    [Tooltip("How fast the camera rotates — increase if touchpad feels slow")]
    public float sensitivity = 0.3f;

    [Tooltip("Clamp how far up/down the camera can look (degrees)")]
    public float verticalClamp = 80.0f;

    [Header("Auto Rotate Settings")]
    [Tooltip("Slow automatic rotation — toggle with R key")]
    public bool autoRotate = false;

    [Tooltip("Speed of auto rotation in degrees per second")]
    public float autoRotateSpeed = 15.0f;

    // Internal rotation tracking
    private float _rotationX = 0f;
    private float _rotationY = 0f;

    void Start()
    {
        // Start from current camera rotation
        _rotationY = transform.eulerAngles.y;
        _rotationX = transform.eulerAngles.x;

        // Lock cursor so touchpad/mouse moves camera not the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("PanoramaController started! Touchpad/mouse to look around. R = auto-rotate. Escape = unlock cursor.");
    }

    void Update()
    {
        HandleLook();
        HandleAutoRotate();
        HandleKeys();
    }

    void HandleLook()
    {
        // Null check — safety in case Input System isn't ready
        if (Mouse.current == null) return;

        // ReadValue() works for BOTH physical mouse AND laptop touchpad
        Vector2 delta = Mouse.current.delta.ReadValue();

        // Apply sensitivity
        float moveX = delta.x * sensitivity;
        float moveY = delta.y * sensitivity;

        // Horizontal — full 360 degrees, no limit
        _rotationY += moveX;

        // Vertical — clamped so view doesn't flip upside down
        _rotationX -= moveY;
        _rotationX = Mathf.Clamp(_rotationX, -verticalClamp, verticalClamp);

        // Apply rotation to camera
        transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0f);
    }

    void HandleAutoRotate()
    {
        if (!autoRotate) return;

        _rotationY += autoRotateSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0f);
    }

    void HandleKeys()
    {
        if (Keyboard.current == null) return;

        // R — toggle auto rotate on/off
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            autoRotate = !autoRotate;
            Debug.Log("Auto-rotate: " + (autoRotate ? "ON" : "OFF"));
        }

        // Escape — unlock cursor so you can click Unity editor buttons
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // L — re-lock cursor to resume looking around
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}