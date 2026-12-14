using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 travel = new Vector3(6, 0, 0);
    public float secondsPerTrip = 3f;

    Rigidbody rb;
    GameManager gm;
    Vector3 startPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        startPos = transform.position;
    }

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
    }

    void FixedUpdate()
    {
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.fixedTime / secondsPerTrip, 1f));
        Vector3 newPos = startPos + travel * t;
        Vector3 delta = newPos - rb.position;

        // carry any bomb standing on top (sideways only, the platform pushes upward by itself)
        Bounds sensor = new Bounds(
            rb.position + Vector3.up * (transform.lossyScale.y / 2f + 0.3f),
            new Vector3(transform.lossyScale.x, 0.8f, 2f));

        Carry(gm.red, sensor, delta);
        Carry(gm.blue, sensor, delta);
        Carry(gm.big, sensor, delta);

        rb.MovePosition(newPos);
    }

    void Carry(BombController b, Bounds sensor, Vector3 delta)
    {
        if (b == null || !b.gameObject.activeInHierarchy) return;
        if (!b.GetComponent<Collider>().bounds.Intersects(sensor)) return;

        Rigidbody brb = b.GetComponent<Rigidbody>();
        brb.position += new Vector3(delta.x, 0f, 0f);
    }
}