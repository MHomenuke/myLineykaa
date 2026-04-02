using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    private const float gravityScale = 9.8f, speedScale = 5f, jumpForce = 8f, turnSpeed = 90f;
    private float verticalSpeed = 0f, mouseX = 0f, mouseY = 0f, currentAngeleX = 0f;
    private playercontroller controller;
    [SerializeField] private Camera goCamera;
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        controller = GetComponent<playercontroller>();
    }
    private void RotateCharacter (){
        mouseX = Input.GetAxis("MouseX");
        mouseY = Input.GetAxis("Mouse Y");
        transform.Rotate(new Vector3(0f, mouseX*turnSpeed*Time.deltaTime, 0f));
        currentAngeleX+=mouseY*turnSpeed*Time.deltaTime*-1f;
        currentAngeleX=Mathf.Clamp(currentAngeleX, -60f, 60f);
        goCamera.transform.localEulerAngles = new Vector3(currentAngeleX, 0f, 0f);
        
    }
    private void MovePlayer(){
        Vector3 velocity = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        velocity = transform..Transform.TransformDirection(velocity)*speedScale;
        if(controller.isGroundedd){
            if(controller.GetButton("Jump")){
            verticalSpeed = jumpforce;
        }
        }
        verticalSpeed -=gravityScale*Time.deltaTime;
        velocity.y =verticalSpeed;
        controller.Move(velocity*Time.deltaTime);
    }


    void Update()
    {
      
    }
}
