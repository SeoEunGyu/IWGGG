using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class saveGame : MonoBehaviour {

    
    public Sprite sprSave;
    public Sprite sprSaved;
    private Vector2 savePos;
    bool isSaved = false;
    private bool isPlayerCollision = false;
    private Collider2D playerCollision;

    SpriteRenderer spr;
    // Use this for initialization
    void Start () {
        spr = gameObject.GetComponentInChildren<SpriteRenderer>();
    }
	
	// Update is called once per frame
	void Update () {
        if (!isSaved && isPlayerCollision && playerCollision != null)
        {
            if (Input.GetButtonDown("save"))
            {
                Debug.Log("게임 저장됨");
                savePos = new Vector2(playerCollision.transform.position.x, playerCollision.transform.position.y);
                StartCoroutine("SaveData");
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isPlayerCollision)
        {
            if (collision.tag == "Player")
            {
                playerCollision = collision;
                isPlayerCollision = true; //충돌 변수 수정
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isPlayerCollision)
        {
            if (collision.tag == "Player")
            {
                playerCollision = null;
                isPlayerCollision = false; //충돌 변수 수정
            }
        }
    }
    /*
    private void OnTriggerStay2D(Collider2D collision)
    {
        //Debug.Log("stay: " + collision.tag);
        if(collision.tag == "Player")
        {
            if (Input.GetButtonDown("save"))
            {
                if (!isSaved)
                {
                    Debug.Log("saved");
                    saveX = collision.transform.position.x;
                    saveY = collision.transform.position.y;
                    SoundManage.soundManage.SoundPlay("savesnd");
                    StartCoroutine("SaveData");
                }
            }
        }
    }
    */
    private IEnumerator SaveData()
    {
        spr.sprite = sprSaved;
        isSaved = true;
        // 저장
        GameManager.instance.savePos = savePos;
        yield return new WaitForSeconds(0.5f);
        spr.sprite = sprSave;
        isSaved = false;
    }
}
