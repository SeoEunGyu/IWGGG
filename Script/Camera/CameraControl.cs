using GGEZ;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public GameObject player;
    private GameObject target;
    bool moveUp, moveDown = false;
    public bool moveToPlayer = true;//카메라가 플레이어를 추적
    public bool isBossBattle = false; //보스전 모드
    bool eventZoom = false;
    bool isShake = false;
    public float shakeTime; //화면 진동 시간

    //배경 스크롤
    backgroundScroll[] backgroundScrolls;
    Material[] scrollmaterials;
    public int scroll_number = 0;
    public bool isAutoScroll = false;

    //카메라 이동 2번
    public Vector3 minCameraPos;
    public Vector3 maxCameraPos;
    public bool bounds;
    private Vector2 velocity;
    public float smoothTimeX;
    public float smoothTimeY;


    private bool textReady = false;
    private GameObject textBox;
    IEnumerator cameraCorutine;
    IEnumerator cameraUpDown;

    private int TALK_TO_PLAYER_CAMERA_END = 10; //일반적인 카메라 줌 크기
    private int TALK_TO_PLAYER_CAMERA = 3;  // NPC와 대화할때 카메라 줌 크기
    private float CAMERAZOOMSPEED = 1f; //카메라 줌 스피드
    private float CAMERASPEED = 8f; //카메라 이동 스피드
    private float SHAKEPOWER = 0.1f;
    public int CAMERA_TO_PLAYER_OFFSET = 3;

    Vector3 TargetPos,BossPos;
    Vector3 DownPos, UpPos , eventZoomPos, shakePos;
    // Start is called before the first frame update
    private void Awake()
    {
        GameManager gameManager = GameManager.instance;
    }
    void Start()
    {
        GetBackGroundScrolls(); //배경 스크롤 가져오기
        player = GameObject.FindGameObjectWithTag("Player");
        target = player;
        SetBackGroundScrolls(isAutoScroll,4,5,6,8);
    }

    private void Update()
    {
        
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        //ShakeCamera(); //카메라 진동
        //CameraMove1(); //기존 카메라 무브 세팅
        CameraMove2();
        
    }

    void CameraMove1()
    {
        TargetPos = new Vector3(target.transform.position.x, target.transform.position.y + CAMERA_TO_PLAYER_OFFSET, -10);
        if (moveToPlayer) //카메라가 플레이어를 따라다닐때
        {
            if (!eventZoom) transform.position = Vector3.Lerp(transform.position, TargetPos, Time.deltaTime * CAMERASPEED);
        }
        else
        { //카메라가 고정모드인 경우
            Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(player.transform.position);
            if ((targetScreenPos.y > Screen.height || targetScreenPos.y < 0 || targetScreenPos.x > Screen.width || targetScreenPos.x < 0) && !GameManager.gameOver)
            {
                player.gameObject.GetComponent<playerControl>().playerDieBySystem();
            }
            //카메라를 보스룸으로 고정
            if (isBossBattle) { transform.position = Vector3.Lerp(transform.position, BossPos, Time.deltaTime * CAMERASPEED); }
        }
    }
    void CameraMove2()
    {
        float posX = Mathf.SmoothDamp(transform.position.x, player.transform.position.x, ref velocity.x, smoothTimeX);
        float posY = Mathf.SmoothDamp(transform.position.y, player.transform.position.y, ref velocity.y, smoothTimeY);
        transform.position = new Vector3(posX, posY, transform.position.z);
        if (bounds)
        {
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, minCameraPos.x, maxCameraPos.x),
                Mathf.Clamp(transform.position.y, minCameraPos.y, maxCameraPos.y),
                Mathf.Clamp(transform.position.z, minCameraPos.z, maxCameraPos.z));
            if (isShake)
            {
                if (shakeTime > 0)
                {
                    transform.position = Random.insideUnitSphere * SHAKEPOWER + transform.position;
                    shakeTime -= Time.deltaTime;
                }
                else
                {
                    shakeTime = 0.0f;
                    isShake = false;
                }
            }
        }

        //카메라 이탈시 사망
        Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(player.transform.position);
        if ((targetScreenPos.y > Screen.height || targetScreenPos.y < 0 || targetScreenPos.x > Screen.width || targetScreenPos.x < 0) && !GameManager.gameOver)
        {
            GameManager.instance.player_data.playerDieBySystem();
        }
    }

    public void SetBossMode(Vector3 pos) { 
        this.BossPos = new Vector3(pos.x,pos.y,-10);
        moveToPlayer = false;
        isBossBattle = true;
    }
    public void SetCameraShake(float power,float time)
    {
        SHAKEPOWER = power;
        shakeTime = time;
        shakePos = transform.position;
        isShake = true;
    }
    public void SetCameraShake()
    {
        shakeTime = 1.0f;
        shakePos = transform.position;
        isShake = true;
    }
  
    IEnumerator MovingCamera(bool isUp)
    {
        if (isUp) //카메라를 위로 올림
        {
            while(transform.position.y < UpPos.y)
            {
                transform.position = Vector3.Lerp(transform.position, UpPos, Time.deltaTime * 8f);
                yield return new WaitForFixedUpdate();
            }
            yield return new WaitForSeconds(0.5f);
            transform.position = UpPos;
            moveUp = false;
            StopCoroutine(cameraUpDown);
        }
        else //카메라를 아래로 내림
        {
            while(transform.position.y > DownPos.y)
            {
                transform.position = Vector3.Lerp(transform.position, DownPos, Time.deltaTime * 8f);
                yield return new WaitForFixedUpdate();
            }
            yield return new WaitForSeconds(0.5f);
            transform.position = DownPos;
            moveDown = false;
            StopCoroutine(cameraUpDown);
        }
    }
    IEnumerator CameraZoom(bool isZoom)
    {
        if (isZoom) //카메라 확대
        {
            while (Camera.main.orthographicSize >= TALK_TO_PLAYER_CAMERA)
            {
                Camera.main.orthographicSize -= CAMERAZOOMSPEED;
                yield return new WaitForFixedUpdate();
            }
            Camera.main.orthographicSize = TALK_TO_PLAYER_CAMERA;
            StopCoroutine(cameraCorutine);
        }
        else //카메라 축소
        {
            transform.position = eventZoomPos;
            while (Camera.main.orthographicSize <= TALK_TO_PLAYER_CAMERA_END)
            {
                Camera.main.orthographicSize += CAMERAZOOMSPEED;
                yield return new WaitForFixedUpdate();
            }
            Camera.main.orthographicSize = TALK_TO_PLAYER_CAMERA_END;
            if (eventZoom) eventZoom = false;
            StopCoroutine(cameraCorutine);
        }
    }
    
    void GetBackGroundScrolls()
    {
        scrollmaterials = Resources.LoadAll<Material>("Sprite/background/Materials");
        backgroundScrolls = new backgroundScroll[4];
        for (int i = 0; i < 4; i++)
        {
            backgroundScrolls[i] = transform.Find("CameraScrolls").Find("bg_back" + (i + 1)).GetComponent<backgroundScroll>();
        }
    }
    void SetBackGroundScrolls(bool autoRepeat, int bg1, int bg2, int bg3, int bg4)
    {
        for(int i = 0; i< backgroundScrolls.Length; i++)
        {
            backgroundScrolls[i].AutoRepeat = autoRepeat;
            switch (i)
            {
                case 0:
                    backgroundScrolls[i].setMaterial(scrollmaterials[bg1]);
                    break;
                case 1:
                    backgroundScrolls[i].setMaterial(scrollmaterials[bg2]);
                    break;
                case 2:
                    backgroundScrolls[i].setMaterial(scrollmaterials[bg3]);
                    break;
                case 3:
                    backgroundScrolls[i].setMaterial(scrollmaterials[bg4]);
                    break;
            }
        }
    }

    public void EventZoomIn()
    {
        if (!eventZoom)
        {
            eventZoom = true;
            eventZoomPos = transform.position;
            cameraCorutine = CameraZoom(true);
            transform.position = new Vector3(target.transform.position.x, target.transform.position.y, -10);
            StartCoroutine(cameraCorutine);
        }
    }
    public void EventZoomOut()
    {
        if (eventZoom)
        {
            cameraCorutine = CameraZoom(false);
            StartCoroutine(cameraCorutine);
        }
    }
    public void TextBox(bool result, string[] text)
    {
        textBox.GetComponent<textBoxScript>().getText(text);
        textBox.SetActive(result);
    }
    public void TextBox(bool result)
    {
        textBox.SetActive(result);
    }
}
