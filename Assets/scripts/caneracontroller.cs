using UnityEngine;

public class caneracontroller : MonoBehaviour
{
    // Flexible top-down camera controller
    public float moveSpeed = 10f;
    public float dragSpeed = 0.5f;
    public float fast = 2f;
    public float slow = 0.5f;

    public float zoom = 15f;
    public float minY = 5f;
    public float maxY = 60f;

    public bool rotate = true;
    public float rotSpeed = 120f;
    public float pitchMin = 20f;
    public float pitchMax = 80f;

    public bool clamp = true;
    public float xMin = -50f, xMax = 50f;
    public float zMin = -50f, zMax = 50f;

    public KeyCode keyFast = KeyCode.LeftShift;
    public KeyCode keySlow = KeyCode.LeftControl;
    public KeyCode keyReset = KeyCode.R;

    private void Update()
    {
        float mul = 1f;
        if (Input.GetKey(keyFast)) mul *= fast;
        if (Input.GetKey(keySlow)) mul *= slow;

        HandlePan(mul);    // WASD pan + middle-mouse drag
        HandleZoom();      // Wheel zoom (height clamp)
        HandleRotate();    // Right-mouse yaw/pitch
        HandleReset();
        ApplyBounds();
    }

    private void HandlePan(float speedMul)
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 right = transform.right; right.y = 0f; right.Normalize();
        Vector3 forward = transform.forward; forward.y = 0f; forward.Normalize();

        Vector3 wasdMove = (right * h + forward * v) * moveSpeed * speedMul * Time.deltaTime;

        if (Input.GetMouseButton(2))
        {
            float dx = Input.GetAxis("Mouse X");
            float dy = Input.GetAxis("Mouse Y");
            Vector3 dragMove = (-right * dx - forward * dy) * dragSpeed * (moveSpeed * 0.5f) * Time.deltaTime;
            wasdMove += dragMove;
        }

        transform.position += wasdMove;
    }

    private void HandleZoom()
    {
        float wheel = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(wheel) > 0.0001f)
        {
            Vector3 dir = transform.forward;
            Vector3 delta = dir * (wheel * zoom);
            Vector3 next = transform.position + delta;
            next.y = Mathf.Clamp(next.y, minY, maxY);
            transform.position = next;
        }
    }

    private void HandleRotate()
    {
        if (!rotate) return;
        if (Input.GetMouseButton(1))
        {
            float yaw = Input.GetAxis("Mouse X") * rotSpeed * Time.deltaTime;
            float pitch = -Input.GetAxis("Mouse Y") * rotSpeed * Time.deltaTime;

            transform.Rotate(0f, yaw, 0f, Space.World);

            Vector3 euler = transform.eulerAngles;
            float x = euler.x;
            if (x > 180f) x -= 360f;
            x = Mathf.Clamp(x + pitch, pitchMin, pitchMax);
            euler.x = x < 0f ? x + 360f : x;
            transform.eulerAngles = new Vector3(euler.x, transform.eulerAngles.y, 0f);
        }
    }

    private void HandleReset()
    {
        if (Input.GetKeyDown(keyReset))
        {
            Vector3 pos = transform.position;
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            transform.position = pos;
            transform.rotation = Quaternion.Euler(60f, transform.eulerAngles.y, 0f);
        }
    }

    private void ApplyBounds()
    {
        if (!clamp) return;
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, xMin, xMax);
        p.z = Mathf.Clamp(p.z, zMin, zMax);
        transform.position = p;
    }
}
