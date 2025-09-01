using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRoom : MonoBehaviour
{
    public GameObject obj_Boss;
    public float summonX, summonY = 0;
    bool isSummonBoss = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (!isSummonBoss)
            {
                Camera.main.transform.GetComponent<CameraControl>().SetBossMode(transform.parent.position);
                GameManager.instance.PlayingBossBGM(0);//보스 bgm재생
                SummonBossMonster();
                Debug.Log("보스 소환");
                isSummonBoss = true;
            }
        }
    }
    void SummonBossMonster()
    {
        if (obj_Boss != null)
        {
            Instantiate(obj_Boss, new Vector2(summonX,summonY), Quaternion.identity);
        }
    }
    public void ResetObject()
    {
        isSummonBoss = false;
    }
}
