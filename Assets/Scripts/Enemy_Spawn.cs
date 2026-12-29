using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spawn : MonoBehaviour
{
    public bool spawnActive;    
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public float spawnInterval = 3.0f;  //스테이지에 따라서 
    public int maxSapwns = 10;  //스테이지에 따라서 값이 바뀔 예정.

    public List<GameObject> spawnedEnemys = new List<GameObject>(); //현재 스폰된 몬스터들을 동적제어 해주는 부분.
    private float spawnTimer = 0.0f;
    // Start is called before the first frame update
    void Start()
    {
        spawnActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        print("현재 스폰:" + spawnInterval);
        if (spawnActive)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer > spawnInterval && spawnedEnemys.Count < maxSapwns)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                spawnedEnemys.Add(enemy);
                spawnTimer = 0.0f;
            }
        }
        spawnedEnemys.RemoveAll(enemy => enemy == null);    //삭제 된 오브젝트를 현재 리스트에서 삭제해준다.
    }
}
