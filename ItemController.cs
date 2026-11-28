using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = -3.0f;

    void Update()
    {
        transform.Translate(0, dropSpeed * Time.deltaTime, 0);

        if (transform.position.y < -1.0f)
        {
            Destroy(gameObject);
        }
    }
}
