using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = -5f;
    // [SerializeField] private float lifeTime = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed *= GameManager.Instance.SpeedMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;

        if (transform.position.y < GameManager.Instance.BottomLimitY)
        {
            GameManager.Instance.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.TryGetComponent<Shot>(out _))
    {
        GameManager.Instance.AddKill();
        Destroy(collision.gameObject); // el disparo desaparece al impactar
        Destroy(gameObject);
    }
}
}
