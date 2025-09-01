using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossCanvas : MonoBehaviour
{
    RectTransform bossHpTr;
    Image bossHpImg;
    public Text bossName,text_bossHp;
    string hp,name;
    BossCtrl data;
    void Awake()
    {
        bossHpTr = transform.Find("BossHP").GetComponent<RectTransform>();
        bossHpImg = transform.Find("BossHP").GetComponent<Image>();
        bossName = transform.Find("text_bossName").GetComponent<Text>();
        text_bossHp = transform.Find("text_hp").GetComponent<Text>();
    }

    // Update is called once per frame
    public void createUI(int hp,int maxhp)
    {
        bossName.text = "Boss : 훈련용 목각 인형";
        text_bossHp.text = hp.ToString() + "/" + maxhp.ToString();
    }
   public void SetHp(int hp,int maxhp)
    {
        text_bossHp.text = hp.ToString() + "/" + maxhp.ToString();
        bossHpTr.sizeDelta = new Vector2(((float)hp/(float)maxhp)*1500.0f, 30.0f);
    }
}
