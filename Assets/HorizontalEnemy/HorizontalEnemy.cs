using System.Collections;
using UnityEngine;

public class HorizontalEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 3f;

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float minFireDelay = 0.5f;
    [SerializeField] float maxFireDelay = 2.5f;

    float direction;

    void Start()
    {
        speed *= GameManager.Instance.SpeedMultiplier;

        direction = Random.value < 0.5f ? -1f : 1f;
        StartCoroutine(FireCoroutine());
    }

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        float x = transform.position.x;
        if (direction > 0 && x >= GameManager.Instance.RightLimitX)
            direction = -1f;
        else if (direction < 0 && x <= GameManager.Instance.LeftLimitX)
            direction = 1f;
    }

    IEnumerator FireCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minFireDelay, maxFireDelay));
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Shot>(out _))
        {
            GameManager.Instance.AddKill();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}