using UnityEngine;
using UnityEngine.SceneManagement;

public class mall_script : MonoBehaviour
{
    float timer=0f;
    public GameObject gbs;

    void Update()
    {
        timer+=Time.deltaTime;
        if (timer > 10f)
        {
            gbs.SetActive(true);
        }
        if(timer > 20f)
        {
            Collider col=GetComponent<CapsuleCollider>();
            col.enabled=false;
        }
        if (timer > 22f)
        {
            SceneManager.LoadScene("backrooms");
        }
    }
}
