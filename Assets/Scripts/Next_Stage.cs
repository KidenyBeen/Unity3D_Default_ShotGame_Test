using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Next_Stage : MonoBehaviour //이거 계단 프리팹안에 넣어가서 설계상. 트리거 충돌체가 2개 존재하고 첫 번쨰는 무조건 밑에 트리거가 활성화되고
{
    public UI_Control uiControl;

    public GameObject perviousStage;
    public GameObject nextStage;

    public GameObject[] stages; //맵의 유형을 3가지로 지정. 프리팹으로 갖고있을 것이다.
    public Stage_Level perviousStageLevel;
    public Stage_Level nextStageLevel;
    public Enemy_Spawn nextStageSpawn;


    public GameObject downDoor;//본인이 갖고있는
    public GameObject nextStageTrigger;
    public GameObject perviousStageTrigger;

    private int triggerCount = 0;   //1일땐 다음 스테이지에 트리거에 접근한다 

    public int scorePervious;   //클리어한 맵의 스코어 점수를 가져와서 저장 해줄거고.
    // Start is called before the first frame update
    void Start()
    {
        perviousStage = GameObject.FindGameObjectWithTag("Map");    //생성되어있는 MAP 프리팹을 읽어서 저장해
        perviousStageLevel = perviousStage.GetComponent<Stage_Level>(); //해당 Stage_Level 접근해서 다음 스테이지 맵에 전달해줄것이다.

        downDoor.SetActive(false);
        print("우선 내가 확인할려했값이야"+stages.Length);
        for (int i = 0; i < stages.Length; i++)
        {
            print(stages[i].name);
        }

        uiControl = GameObject.Find("Directional Light").GetComponent<UI_Control>();
    }

    // Update is called once per frame
    void NextStageRandomSpawn()
    {
        Vector3 stagePosition = perviousStage.transform.position;
        stagePosition.y += 7;   //계단의 높이가 7입니다.
        int radomI = Random.Range(0, stages.Length);
        nextStage = Instantiate(stages[radomI], stagePosition, Quaternion.identity);    //stages에 저장되어있는 맵이 랜덤하게 생성될것입니다.
        nextStageLevel = nextStage.GetComponent<Stage_Level>();
        nextStageSpawn =nextStage.GetComponent<Enemy_Spawn>();
        nextStageLevel.stage_level = perviousStageLevel.stage_level;    //이전에 맵에 정보를 가져옵니다.
        nextStageLevel.stagePoint = perviousStageLevel.stagePoint;
        nextStageLevel.stageSpawnRate = perviousStageLevel.stageSpawnRate;
        nextStageLevel.stageEnemysCount = perviousStageLevel.stageEnemysCount;

        nextStageLevel.stagePoint += 50 * perviousStageLevel.stage_level;
        nextStageLevel.stage_level += 1;
        if (nextStageLevel.stageSpawnRate > 1)  //1초 밑으로는 떨어지지 않을것이다. 너무 빨리 스폰되면 안되니까. 
        {
            nextStageLevel.stageSpawnRate -= 0.5f;  //다음 스테이지로 넘어갈때 조절을 위해서 따로 따로 저장해준다.
            nextStageSpawn.spawnInterval = nextStageLevel.stageSpawnRate;
        }
        nextStageLevel.stageEnemysCount += 5;   //
        nextStageSpawn.maxSapwns = nextStageLevel.stageEnemysCount;

        uiControl.IclearLevel = perviousStageLevel.stage_level; //클리어한 스테이지 정보를 전달해준다.
        uiControl.stagePointManage = nextStage.GetComponent<Stage_Clear>(); //새로운 맵이 생길때 마다 다음 맵의 Stage_Clear를 참조시켜 Scroe를 읽어들이게 한다.
        
        print("nextStageLevel.stageSpawnRate" + nextStageLevel.stageSpawnRate);
        print("nextStageLevel.stageEnemysCount" + nextStageLevel.stageEnemysCount);
        Destroy(perviousStage,2);
    }
    public void StartTrigger(GameObject other)
    {
        if (triggerCount == 0)  //아직 계단안으로 안들간거
        {
            triggerCount = 1;
            nextStageTrigger.SetActive(false); //아래 트리거 박스를 비활성화
            perviousStageTrigger.SetActive(true);  //위에 트리거 박스를 활성화
            downDoor.SetActive(true);   //아래에 입구문을 닫는다.
            NextStageRandomSpawn();
        }
        else
        {
            triggerCount = 0;
            perviousStageTrigger.SetActive(false);  //더 이상 맵에 새로운 맵 생성이나 그런걸 방지하기위해 모든 트리거를 종료.
            Destroy(gameObject,2);
        }
    }
  
}
