using UnityEngine;

public class CustomerAI : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public Transform shopSpot;
    public Transform exitSpot;
    public int productPrice = 25;

    private bool hasBought = false;
    private float waitTimer = 1.5f;

    void Update()
    {
        if (!hasBought)
        {
            MoveTowards(shopSpot.position);

            // Folosim distanta doar pe orizontala (X si Z), ignorand inaltimea Y
            float dist = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.z),
                new Vector2(shopSpot.position.x, shopSpot.position.z)
            );

            if (dist < 0.6f)
            {
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0f)
                {
                    TryBuyProduct();
                }
            }
        }
        else
        {
            MoveTowards(exitSpot.position);

            float distExit = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.z),
                new Vector2(exitSpot.position.x, exitSpot.position.z)
            );

            if (distExit < 0.6f)
            {
                hasBought = false;
                waitTimer = 3f;
            }
        }
    }

    void MoveTowards(Vector3 target)
    {
        Vector3 targetPos = new Vector3(target.x, transform.position.y, target.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        transform.LookAt(targetPos);
    }

    void TryBuyProduct()
    {
        GameObject[] products = GameObject.FindGameObjectsWithTag("Pickup");

        foreach (GameObject prod in products)
        {
            if (Vector3.Distance(transform.position, prod.transform.position) < 5.0f && prod.transform.parent == null)
            {
                Destroy(prod);
                if (GameManager.instance != null)
                {
                    GameManager.instance.AddMoney(productPrice);
                }
                hasBought = true;
                return;
            }
        }

        waitTimer = 1.5f;
    }
}
