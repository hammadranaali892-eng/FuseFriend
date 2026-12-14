using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Door : MonoBehaviour
{
    public PressureSwitch[] switches;
    public Vector3 openOffset = new Vector3(0, 4.5f, 0);
    public float speed = 6f;

    Rigidbody rb;
    Vector3 closedPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        closedPos = transform.position;
    }

    void FixedUpdate()
    {
        bool open = false;
        foreach (PressureSwitch s in switches)
            if (s != null && s.Pressed) open = true;   // ANY pressed switch opens it

        Vector3 target = open ? closedPos + openOffset : closedPos;
        rb.MovePosition(Vector3.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime));
    }
}