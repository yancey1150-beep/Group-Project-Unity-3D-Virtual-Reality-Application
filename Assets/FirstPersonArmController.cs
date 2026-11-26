using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class FirstPersonArmController : MonoBehaviour
{
    [Header("移動與第一人稱視角")]
    public float moveSpeed = 4f;
    public float lookSensitivity = 2f;
    public Transform cameraTransform;
    public bool requireRightMouseForLook = false;

    [Header("互動回饋（選填：不拖入也不會報錯）")]
    public KeyCode interactKey = KeyCode.E;
    public Transform interactJoint;
    public Vector3 interactAngleOffset = new Vector3(-30f, 0f, 0f);
    public float interactDuration = 0.35f;

    private Quaternion initialJointRot;
    private float interactTimer;
    private bool isInteracting;
    private float pitch;

    void Start()
    {
        if (interactJoint != null)
        {
            initialJointRot = interactJoint.localRotation;
        }
    }

    void Update()
    {
        HandleLook();
        HandleMove();
        HandleInteract();
    }

    void HandleLook()
    {
        if (cameraTransform == null) return;

        float mouseX = 0f;
        float mouseY = 0f;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            if (requireRightMouseForLook && !Mouse.current.rightButton.isPressed) return;
            Vector2 delta = Mouse.current.delta.ReadValue();
            mouseX = delta.x * lookSensitivity * 0.05f;
            mouseY = delta.y * lookSensitivity * 0.05f;
        }
#else
        if (requireRightMouseForLook && !Input.GetMouseButton(1)) return;
        mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
#endif

        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -75f, 75f);
        cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void HandleMove()
    {
        float h = 0f;
        float v = 0f;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;
        }
#else
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
#endif

        Vector3 moveDir = transform.right * h + transform.forward * v;
        if (moveDir.sqrMagnitude > 0.001f)
        {
            transform.position += moveDir.normalized * moveSpeed * Time.deltaTime;
        }
    }

    void HandleInteract()
    {
        bool pressed = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            pressed = true;
        }
#else
        if (Input.GetKeyDown(interactKey))
        {
            pressed = true;
        }
#endif

        if (pressed && !isInteracting)
        {
            isInteracting = true;
            interactTimer = 0f;
            Debug.Log("觸發互動動作！");
        }

        if (!isInteracting) return;

        interactTimer += Time.deltaTime;
        float t = Mathf.Clamp01(interactTimer / interactDuration);

        if (interactJoint != null)
        {
            float smooth = Mathf.Sin(t * Mathf.PI);
            interactJoint.localRotation = initialJointRot * Quaternion.Euler(interactAngleOffset * smooth);
        }

        if (interactTimer >= interactDuration)
        {
            isInteracting = false;
            interactTimer = 0f;
        }
    }
}