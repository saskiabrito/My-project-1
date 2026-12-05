using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1.0f, -10f);
    public float smoothTime = 0.15f;
    public float pixelsPerUnit = 72f;

    [Header("Optional Bounds")]
    public bool useBounds = true;
    public Vector2 minBounds = new Vector2(-2.5f, -0.5f);
    public Vector2 maxBounds = new Vector2(39.5f, 3.5f);

    private Vector3 velocity = Vector3.zero;
    private Vector3 smoothPos;

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }

        if (target != null)
        {
            Vector3 initialPos = target.position + offset;
            if (useBounds)
            {
                initialPos.x = Mathf.Clamp(initialPos.x, minBounds.x, maxBounds.x);
                initialPos.y = Mathf.Clamp(initialPos.y, minBounds.y, maxBounds.y);
            }
            initialPos.z = offset.z;
            smoothPos = initialPos;
            transform.position = SnapToPixel(smoothPos);
        }
        else
        {
            smoothPos = transform.position;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        if (useBounds)
        {
            desired.x = Mathf.Clamp(desired.x, minBounds.x, maxBounds.x);
            desired.y = Mathf.Clamp(desired.y, minBounds.y, maxBounds.y);
        }
        desired.z = offset.z;

        smoothPos = Vector3.SmoothDamp(smoothPos, desired, ref velocity, smoothTime);
        transform.position = SnapToPixel(smoothPos);
    }

    private Vector3 SnapToPixel(Vector3 pos)
    {
        if (pixelsPerUnit <= 0f) return pos;
        float x = Mathf.Round(pos.x * pixelsPerUnit) / pixelsPerUnit;
        float y = Mathf.Round(pos.y * pixelsPerUnit) / pixelsPerUnit;
        return new Vector3(x, y, pos.z);
    }
}
