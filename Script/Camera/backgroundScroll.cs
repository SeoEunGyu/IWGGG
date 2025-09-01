using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class backgroundScroll : MonoBehaviour {
    public float scrollSpeed = 0.3f;
    private Material mMaterial;
    public bool AutoRepeat = true; //자동으로 배경이동
    playerControl Player;
    
    // Use this for initialization

	void Start () {
        mMaterial = GetComponent<Renderer>().material;
        Player = GameObject.Find("player").GetComponent<playerControl>();
    }
	
	// Update is called once per frame
	void Update () {
        if (AutoRepeat)
        {
            Vector2 offSet = mMaterial.mainTextureOffset;
            offSet.Set(offSet.x + (scrollSpeed * Time.deltaTime), 0);
            mMaterial.mainTextureOffset = offSet;
        }
        else  //플레이어 이동에 맞춰 움직임
        {
            if(Player != null)
            {
                Vector2 offSet = mMaterial.mainTextureOffset;
                offSet.Set(offSet.x + ((Player.moveVelocity.x * 0.1f) * scrollSpeed * Time.deltaTime), 0);
                mMaterial.mainTextureOffset = offSet;
            }
        }
	}
    public void setMaterial(Material m)
    {
        GetComponent<Renderer>().material = m;
        this.mMaterial = m;   
    }
}
