using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class player_movement : MonoBehaviour
{
    Rigidbody rb;
    public float floatHeight;
    public float jumpforce;
    public float movespeed;
    public float sprintspeed;
    public float mouseSensitivity;
    public Camera playerCamera;
    bool jumopressed;
    float cameraPitch=0f;

    public float maxsprint=8f;
    float sprint; 
    public Image sprintbar;

    float elapsed;

    IEnumerator FadeOutFOV(){
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            elapsed = Mathf.Min(elapsed, 1f);
            playerCamera.fieldOfView = Mathf.Lerp(60f, 75f, elapsed);
            yield return null;
        }
    }

    IEnumerator FadeInFOV(){
        while (elapsed > 0f)
        {
            elapsed -= Time.deltaTime;
            elapsed = Mathf.Max(elapsed, 0f);
            playerCamera.fieldOfView = Mathf.Lerp(60f, 75f, elapsed / 1f);
            yield return null;
        }
    }
    void Start(){
        sprint=maxsprint;
        rb=GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void jump(){
        rb.AddForce(Vector3.up * jumpforce, ForceMode.Impulse);
    }

    void move(){
        Vector3 v = rb.linearVelocity;
        Vector3 input = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
            input.z += 1f;
        if (Input.GetKey(KeyCode.S)) 
            input.z -= 1f;
        if (Input.GetKey(KeyCode.D)) 
            input.x += 1f;
        if (Input.GetKey(KeyCode.A)) 
            input.x -= 1f;
        if (input.sqrMagnitude > 1f) 
            input.Normalize();
        Vector3 worldMove;
        if(Input.GetKey(KeyCode.LeftShift) && sprint>0f){
            worldMove = transform.TransformDirection(input) * sprintspeed;
        }
        else {
            worldMove = transform.TransformDirection(input) * movespeed;
        }
        v.x = worldMove.x;
        v.z = worldMove.z;
        rb.linearVelocity = v;
    }

    void RotateWithMouse(){
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);
        playerCamera.transform.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);
    }

    void Update(){
        RotateWithMouse();
        if(Input.GetKeyDown(KeyCode.Space) && Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, floatHeight * 1.5f))
            jumopressed=true;
        if(Input.GetKey(KeyCode.LeftShift) && sprint>0f){
            sprint-=Time.deltaTime;
            if(rb.linearVelocity!=Vector3.zero){
                StopAllCoroutines();
                StartCoroutine(FadeOutFOV());
            }
        }
        else if(!Input.GetKey(KeyCode.LeftShift) && sprint<maxsprint){
            sprint+=Time.deltaTime;
            StopAllCoroutines();
            StartCoroutine(FadeInFOV());
        }
        sprintbar.fillAmount=sprint/maxsprint;
    }

    void FixedUpdate(){
        if (rb.linearVelocity.y < 0)
            rb.AddForce(Vector3.down * Physics.gravity.magnitude, ForceMode.Acceleration);
        if(jumopressed==true){
            jump();
            jumopressed=false;
        }
        if(Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, floatHeight * 1.5f)){
            move();
        }
    }


    public IEnumerator AddSpeed(float sec,float madd,float sadd){
        movespeed+=madd;
        sprintspeed+=sadd;
        yield return new WaitForSeconds(sec);
        movespeed-=madd;
        sprintspeed-=sadd;
        if(movespeed<0f)
            movespeed=0f;
        if(sprintspeed<0f)
            sprintspeed=0f;
    }

    public IEnumerator AddJump(float sec,float jadd){
        jumpforce+=jadd;
        yield return new WaitForSeconds(sec);
        jumpforce-=jadd;
        if(jadd<0f)
            jadd=0f;
    }
}
