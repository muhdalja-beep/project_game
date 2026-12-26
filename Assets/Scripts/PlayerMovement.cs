using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float sideSpeed = 8f;
    public float jumpSpeed = 10f;
    public float roadLimit = 4f;

    Rigidbody body;
    bool jumpRequested;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        var col = GetComponent<CapsuleCollider>();
        col.center = Vector3.up;
        col.height = 2f;
        col.radius = 0.7f;
    }

    void Update()
    {
        if (GameManager.Instance.State == GameState.Playing && InputHelper.JumpPressed())
            jumpRequested = true;
    }

    void FixedUpdate()
    {
        bool playing = GameManager.Instance.State == GameState.Playing;
        Vector3 v = Velocity;
        float x = playing ? InputHelper.Horizontal() * sideSpeed : 0f;
        if ((body.position.x >= roadLimit && x > 0) || (body.position.x <= -roadLimit && x < 0)) x = 0;
        v.x = x;
        // Kecepatan bertambah pelan-pelan seiring jarak (maksimal 16).
        v.z = playing ? Mathf.Min(16f, forwardSpeed + body.position.z * 0.01f) : 0f;

        bool grounded = Physics.Raycast(body.position + Vector3.up * 0.2f, Vector3.down, 0.35f,
                                        ~0, QueryTriggerInteraction.Ignore);
        if (jumpRequested && grounded) v.y = jumpSpeed;
        jumpRequested = false;
        Velocity = v;
        body.AddForce(Physics.gravity * 1.5f, ForceMode.Acceleration); // lompatan lebih responsif
    }

    Vector3 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => body.linearVelocity;
        set => body.linearVelocity = value;
#else
        get => body.velocity;
        set => body.velocity = value;
#endif
    }
}
