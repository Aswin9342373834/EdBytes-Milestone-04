using UnityEngine;

public class PracticePlayer : MonoBehaviour
{
    public bool won;
    public Vector3 spawn;
    Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spawn = transform.position;
    }

    void FixedUpdate()
    {
        if (won)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        float horizontal = Input.GetAxisRaw("Horizontal");
        body.linearVelocity = new Vector2(horizontal * 4f, body.linearVelocity.y);
    }

    void Update()
    {
        if (won) return;
        bool grounded = false;
        foreach (Collider2D candidate in Physics2D.OverlapCircleAll((Vector2)transform.position + Vector2.down * 0.65f, 0.12f))
        {
            if (!candidate.isTrigger && candidate.attachedRigidbody != body)
                grounded = true;
        }
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, 7f);
        }
    }

    public void Respawn()
    {
        transform.position = spawn;
        if (body != null)
        {
            body.position = spawn;
            body.linearVelocity = Vector2.zero;
        }
    }
}
