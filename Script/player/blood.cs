using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class blood : MonoBehaviour {
    private int num;
    private Sprite spr;
    private Rigidbody2D rigid;
    public Sprite blood0;
    public Sprite blood1;
    public Sprite blood2;
    public bool isPlayerDead;
	// Use this for initialization
	void Start () {
        rigid = GetComponent<Rigidbody2D>();
        spr = GetComponent<Sprite>();
        num = Random.Range(0, 3);
        if (num == 0)
            spr = blood0;
        else if (num == 1)
            spr = blood1;
        else spr = blood2;
        isPlayerDead = false;
        //rigid.AddForce(new Vector2(1,0),ForceMode2D.Impulse);
       
	}
	
	// Update is called once per frame
	void Update () {
        if (!isPlayerDead)
        {
            rigid.velocity = new Vector2(Random.Range(-6, 6), Random.Range(-3, 10));
            isPlayerDead = true;
        }
	}
}
