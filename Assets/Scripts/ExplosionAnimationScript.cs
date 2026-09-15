using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    public Sprite[] explosionFrames;
    public float framesPerSecond = 15f;
    
    private SpriteRenderer sr;
    private float timer = 0f;
    private int currentFrame = 0;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (explosionFrames.Length > 0) {
            sr.sprite = explosionFrames[0];
        }
    }

    void Update()
    {
        if (explosionFrames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer -= 1f / framesPerSecond;
            currentFrame++;

            if (currentFrame >= explosionFrames.Length) {
                Destroy(gameObject);
            } else {
                sr.sprite = explosionFrames[currentFrame];
            }
        }
    }
}