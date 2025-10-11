using UnityEngine;

public class Waste : MonoBehaviour
{
    bool falling = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 startPos = transform.position;
        Vector3 newPos = new Vector3(startPos.x,-13);
        if (transform.position.y < -13)  {
            falling = false;
        }
        if (!falling) {
            transform.position = newPos;
        }
    }
}
