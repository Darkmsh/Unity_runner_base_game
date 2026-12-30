using UnityEditor;
using UnityEngine;

public class cubes : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            print("you lose");
            EditorApplication.isPlaying = false;
            Application.Quit();
        }
    }
}
