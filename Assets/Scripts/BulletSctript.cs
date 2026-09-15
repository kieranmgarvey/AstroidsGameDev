using UnityEngine;

public class BulletSctript : MonoBehaviour
{
    public float speed = 30f;
    public float lifeTime = 2f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(0, speed * Time.deltaTime, 0);
    }
}
