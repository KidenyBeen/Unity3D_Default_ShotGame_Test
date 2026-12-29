using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;
using UnityEngine.UIElements;

public class EnemyMove : MonoBehaviour
{

    public float hp;
    private Transform headTransform = null;
    private Stage_Level level;  //스테이지에 레벨 속성에 몬스터의 속도라던가, 체력같은걸 강화 해줄 수도있으니까 읽어올려고.
    private Stage_Clear clear;
    private GameObject map;

    public float  activeTime = 0.0f;        //
    public float shotTime = 0.0f;       //

    public bool findgo = false;

    LayerMask layerMask;    //플레이어만 추적을 위해서.

    public Vector3 playerPosition;  //계속 위치를 추적해서 저장할 좌표.
    private Vector3 perviousPlayerPosition;

    public float rotatinoSpeed;

    public Transform firePositon;   // 총알 발사 관련.
    public GameObject bullet;

    public UI_Control ui_Control;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        map = GameObject.FindGameObjectWithTag("Map");  //현재 스테이지에 맵을 가져온다.
        level = map.GetComponent<Stage_Level>(); //현재 맵의 레벨 또한 가져와준다.
        clear = map.GetComponent<Stage_Clear>(); //혅재 맵의 클리어 함수에 접근
        layerMask = LayerMask.GetMask("Player", "Obstacle");
        rotatinoSpeed = 100.0f;

        hp = 100;
        rb = GetComponent<Rigidbody>();

        foreach (Transform child in transform)
        {
            if (child.CompareTag("Head"))
            {
                headTransform = child;
                break;
            }
        }
    }

    void Shot()
    {
        Vector3 forwordV = (playerPosition - firePositon.position ).normalized;
        Quaternion forwordR = Quaternion.LookRotation(forwordV);
        Instantiate(bullet, firePositon.position, forwordR);
    }
   

    // Update is called once per frame
    void Update()
    {

        if (findgo)    //플레이어를 계속 감지하고 있는 상태.
        {
            Vector3 dirctionToPlayer = (perviousPlayerPosition - transform.position).normalized;
            dirctionToPlayer.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(dirctionToPlayer, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * rotatinoSpeed);
            if ((transform.position - perviousPlayerPosition).magnitude > 10)
            {
                transform.Translate(Vector3.forward * Time.deltaTime * 3, Space.Self);
            }
            headTransform.LookAt(perviousPlayerPosition);
            if ((transform.position - perviousPlayerPosition).magnitude < 25)
            {
                shotTime += Time.deltaTime;
                if (shotTime > 2)
                {
                    Shot();
                    shotTime = 0.0f;
                }
            }
        }
       
        Vector3 reyDirection = (playerPosition - transform.position).normalized;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, reyDirection, out hit, 100,layerMask))
           {
            if (hit.collider.CompareTag("Player"))
            {
                print("추적중2");
                perviousPlayerPosition = hit.collider.transform.position;
                findgo = true;  //발견상태
            }
            else
            {
                findgo = false;
            }
            
            }
        
        if (hp <= 0)    //죽는 판정
        {
            clear.score += 10;  //몹을 제거할때마다  스코어 올리기.
            Destroy(gameObject);
        }

    }
    private void OnTriggerStay(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            print("충돌 처리 중이야");
            playerPosition = other.transform.position;
        }
    }
}
