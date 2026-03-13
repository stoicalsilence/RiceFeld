using UnityEngine;

public class RTSCameraController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 25f;
    public float sprintSpeed = 50f;
    public float acceleration = 10f;
    public float damping = 10f;

    [Header("Edge Scrolling")]
    public bool useEdgeScrolling = true;
    public float edgeSize = 15f;

    [Header("Zoom")]
    public float zoomSpeed = 200f;
    public float minZoom = 20f;
    public float maxZoom = 80f;

    [Header("Rotation")]
    public float rotationSpeed = 100f;

    [Header("Bounds")]
    public bool useBounds = false;
    public Vector2 xBounds = new Vector2(-100, 100);
    public Vector2 zBounds = new Vector2(-100, 100);

    private Vector3 targetVelocity;
    private Vector3 currentVelocity;
    private Camera cam;

    void Awake()
    {
        cam = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        HandleMovement();
        HandleZoom();
        HandleRotation();
        ApplyDamping();
        ApplyBounds();
    }

    void HandleMovement()
    {
        Vector3 inputDir = Vector3.zero;

        // WASD / Arrow keys
        inputDir += new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        // Edge scrolling
        if (useEdgeScrolling)
        {
            if (Input.mousePosition.x < edgeSize)
                inputDir.x -= 1;
            if (Input.mousePosition.x > Screen.width - edgeSize)
                inputDir.x += 1;
            if (Input.mousePosition.y < edgeSize)
                inputDir.z -= 1;
            if (Input.mousePosition.y > Screen.height - edgeSize)
                inputDir.z += 1;
        }

        inputDir = inputDir.normalized;

        // Convert input direction relative to camera forward/right
        Vector3 forward = transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0;
        right.Normalize();

        Vector3 moveDir = forward * inputDir.z + right * inputDir.x;

        float zoomT = Mathf.InverseLerp(minZoom, maxZoom, cam.transform.localPosition.y);

        float zoomMultiplier = Mathf.Lerp(1, 4, zoomT);
        // 1x speed when zoomed in
        // 4x speed when zoomed out

        float baseSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

        targetVelocity = moveDir * baseSpeed * zoomMultiplier;

        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);

        transform.position += currentVelocity * Time.deltaTime;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            Vector3 pos = cam.transform.localPosition;
            pos.y -= scroll * zoomSpeed * Time.deltaTime;
            pos.y = Mathf.Clamp(pos.y, minZoom, maxZoom);
            cam.transform.localPosition = pos;
        }
    }

    void HandleRotation()
    {
        if (Input.GetKey(KeyCode.Q))
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.E))
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // Middle mouse drag rotation
        if (Input.GetMouseButton(2))
        {
            float mouseX = Input.GetAxis("Mouse X");
            transform.Rotate(Vector3.up, mouseX * rotationSpeed * Time.deltaTime, Space.World);
        }
    }

    void ApplyDamping()
    {
        currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, damping * Time.deltaTime);
    }

    void ApplyBounds()
    {
        if (!useBounds) return;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, xBounds.x, xBounds.y);
        pos.z = Mathf.Clamp(pos.z, zBounds.x, zBounds.y);
        transform.position = pos;
    }
}