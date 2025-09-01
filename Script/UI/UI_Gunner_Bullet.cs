using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Gunner_Bullet : MonoBehaviour
{
    public int mode = 0;
    public ArrayList bulletList;
    Sprite[] img_bullet;
    GameObject reload_bar;
    Image reload_bar_img;


    //재장전 타이머
    public float leftTime = 0;
    public float coolTime = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        bulletList = new ArrayList();
        img_bullet = Resources.LoadAll<Sprite>("Sprite/UI/bullet");
        reload_bar = transform.Find("UI_reloadCooltime").gameObject;
        reload_bar_img = reload_bar.GetComponent<Image>();
        reload_bar.SetActive(false);
    }
    private void Update()
    {
        if(leftTime > 0)
        {
            leftTime -= Time.deltaTime;
            if(leftTime < 0)
            {
                leftTime = 0;
                //재장전 완료
                reload_bar.SetActive(false);
            }
            float ratio = 1.0f - (leftTime / coolTime);
            reload_bar_img.fillAmount = ratio;
        }
    }
    public void SetBulletUI(int bullets, float reload_cooltime)
    {
        //리스트 초기화
        if(bulletList.Count != 0)
        {
            foreach(Object obj in bulletList)
            {
                Destroy(obj);
            }
            bulletList.Clear();
        }
        //총알 오브젝트
        Vector2 pos = new Vector2(-60, 0);
        for (int i = 0; i < bullets; i++)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load("prefab/UI/UI_bullet") as GameObject, pos, transform.rotation, transform);
            obj.GetComponent<RectTransform>().anchoredPosition = pos;
            bulletList.Add(obj);
            
            pos.x += 20;
        }
        coolTime = reload_cooltime;
    }
    public void SetUsedBullet(int usedBullet)
    {
        if(usedBullet == 0)
        {
            foreach(GameObject obj in bulletList)
            {
                obj.GetComponent<Image>().sprite = img_bullet[0];   
            }
        }
        else
        {
            if (usedBullet > bulletList.Count) return;
            else if(usedBullet == bulletList.Count)
            {
                reload_bar.SetActive(true);
                leftTime = coolTime;
            } 
            for(int i = 0; i<usedBullet; i++)
            {
                GameObject obj = (GameObject)bulletList[i];
                obj.GetComponent<Image>().sprite = img_bullet[1];
            }
        }
    }
}
