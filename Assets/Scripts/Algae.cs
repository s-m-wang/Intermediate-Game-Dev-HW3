using UnityEngine;

public class Algae : MonoBehaviour
{
    float reproductionTimer = 0f;
    float finish = 5f;
    public LayerMask collisionLayer; // Assign the layer of your objects in the Inspector
    public float overlapRadius = 0.5f;
    GameObject touchingObj;
    [SerializeField]
    GameObject algaePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reproductionTimer += Time.deltaTime;
        if (reproductionTimer > finish)
        {
            Vector3 newPos = new Vector3(transform.position.x + Random.Range(-1, 1), transform.position.y + Random.Range(-1, 2));
            Collider2D hitCollider = Physics2D.OverlapCircle(newPos, 0, collisionLayer);
            if (hitCollider == null) {
                 Instantiate(algaePrefab,newPos,Quaternion.identity);
            }
            reproductionTimer = 0f;
        }
    }
}
