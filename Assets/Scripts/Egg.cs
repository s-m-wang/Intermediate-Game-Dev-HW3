using UnityEngine;

public class Egg : MonoBehaviour
{
    [SerializeField]
    GameObject creaturePrefab;
    float hatchTime = 0f;
    [SerializeField]
    float maxHatchTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hatchTime += Time.deltaTime;
        if (hatchTime > maxHatchTime) {
            Instantiate(creaturePrefab,transform.position,Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
