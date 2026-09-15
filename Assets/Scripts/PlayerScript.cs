using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float turnSpeed = 200f;
    public ParticleSystem RocketBoosterEffects;
    public Vector3 playerPosition;
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    private bool isInvulnerable = false;
    private bool isDead = false;

    public GameObject explosionPrefab;

    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (RocketBoosterEffects == null)
        {
            Transform childTransform = transform.Find("RocketBoosterEffect");
            if (childTransform != null)
            {
                RocketBoosterEffects = childTransform.GetComponent<ParticleSystem>();
            }
        } 
        if (RocketBoosterEffects != null)
        {
            var main = RocketBoosterEffects.main;
            main.loop = true;
            RocketBoosterEffects.Stop();
        }

        MakeInvulnerable(); 
    }

    public void MakeInvulnerable()
    {
        isInvulnerable = true;
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 0.5f); 
        Invoke("RemoveInvulnerability", 2f); 
    }

    void RemoveInvulnerability()
    {
        isInvulnerable = false;
        if (sr != null) sr.color = Color.white;
    }

    void Update()
    {
        if (isDead) return;

        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(0, moveSpeed * Time.deltaTime, 0);
            if (!RocketBoosterEffects.isEmitting)
            {
                RocketBoosterEffects.Play();
            }
        }
        
        if (Keyboard.current.aKey.isPressed)
        {
            turnSpeed += 100f * Time.deltaTime;
            transform.Rotate(0, 0, turnSpeed * Time.deltaTime);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            turnSpeed += 100f * Time.deltaTime;
            transform.Rotate(0, 0, -turnSpeed * Time.deltaTime);
        }

        if (Keyboard.current.spaceKey.isPressed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        if (Keyboard.current.aKey.wasReleasedThisFrame || Keyboard.current.dKey.wasReleasedThisFrame) { 
            turnSpeed = 200f; 
        }

        if (Keyboard.current.wKey.wasReleasedThisFrame)
        {
            if (RocketBoosterEffects.isEmitting)
            {
                RocketBoosterEffects.Stop();
            }
        }

        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewPos.x > 1f) { viewPos.x = 0f; }
        else if (viewPos.x < 0f) { viewPos.x = 1f; }
        if (viewPos.y > 1f) { viewPos.y = 0f; }
        else if (viewPos.y < 0f) { viewPos.y = 1f; }
        transform.position = Camera.main.ViewportToWorldPoint(viewPos);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isInvulnerable || isDead) return;

        if (other.CompareTag("Asteroid"))
        {
            StartCoroutine(RespawnSequence());
        }
    }

    IEnumerator RespawnSequence()
    {
        isDead = true;
        if (explosionPrefab != null) {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        if (sr != null) sr.enabled = false;
        if (col != null) col.enabled = false;
        if (RocketBoosterEffects != null) RocketBoosterEffects.Stop();

        GameManagerScript gm = FindFirstObjectByType<GameManagerScript>();
        if (gm != null)
        {
            gm.PlayerHit();
        }

        yield return new WaitForSeconds(1.5f);

        if (gm != null && gm.PlayerLives <= 0) {
            yield break;
        }

        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        turnSpeed = 200f;

        if (sr != null) sr.enabled = true;
        if (col != null) col.enabled = true;
        
        isDead = false;
        MakeInvulnerable();
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        }
    }
}