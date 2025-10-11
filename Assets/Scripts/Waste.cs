using UnityEngine;

public class Waste : MonoBehaviour
{
    bool falling = true;
    float despawnStart = 0f;
    float despawn = 60f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        despawnStart += Time.deltaTime;
        Vector3 startPos = transform.position;
        Vector3 newPos = new Vector3(startPos.x,-13);
        if (transform.position.y < -13)  {
            falling = false;
        }
        if (!falling) {
            transform.position = newPos;
        }

        if (despawnStart > despawn) {
            Destroy(gameObject);
        }
    }
}
