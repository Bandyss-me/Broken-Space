using UnityEngine;
using UnityEngine.SceneManagement;

public class restarttimer : MonoBehaviour
{
    float timer=0f;
    void Update()
    {
        timer+=Time.deltaTime;
        if(timer>2f)
            SceneManager.LoadScene("Broken_space_mall");
    }
}
