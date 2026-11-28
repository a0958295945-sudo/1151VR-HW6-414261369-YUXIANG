using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度參數")]
    public float span = 1.0f;      // 產生間隔時間
    public float speed = -3.0f;    // 掉落速度
    public int bombRatio = 2;      // 炸彈機率 (2 代表 20%)

    private float delta = 0;

    void Update()
    {
        delta += Time.deltaTime;
        if (delta > span)
        {
            delta = 0;
            GameObject item;
            int dice = Random.Range(1, 11);
            if (dice <= bombRatio)
            {
                item = Instantiate(bombPrefab);
            }
            else
            {
                item = Instantiate(applePrefab);
            }

            float x = Random.Range(-1, 2);
            float z = Random.Range(-1, 2);
            item.transform.position = new Vector3(x, 4.0f, z);
            item.GetComponent<ItemController>().dropSpeed = speed;
        }
    }
}

