using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class monster_movement : MonoBehaviour
{
    NavMeshAgent agent;
    public Transform player;
    public Animator animator;
    public float statecooldown=30f;
    float statetime=100f;
    int state;
    Vector3 destination=new Vector3(3,3,3);

    void Start()
    {
        agent=GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        RaycastHit hit;
        Debug.Log(Vector3.Distance(transform.position,player.position));
        if(Vector3.Distance(transform.position,player.position)<3f)
        {
            SceneManager.LoadScene("jumpscare");
            Debug.Log("JUMPSCARE");
        }
        if (statetime > statecooldown)
        {
            statetime=0f;
            state=Random.Range(0,3);
        }
        if (state == 0 && Vector3.Distance(destination,transform.position)>2f)
        {
            int x=Random.Range(-400,400);
            int z=Random.Range(-400,400);
            destination=new Vector3(x,0,z);
            agent.SetDestination(destination);
        }
        if (state == 1)
        {
            if(Physics.Raycast(transform.position,(player.position-transform.position).normalized,out hit, 10f))
            {
                if(hit.collider.gameObject==player.gameObject)
                    agent.isStopped = true;
                    
                else
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                }
            }
        }
        if(state == 2){
            agent.speed=7;
            agent.SetDestination(player.position);
            animator.SetBool("chasing",true);
        }
        else
        {
            animator.SetBool("chasing",false);
        }
        Debug.Log(state);
        statetime+=Time.deltaTime;
    }
}
