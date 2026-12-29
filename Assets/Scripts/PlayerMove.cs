using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public LayerMask groundMask;    //레이어를 읽을껀데 모든 바닥 객체는 ground라는 레이어를 할당해둔다.
    public float raycastDistance = 5.0f;
    public float speed = 5f;
    public float jumpPower = 0.0f;
    public float selfGravity = 0.0f;
    public CharacterController controller;
    public bool mouseLock_Check;
    public bool isGrounded; //땅에 닿았다는 판정.
    public Transform childCamera;   //카메라를 인스펙터에서 가져온다. 
    public float cameraRotationX =0.0f;
    public float rotateSpeed = 0.0f;
    public float mouseSensitivity = 2f;

    public Transform firePositon;
    public GameObject bullet;

    public int ammo = 0;
    public float hp = 0.0f;

    public Stage_Level currentStage;
    public Next_Stage nextStage;

    // Start is called before the first frame update
    void Start()
    {
        selfGravity = -9.8f;
        controller = GetComponent<CharacterController>();
        mouseLock_Check = true;
        rotateSpeed = 10.0f;
        hp = 100.0f;
        ammo = 10;
    }
    void fire()
    {
        if (ammo >= 0)
        {
            ammo-=1;
            Vector3 forwordV = (firePositon.position - childCamera.position).normalized;
            Quaternion forwordR = Quaternion.LookRotation(forwordV);
            Instantiate(bullet, firePositon.position, forwordR);
        }

    }
    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        if (Input.GetMouseButtonDown((0)))
        {
            fire();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ammo = 10;
        }
        if (Input.GetKeyDown(KeyCode.Escape))   //ESC 버튼을 누르면 
        {
            if(!mouseLock_Check)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                mouseLock_Check = true;
                //print("마우스를 잠궜어");

            }
            else 
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                mouseLock_Check = false;
                //print("마우스를 풀었어.");
            }

        }
        RaycastHit hit; //레이 케스트와 부딪친 값 읽어들일 부분.
        if (Physics.Raycast(transform.position, Vector3.down, out hit, raycastDistance, groundMask))
        {
            if (hit.distance < 1.2)
            {
                isGrounded = true;
            }
            else
            {
                isGrounded = false;
            }
          
        }

        if (isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                jumpPower = 15;
            }
        }
        if (jumpPower > 0.0f)
        {
            jumpPower += Time.deltaTime*selfGravity;
        }
        //print(jumpPower + "jumpPower값이야");
        float horizontalInput = Input.GetAxis("Horizontal"); // 좌우 이동 입력
        float verticalInput = Input.GetAxis("Vertical"); // 앞뒤 이동 입력

        Vector3 moveDirection = new Vector3 (horizontalInput*speed, selfGravity + jumpPower,verticalInput*speed);
        moveDirection = transform.TransformDirection(moveDirection);

        cameraRotationX -= mouseY*mouseSensitivity;
        cameraRotationX = Mathf.Clamp(cameraRotationX, -90.0f, 45.0f);
        transform.Rotate(Vector3.up * mouseX* mouseSensitivity);
        childCamera.transform.localRotation = Quaternion.Euler(cameraRotationX, 0.0f, 0.0f);

        controller.Move(moveDirection*Time.deltaTime);
  
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Trigger"))
        {
            if (other.transform.parent.CompareTag("Map"))
            {
                currentStage = other.GetComponentInParent<Stage_Level>();
                currentStage.StartTirgger(gameObject);
            }
          
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Trigger"))
        {
            if (other.transform.parent.CompareTag("Step"))
            {
                nextStage = other.GetComponentInParent<Next_Stage>();
                nextStage.StartTrigger(gameObject);
            }
        }
    }
}


