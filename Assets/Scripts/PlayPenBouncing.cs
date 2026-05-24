using UnityEngine;

public class PlayPenBouncing : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public Vector3 velocity;

    [Header("Bounce Zone")]
    public FenceZone fenceZone;

    void Start()
    {
        // Give a random diagonal direction
        Vector3 dir = new Vector3(
            Random.Range(-1f, 1f),
            0,
            Random.Range(-1f, 1f)
        ).normalized;

        velocity = dir * speed;
    }

    void Update()
    {
        Move();
        Bounce();
        FaceMovementDirection();
    }

    void Move()
    {
        transform.position += velocity * Time.deltaTime;
    }

    void Bounce()
    {
        Vector3 pos = transform.position;

        // Bounce on X walls
        if (pos.x <= fenceZone.minX)
        {
            pos.x = fenceZone.minX;
            velocity.x = Mathf.Abs(velocity.x); // reflect right
        }
        else if (pos.x >= fenceZone.maxX)
        {
            pos.x = fenceZone.maxX;
            velocity.x = -Mathf.Abs(velocity.x); // reflect left
        }

        // Bounce on Z walls
        if (pos.z <= fenceZone.minZ)
        {
            pos.z = fenceZone.minZ;
            velocity.z = Mathf.Abs(velocity.z); // reflect up
        }
        else if (pos.z >= fenceZone.maxZ)
        {
            pos.z = fenceZone.maxZ;
            velocity.z = -Mathf.Abs(velocity.z); // reflect down
        }

        transform.position = pos;
    }

    void FaceMovementDirection()
{
    if (velocity.sqrMagnitude > 0.001f)
    {
        // fix where we look
        transform.rotation = Quaternion.LookRotation(velocity, Vector3.up);
    }
}
}
