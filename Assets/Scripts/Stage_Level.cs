using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stage_Level : MonoBehaviour
{
    public Enemy_Spawn enemyContrl;
    public Transform door;
    public int stage_level = 1;
    public int stagePoint = 10; //기본 스테이지를 깨는데 10포인트가 필요 몹 하나당 10 포인트
    public float stageSpawnRate = 3.0f;  //스테이지에 스폰 속도를 늘려준다.
    public int stageEnemysCount =10; //스테이지에 최대 량을 늘려준다.

    public float doorTriggerCount = 0;  //문이 트리거 한 번 판정할려고
    public bool gameClear;
    // Start is called before the first frame update
    void Start()
    {
        enemyContrl = GetComponent<Enemy_Spawn>();
        gameClear = false;
        door = transform.Find("Door");
        enemyContrl.spawnInterval = stageSpawnRate;
        enemyContrl.maxSapwns = stageEnemysCount;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartTirgger(GameObject other)
    {
        print("트리거 발생");
        if (doorTriggerCount == 0)
        {
            if (!gameClear)
            {
                if (other.gameObject.CompareTag("Player"))
                {
                    print("게임 시작 트리거 발생");
                    enemyContrl.spawnActive = true;
                    door.gameObject.SetActive(true);
                    doorTriggerCount++;
                    print("스테이지 레벨:" + stage_level + "스테이지 점수:" + stagePoint);
                }
            }
            else // 게임을 클리어한 상태 일 때
            {

            }
        }
    }
   
}
