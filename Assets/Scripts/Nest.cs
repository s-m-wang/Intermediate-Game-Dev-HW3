using UnityEngine;

public class Nest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject [] algae = GameObject.FindGameObjectsWithTag("food");
        if (algae.Length > 200) {
            Destroy(gameObject);
        }
    }
}
