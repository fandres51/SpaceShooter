using UnityEngine;
using UnityEngine.Serialization;
using System.Collections;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform TopLeft;
    [SerializeField] Transform BottomRight;

    [Header("Spawn interval")]
    [FormerlySerializedAs("time")]
    [SerializeField] float startInterval = 3f;
    [SerializeField] float minInterval = 0.8f;

    void Start()
    {
        StartCoroutine(InstanciateCoroutine());
    }

    IEnumerator InstanciateCoroutine()
    {
        while (true)
        {
            float interval = Mathf.Lerp(startInterval, minInterval, GameManager.Instance.Difficulty);
            yield return new WaitForSeconds(interval);

            float randX = Random.Range(TopLeft.position.x, BottomRight.position.x);
            float randY = Random.Range(TopLeft.position.y, BottomRight.position.y);

            Instantiate(enemyPrefab, new Vector3(randX, randY, 0f), Quaternion.identity);
        }
    }
}