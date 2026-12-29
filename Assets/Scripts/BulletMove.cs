using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BulletMove : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 currentPosition;
    private Vector3 previousPosition;
    private float distanse;
    public EnemyMove enemyMove;
    public float power = 0.0f;

    public GameObject blood;
    // Start is called before the first frame update
    void Start()
    {
        power = 100.0f;
        currentPosition = transform.position;   //생성됬었던 위치를 저장한다.
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.AddForce(transform.rotation*Vector3.forward * power);
    }

    private void FixedUpdate()
    {
       
    }
    // Update is called once per frame
    void Update()
    {
        previousPosition = transform.position;
        
        distanse = (currentPosition - previousPosition).magnitude;
        if(distanse > 100) 
        {
            Destroy(gameObject);
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Head"))
        {

            enemyMove = other.GetComponentInParent<EnemyMove>();
            enemyMove.hp -= 100.0f;
            for (int i = 0; i < 10; i++)
            {
                Vector3 pos = transform.position + Random.insideUnitSphere - rb.velocity.normalized;
                Vector3 lookPos = (pos - transform.position).normalized;       //바깥 방향을 향하는 방향벡터
   

                GameObject newObject = Instantiate(blood, transform.position, Quaternion.LookRotation(lookPos));

                Rigidbody rigidbody = newObject.GetComponent<Rigidbody>();
                rigidbody.AddForce(lookPos * 50);


                Destroy(newObject, 2);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Body"))
        {

            enemyMove = other.GetComponentInParent<EnemyMove>();
            enemyMove.hp -= 25.0f;
            for (int i = 0; i < 10; i++)
            {
                Vector3 pos = transform.position + Random.insideUnitSphere * 1 - rb.velocity.normalized;
                Vector3 lookPos = (pos - transform.position).normalized;       //바깥 방향을 향하는 방향벡터


                GameObject newObject = Instantiate(blood, pos, Quaternion.LookRotation(lookPos));

                Rigidbody rigidbody = newObject.GetComponent<Rigidbody>();
                rigidbody.AddForce(lookPos * 20);


                Destroy(newObject, 2);
            }
            Destroy(gameObject);
        }
    }
}
