using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public AudioSource myCDPlayer;
    public AudioClip bgMusic;
    [SerializeField]
    KeyCode key;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(key)) {
             SceneManager.LoadScene("Simulator");
        }
        myCDPlayer.loop = true;
    }
}
