using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    private static GameManager _instance;
    public static GameManager instance
    {
        get
        {
            if (!_instance)
            {
                _instance = GameObject.FindObjectOfType<GameManager>();
                if (!_instance)
                {
                    GameObject container = new GameObject();
                    container.name = "GameManagerContainer";
                    _instance = container.AddComponent(typeof(GameManager)) as GameManager;
                }
            }
            return _instance;
        }
    }

    public static bool gameOver = false;
    public Vector2 savePos;
    public float TimeScale = 1.0f;
    public GUISkin systemText;
    
    [HideInInspector]
    public playerControl player_data;
    public CameraControl cameraControl;

    BgmManage bgm;
    Transform playerTr;
    public GameObject player;
    //public GameObject gui_mainmenu;
    EnermyCtrl[] tmp;

    static bool mTextBox = false;

    bool isOption = false;

    // Use this for initialization
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Start() {
        //gui_mainmenu = transform.Find("GUI_MainMenu_Canvas").gameObject;
        GetComponentOfGameScene();
        savePos = playerTr.position;
        bgm = Camera.main.transform.Find("BgmManager").GetComponent<BgmManage>();
    }

    // Update is called once per frame
    void Update() {
        if (Input.GetButtonDown("restart") && gameOver)
        {
            StartCoroutine(Restart());
        }

        //ESC버튼 눌렀을때 메뉴 호출
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isOption)
            {
                if (player != null)
                {
                    player.GetComponent<playerControl>().enable = false;
                }
                //gui_mainmenu.SetActive(true);
                isOption = true;
                Debug.Log("메뉴 호출");
            }
            else
            {
                if (player != null)
                {
                    player.GetComponent<playerControl>().enable = true;
                }
                //gui_mainmenu.SetActive(false);
                isOption = false;
            }
        }
    }

    private void GetComponentOfGameScene() //게임 시작 혹은 재시작시 필요한 컴포넌트 가져오는 함수
    {
        player = GameObject.Find("player");
        player_data = player.GetComponent<playerControl>();
        playerTr = player.GetComponent<Transform>();
        cameraControl = Camera.main.GetComponent<CameraControl>();
    }
    private void FixedUpdate()
    {
        Time.timeScale = TimeScale;
    }
    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(0, 0, Screen.width, Screen.height));
        //GUILayout.BeginHorizontal();
        GUI.skin = systemText;
        GUI.skin.label.fontSize = 14;
        //GUILayout.Label("SavePosition : " + saveX + " , " + saveY);
        GUILayout.Label(Screen.width+"/"+Screen.height);
        GUILayout.EndArea();
        
    }
   
    public static void TextBox()
    {
        mTextBox = true;
    }
    public void PlayingBossBGM(int num)
    {
        bgm.PlayingBossBGM(num);
    }
    IEnumerator Restart()
    {
        gameOver = false;
        player_data.setRestart();
        AsyncOperation async = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        yield return async;

        if (async.isDone)
        {
            Debug.Log("게임 재시작");
            GetComponentOfGameScene();
            if (savePos != null)
            {
                player.transform.position = savePos;
                Camera.main.transform.position = savePos;
            }
        }
    }
}
