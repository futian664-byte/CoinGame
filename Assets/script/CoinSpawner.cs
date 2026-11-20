using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public int count = 8;
    public float range = 4f;

    void Start()
    {
        int made = 0;
        int tries = 0;

        while (made < count && tries < 200)
        {
            tries++;
            float x = Random.Range(-range, range);
            float z = Random.Range(-range, range);

            // スタート位置(ボールの近く)には置かない
            if (Mathf.Abs(x) < 1.5f && Mathf.Abs(z) < 1.5f) continue;

            Vector3 pos = new Vector3(x, 0.5f, z);
            Instantiate(coinPrefab, pos, coinPrefab.transform.rotation);
            made++;
        }
    }
}