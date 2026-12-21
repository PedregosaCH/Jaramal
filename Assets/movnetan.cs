using UnityEngine;
using UnityEngine.InputSystem;

public class Netan : MonoBehaviour
{

    [Header("Motion Settings")]
    public float rotationSpeedXSelf = 0f; // Rotation speed in degrees per second
    public float rotationSpeedYSelf = 0f; // Rotation speed in degrees per second
    public float rotationSpeedZSelf = 0f; // Rotation speed in degrees per second

    public float rotationSpeedXWorld = 0f; // Rotation speed in degrees per second
    public float rotationSpeedYWorld = 0f; // Rotation speed in degrees per second
    public float rotationSpeedZWorld = 0f; // Rotation speed in degrees per second

    public float bobbingAmount = 0.1f; // Amplitude of bobbing motion
    public float bobbingSpeed = 1f; // Speed of bobbing motion

    [Header("Click Settings")]
    public float clickScale = 0.9f;
    public float scaleTransitionSpeed = 10f;
    
    private Vector3 startPosition;
    private Vector3 startScale;
    private float timer;
    private bool isPressed;

    void Start()
    {
        // Remember the original position of the GameObject
        startPosition = transform.position;
        startScale = transform.localScale;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                isPressed = IsPointerOverObject(mouse.position.ReadValue());
            }

            if (isPressed && !mouse.leftButton.isPressed)
            {
                isPressed = false;
            }
        }

        Vector3 targetScale = startScale * (isPressed ? clickScale : 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleTransitionSpeed);

        // Rotate the object around its up axis
        transform.Rotate(rotationSpeedXSelf * Time.deltaTime, rotationSpeedYSelf * Time.deltaTime, rotationSpeedZSelf * Time.deltaTime, Space.Self);

        transform.Rotate(rotationSpeedXWorld * Time.deltaTime, rotationSpeedYWorld * Time.deltaTime, rotationSpeedZWorld * Time.deltaTime, Space.World);

        // Create a bobbing motion up and down
        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private bool IsPointerOverObject(Vector2 screenPosition)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
            if (mainCamera == null)
            {
                return false;
            }
        }

        Ray pointerRay = mainCamera.ScreenPointToRay(screenPosition);
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer objectRenderer in renderers)
        {
            if (objectRenderer.bounds.IntersectRay(pointerRay))
            {
                return true;
            }
        }

        return false;
    }

}
