using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{

    private InputAction moveAction;
    private InputAction sprintAction;
    private Animator anim;
    public float velFactor=0.05f;
    public Vector2 currDir;

    public float maxX=25.0f;
    public float minX=-25.0f;
    public float minY=-25.0f;
    public float maxY=25.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currDir=new Vector2(1,0);
    }

    private void OnEnable(){
        moveAction=InputSystem.actions.FindAction("Move");
        sprintAction=InputSystem.actions.FindAction("Sprint");
        sprintAction.started+=OnSprintStart;
        sprintAction.performed+=OnSprintEnd;
        anim=gameObject.GetComponent<Animator>();
    }

    private void OnSprintStart(InputAction.CallbackContext context)
    {
        velFactor*=2;
    }

    private void OnSprintEnd(InputAction.CallbackContext context)
    {
        velFactor/=2;
    }

    bool WithinBounds()
    {
        float x=transform.position.x;
        float y=transform.position.y;
        if(y>maxY||y<minY) return false;
        if(x>maxX||x<minX) return false;
        return true;
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat("X",currDir.x);
        anim.SetFloat("Y",-currDir.y);
        Vector2 velocity=moveAction.ReadValue<Vector2>()*velFactor*Time.deltaTime;
        if(!WithinBounds()) velocity=new Vector2(0,0);
        if(velocity.sqrMagnitude>0.0f) {
            currDir=velocity.normalized;
            anim.SetBool("isMoving",true);
        }
        else anim.SetBool("isMoving",false);
        anim.SetFloat("velX",velocity.x);
        anim.SetFloat("velY",-velocity.y);
        transform.position=new Vector2(transform.position.x+velocity.x,transform.position.y+velocity.y);
    }
}
