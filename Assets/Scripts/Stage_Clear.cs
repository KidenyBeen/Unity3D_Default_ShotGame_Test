using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stage_Clear : MonoBehaviour
{
    public GameObject steps;    //게임 클리어시 계단 생성.
    public Stage_Level levelCurrent;      //새롭게 생성된 맵의 Level

    public Enemy_Spawn enemySpawn; // 
    public Transform door;
    public int score; //현재 스테이지에 포인트 스테이지 포인트는 계속 가산되면서 갱신될것이다.
    public bool clearCheck; //게임을 클리어한지 확인해준다.
    // Start is called before the first frame update
    void Start()
    {
        enemySpawn = GetComponent<Enemy_Spawn>();   //본인이 갖는걸 가져올 수 있다.
        levelCurrent = GetComponent<Stage_Level>();
        door = transform.Find("Door");
        clearCheck = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (score >= levelCurrent.stagePoint && !clearCheck)   //클리어 조건에 해당하는 값보다 크거나 같으면 클리어 
        {
       
            door.gameObject.SetActive(false);   //생성됬던 도어를 다시 없애준다.
            Vector3 stepsPosition = new Vector3(3.391046f, 7.170647f, 9.039395f);   //계단을 생성 해준다.
            stepsPosition.y += 7 * (levelCurrent.stage_level - 1);
            Instantiate(steps, stepsPosition, Quaternion.identity);
            clearCheck = true;
            enemySpawn.spawnActive = false;
            for(int i = enemySpawn.spawnedEnemys.Count-1; i >= 0; i--) //현재 남아있는 적들 전부 제거
            {
                Destroy(enemySpawn.spawnedEnemys[i]);
            }
            enemySpawn.spawnedEnemys.Clear();
        }
    }
}
