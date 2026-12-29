using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Control : MonoBehaviour
{
    public GameObject map; //시작하거나 RESTART할때 맨 처음 생성해줄 맵

    public GameObject mainCanvas;
    public GameObject gameMenuCanvas;
    public GameObject gameingCanvas;
    public GameObject gameOver;

    //mainCanvas에 할당되어있는 것들.
    public TMP_Text titleText;
    public Button startButton;
    public Button optionButton;
    public Button quitButton;

    //gameingCanvas에 할당되어있는 것들.
    public Button gameMenuButton;
    public TMP_Text playerHP;
    public TMP_Text playerAMMO;
    public TMP_Text score;

    public Stage_Clear stagePointManage;
    public GameObject player;
    public PlayerMove playerStatus;

    //gameMenuCanvas에 할당되어있는 것들.
    public Button continueButton;
    public Button backButton;

    //GamoverCanvas에 할당되어있는 것들.
    public Button restartButton;
    public Button backButton2;
    public TMP_Text clearLevel;

    public int IclearLevel = 0;
    public Stage_Level level;
    private bool deathCount;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        deathCount = false;
        Time.timeScale = 0.0f;
        mainCanvas.SetActive(true);
        gameMenuCanvas.SetActive(false);
        gameingCanvas.SetActive(false);
        gameOver.SetActive(false);

        startButton.onClick.AddListener(StartGame);
        optionButton.onClick.AddListener(ShowOptions);
        quitButton.onClick.AddListener(GameQuit);

        stagePointManage = GameObject.FindGameObjectWithTag("Map").GetComponent<Stage_Clear>(); //처음에만 지정해준다.
        level = GameObject.FindGameObjectWithTag("Map").GetComponent<Stage_Level>();
        gameMenuButton.onClick.AddListener(GameMenuOn);
        continueButton.onClick.AddListener(GameContinu);
        backButton.onClick.AddListener(GameBack);

        restartButton.onClick.AddListener(Restart);
        backButton2.onClick.AddListener(GameBack);

}

    // Update is called once per frame
    void Update()
    {
        if (playerStatus.hp <= 0 && !deathCount)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0.0f;
            gameOver.SetActive(true);
            mainCanvas.SetActive(false);
            gameMenuCanvas.SetActive(false);
            gameingCanvas.SetActive(false);
            deathCount = true;
        }
        if (gameingCanvas.activeSelf)
        {
            score.text = "Score: " + stagePointManage.score + " : " + stagePointManage.levelCurrent.stagePoint;
            playerHP.text = "HP: " + (int)playerStatus.hp;
            playerAMMO.text ="AMMO: " + playerStatus.ammo;
        }

        else if(gameOver.activeSelf) 
        {
            clearLevel.text = "CLEAR STAGE: " + IclearLevel;
        }
    }

    void StartGame()
    {
        print("스타트 버튼이 눌렸어");
        foreach (GameObject item in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(item);
        }
        foreach (GameObject item in GameObject.FindGameObjectsWithTag("Map"))
        {
            Destroy(item);
        }
        Destroy(GameObject.FindGameObjectWithTag("Step"));
        Vector3 v = new Vector3(0, 10, 0);
        player.transform.position = v;

        GameObject newMap = Instantiate(map, Vector3.zero, Quaternion.identity);
        Stage_Level level = newMap.GetComponent<Stage_Level>();
        level.stage_level = 1;
        level.stagePoint = 10;
        level.stageSpawnRate = 3.0f;
        level.stageEnemysCount = 10;
        playerStatus.hp = 100;
        Time.timeScale = 1.0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        mainCanvas.SetActive(false);
        score.text = "Score: " + 0 + " : " + 10;
        playerHP.text = "HP: " + (int)playerStatus.hp;
        playerAMMO.text = "AMMO: " + playerStatus.ammo;
        gameingCanvas.SetActive(true) ;
        deathCount =false;

    }
    void ShowOptions()
    {
        print("옵션 버튼이 눌렸어");
    }
    void GameQuit()
    {
        print("종료 버튼이 눌렸어.");
        Application.Quit();
    }

    void GameMenuOn()
    {
        Time.timeScale = 0.0f;
        gameMenuCanvas.SetActive(true);
    }
    void GameContinu()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1.0f;
        gameMenuCanvas.SetActive(false);
    }
    void GameBack()
    {
        Time.timeScale = 0.0f;
        gameMenuCanvas.SetActive(false) ;
        gameingCanvas.SetActive(false);
        mainCanvas.SetActive(true);
        gameOver.SetActive(false);
    }
    void Restart()
    {
        gameingCanvas.SetActive(true);
        foreach (GameObject item in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(item);
        }
        foreach (GameObject item in GameObject.FindGameObjectsWithTag("Map"))
        {
            Destroy(item);
        }
        Destroy(GameObject.FindGameObjectWithTag("Step"));
        //Vector3 v = new Vector3(0, 10, 0);
        //player.transform.position = v;
        Time.timeScale = 1.0f;
        GameObject newMap = Instantiate(map, Vector3.zero, Quaternion.identity);
        Stage_Level level = newMap.GetComponent<Stage_Level>();
        level.stage_level = 1;
        level.stagePoint = 10;
        level.stageSpawnRate = 3.0f;
        level.stageEnemysCount = 10;
        playerStatus.hp = 100;
        deathCount = false;
        score.text = "Score: " + 0 + " : " + 10;
        playerHP.text = "HP: " + (int)playerStatus.hp;
        playerAMMO.text = "AMMO: " + playerStatus.ammo;
        gameOver.SetActive(false);
        
    }


}
