using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public Sprite[] sprites;
    public int splitsLeft = 2;
    public float speed = 2f;

    private Rigidbody2D rb;
    private bool isDestroyed = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Start()
    {
        if (sprites.Length > 0)
        {
            GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)];
        }

        if (rb.linearVelocity == Vector2.zero)
        {
            rb.linearVelocity = Random.insideUnitCircle.normalized * speed;
        }
    }

    void Update()
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewPos.x > 1f) viewPos.x = 0f;
        else if (viewPos.x < 0f) viewPos.x = 1f;

        if (viewPos.y > 1f) viewPos.y = 0f;
        else if (viewPos.y < 0f) viewPos.y = 1f;

        Vector3 newPos = Camera.main.ViewportToWorldPoint(viewPos);
        newPos.z = 0f;
        transform.position = newPos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Asteroid>() != null)
        {
            Vector2 bounceDir = (transform.position - other.transform.position).normalized;
            rb.linearVelocity = bounceDir * speed;
            return;
        }

        if (other.CompareTag("Bullet") && !isDestroyed)
        {
            isDestroyed = true;
            Destroy(other.gameObject);

            GameManagerScript gm = FindFirstObjectByType<GameManagerScript>();
            gm.AsteroidDestroyed(splitsLeft); 
            if (splitsLeft > 0)
            {
                Vector2 splitDir = Random.insideUnitCircle.normalized;

                for (int i = 0; i < 2; i++)
                {
                    Vector2 dir = (i == 0) ? splitDir : -splitDir;
                    Vector3 spawnPos = transform.position + (Vector3)(dir * 0.3f);

                    GameObject clone = Instantiate(gameObject, spawnPos, Quaternion.identity);
                    clone.transform.localScale = transform.localScale * 0.6f;

                    clone.GetComponent<Rigidbody2D>().linearVelocity = dir * speed;

                    Asteroid cloneScript = clone.GetComponent<Asteroid>();
                    cloneScript.splitsLeft = splitsLeft - 1;
                    cloneScript.isDestroyed = false;
                }
            }

            Destroy(gameObject);
        }
    }
}