using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class titleManage : MonoBehaviour
{
    public Sprite btn_start, btn_exit;
    public GameObject btnObject,SaveUI;
    GameObject btn;
    Text saveDatatext;
    int menuIndex = 0;
    bool saveMenu = false;
    SpriteRenderer render;
    public AudioClip checkSound;
    
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        render = btnObject.GetComponent<SpriteRenderer>();
        btn = GameObject.Find("btn");
        saveDatatext = SaveUI.transform.Find("dataText").GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!saveMenu) // 타이틀 화면
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                menuIndex--;
                audioSource.PlayOneShot(checkSound);
                if (menuIndex < 0)
                    menuIndex = 1;
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                menuIndex++;
                audioSource.PlayOneShot(checkSound);
                if (menuIndex > 1)
                    menuIndex = 0;
            }
            switch (menuIndex)
            {
                case 0:
                    render.sprite = btn_start;
                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        //세이브 데이터 모드
                        saveMenu = true;
                        audioSource.PlayOneShot(checkSound);
                        Debug.Log("세이브 화면 전환");
                        btn.SetActive(false); // 버튼 비활성화
                        SaveUI.SetActive(true); // 세이브 데이터 활성화
                        //SceneManager.LoadScene("basement");
                    }
                    break;
                case 1:
                    render.sprite = btn_exit;
                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        //게임종료
                        Debug.Log("게임종료");
                        Application.Quit();
                    }
                    break;
            }
        }
        else // 세이브 화면
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                saveMenu = false;
                Debug.Log("타이틀 화면 전환");
                btn.SetActive(true); 
                SaveUI.SetActive(false);
            }

            // 세이브 데이터가 있으면

            //세이브 데이터가 없으면
            saveDatatext.text = "데이터가 없습니다";
            if (Input.GetKeyDown(KeyCode.Space))
            {
                saveMenu = true;
                audioSource.PlayOneShot(checkSound);
                Debug.Log("새 게임 시작");
                btn.SetActive(false); // 버튼 비활성화
                SaveUI.SetActive(true); // 세이브 데이터 활성화
                SceneManager.LoadScene("basement");
            }
        }
    }
}
