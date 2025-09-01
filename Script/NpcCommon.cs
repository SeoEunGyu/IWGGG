using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcCommon : MonoBehaviour
{
    public bool isPlayerCollision = false;
    private Collider2D playerCollision;
    public static bool talk = false;
    public bool closeMsg = false;
    public GameObject sign;
    IEnumerator corutine_npc_talk;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerCollision)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!talk && playerCollision != null)
                {
                    if(playerCollision.GetComponent<Rigidbody2D>().velocity.y == 0) //플레이어가 바닥에 착지 상태일때
                    {
                        Debug.Log("NPC에게 말걸기");
                        Camera.main.GetComponent<CameraControl>().EventZoomIn();
                        playerCollision.GetComponent<playerControl>().enable = false;//플레이어 컨트롤 정지

                        corutine_npc_talk = NPC_TALK();
                        StartCoroutine(corutine_npc_talk); 
                    } 
                }
            }
        }
    }
    IEnumerator NPC_TALK()
    {
        yield return new WaitForSeconds(0.3f);
        string[] s = new string[] { "어머 신입 헌터님, 안녕하세요?", "오늘도 힘차게 일해보자구요~" };
        Camera.main.GetComponent<CameraControl>().TextBox(true, s);
        talk = true;
        StopCoroutine(corutine_npc_talk);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            if (!isPlayerCollision)
            {
                playerCollision = collision;
                isPlayerCollision = true;
            }
            sign.SetActive(true);
            //NPC 반응 띄우기
        }
    }
    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.tag == "Player")
    //    {
    //        if (Input.GetKeyDown(KeyCode.Space))
    //        {
    //            if (!talk)
    //            {
    //                Debug.Log("NPC에게 말걸기");
    //                Camera.main.GetComponent<CameraControl>().EventZoomIn();
    //                collision.GetComponent<playerControl>().enable = false;//플레이어 컨트롤 정지
    //                Camera.main.GetComponent<CameraControl>().TextBox(true);
    //                string[] s = new string[] { "어머 신입 헌터님, 안녕하세요?","오늘도 힘차게 일해보자구요~"};
    //                GameObject.Find("textBox").GetComponent<textBoxScript>().getText(s);
    //                talk = true;
    //            }
    //        }
    //    }
    //}
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (isPlayerCollision)
            {
                playerCollision = null;
                isPlayerCollision = false;
            }
            sign.SetActive(false);
        }
    }
}
