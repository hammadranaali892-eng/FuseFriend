using UnityEngine;

public class BombController : MonoBehaviour
{
    public bool isActive = false;
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    [HideInInspector] public float Facing = 1f;
    float lockTimer = 0f;
    bool launched = false;
    Rigidbody rb;

    Rigidbody RB
    {
        get
        {
            if (rb == null)
            {
                rb = GetComponent<Rigidbody>();
                rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            }
            return rb;
        }
    }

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

    void OnEnable() { launched = false; }

    void Update()
    {
        // after an explosion, no steering until the bomb has landed
        if (launched)
        {
            lockTimer -= Time.deltaTime;
            if (lockTimer <= 0f && IsGrounded()) launched = false;
            else return;
        }

        if (!isActive)
{
    // an inactive bomb that is standing on something should not slide
    if (IsGrounded())
        Velocity = new Vector3(0f, Velocity.y, 0f);
    return;
}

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

    public void Launch(Vector3 impulse)
    {
        Velocity = Vector3.zero;
        RB.AddForce(impulse, ForceMode.Impulse);
        launched = true;
        lockTimer = 0.4f;
    }
}