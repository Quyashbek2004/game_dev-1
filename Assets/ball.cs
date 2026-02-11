using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 0.001f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Launch();
    }

    void Launch()
    {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);

        Vector2 direction = new Vector2(x, y).normalized;
        rb.velocity = direction * speed;
    }

    public void ResetBall()
    {
        rb.velocity = Vector2.zero;
        transform.position = Vector2.zero;
        Launch();
    }
    private void OnCollisionEnter2D(Collision2D collision){
        // Tag your top/bottom walls as "Wall" in the Inspector
        if (collision.gameObject.CompareTag("Wall"))
        {
            // This ensures the ball maintains its speed 
            // and doesn't get stuck on the wall
            rb.velocity = rb.velocity.normalized * speed;
        }
    }
}
