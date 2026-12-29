using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 currentPosition;
    private Vector3 previousPosition;
    private float distanse;
    public PlayerMove playerMove;
    public GameObject player;
    public float power = 0.0f;

    public GameObject blood;
    // Start is called before the first frame update
    void Start()
    {
        power = 100.0f;
        player = GameObject.FindGameObjectWithTag("Player");
        playerMove = player.GetComponent<PlayerMove>();
        currentPosition = transform.position;   //생성됬었던 위치를 저장한다.
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.AddForce(transform.rotation * Vector3.forward * power);
    }

    // Update is called once per frame
    void Update()
    {
        previousPosition = transform.position;

        distanse = (currentPosition - previousPosition).magnitude;
        if (distanse > 100)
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
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < 10; i++)
            {
                Vector3 pos = transform.position + Random.insideUnitSphere - rb.velocity.normalized;
                Vector3 lookPos = (pos - transform.position).normalized;       //바깥 방향을 향하는 방향벡터


                GameObject newObject = Instantiate(blood, transform.position, Quaternion.LookRotation(lookPos));

                Rigidbody rigidbody = newObject.GetComponent<Rigidbody>();
                rigidbody.AddForce(lookPos * 50);


                Destroy(newObject, 2);
            }
            playerMove.hp -= 10.0f;
            Destroy(gameObject);

        }
        
    }
}
