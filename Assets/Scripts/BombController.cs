using UnityEngine;

public class BombController : MonoBehaviour
{
    public bool isActive = false;
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [HideInInspector] public float Facing = 1f;
    float lockTimer = 0f;
    Rigidbody rb;

    Rigidbody RB
    {
        get
        {
            if (rb == null)
            {
                rb = GetComponent<Rigidbody>();
                // keep the bomb on a 2D plane
                rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            }
            return rb;
        }
    }

    // Works in both old Unity (velocity) and Unity 6 (linearVelocity)
    public Vector3 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get { return RB.linearVelocity; }
        set { RB.linearVelocity = value; }
#else
        get { return RB.velocity; }
        set { RB.velocity = value; }
#endif
    }

    void Update()
    {
        if (lockTimer > 0f) { lockTimer -= Time.deltaTime; return; }
        if (!isActive) return;

        float x = Input.GetAxisRaw("Horizontal");
        if (x != 0f) Facing = Mathf.Sign(x);

        Vector3 v = Velocity;
        Velocity = new Vector3(x * moveSpeed, v.y, 0f);

        if (Input.GetKeyDown(KeyCode.UpArrow) && IsGrounded())
            Velocity = new Vector3(Velocity.x, jumpForce, 0f);
    }

    bool IsGrounded()
    {
        float dist = GetComponent<Collider>().bounds.extents.y + 0.1f;
        return Physics.Raycast(transform.position, Vector3.down, dist, ~0, QueryTriggerInteraction.Ignore);
    }

    // Used by the explosion later
    public void Launch(Vector3 impulse)
    {
        Velocity = Vector3.zero;
        RB.AddForce(impulse, ForceMode.Impulse);
        lockTimer = 1f; // no steering for 1 second after launch
    }
}