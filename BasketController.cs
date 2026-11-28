using UnityEngine;

public class BasketController : MonoBehaviour
{
    public GameDirector director;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                float x = Mathf.Clamp(Mathf.RoundToInt(hit.point.x), -1f, 1f);
                float z = Mathf.Clamp(Mathf.RoundToInt(hit.point.z), -1f, 1f);
                transform.position = new Vector3(x, transform.position.y, z);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Apple"))
        {
            director.GetApple();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director.GetBomb();
            Destroy(other.gameObject);
        }
    }
}
