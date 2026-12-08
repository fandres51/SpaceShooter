using UnityEngine;
using System.Collections;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform TopLeft;
    [SerializeField] Transform BottomRight;
    [SerializeField] float time = 3f;
    void Start()
    {
        StartCoroutine(InstanciateCoroutine());
    }

    IEnumerator InstanciateCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(time);

            float randX = Random.Range(TopLeft.position.x, BottomRight.position.x);
            float randY = Random.Range(TopLeft.position.y, BottomRight.position.y);

            Vector3 instantiatonPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiatonPosition, Quaternion.identity);       
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
