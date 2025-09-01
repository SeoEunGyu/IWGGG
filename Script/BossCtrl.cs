using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCtrl : MonoBehaviour
{
    public int bossCode;
    public int hp;
    public int maxHp;
    public int rageHp;
    public bool death = false;
    public Sprite rage_spr;
    public float velocity;
    public GameObject boss_ui;
    BossCanvas hp_ui;
    bool isRage = false;
    Animator ObjAnimator;
    Rigidbody2D rigid;
    Collider2D coll;
    SpriteRenderer spr;
    Color color;

    bool firstRanding = false;

    // Start is called before the first frame update
    void Start()
    {
        rigid = transform.GetComponent<Rigidbody2D>();
        ObjAnimator = gameObject.GetComponentInChildren<Animator>();
        coll = GetComponent<Collider2D>();
        spr = GetComponentInChildren<SpriteRenderer>();
        color = spr.color;

        GameObject obj = Instantiate(boss_ui, transform.position, Quaternion.identity);
        obj.GetComponent<BossCanvas>().createUI(hp,maxHp);
        hp_ui = obj.GetComponent<BossCanvas>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!isRage && hp <= rageHp)
        {
            RageMode();
        }
        if (rigid.velocity.y < -20.0f) rigid.velocity = new Vector2(rigid.velocity.x, -20.0f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.layer == 8 || collision.gameObject.layer == 9) && rigid.velocity.y < 0)
        {
            Debug.Log("보스 착지");
            SoundManage.soundManage.SoundPlay("sfx_landing");
            Camera.main.GetComponent<CameraControl>().SetCameraShake();
        }
    }

    void RageMode()
    {
        SoundManage.soundManage.SoundPlay("sfx_boss_special");
        spr.sprite = rage_spr;
        isRage = true;
    }
    public void hit()
    {
        SoundManage.soundManage.SoundPlay("boss_0_hit");
        hp--;
        hp_ui.SetHp(hp, maxHp);
        if (hp <= 0)
        {
            BossDead();
        }
    }
    void BossDead()
    {
        coll.enabled = false;
        death = true;
    }
}
