using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManage : MonoBehaviour
{
    AudioSource audio;
    List<AudioClip> sfx = new List<AudioClip>();
    public AudioClip sfx_PlayerJump;
    public AudioClip sfx_PlayerDJump;
    public AudioClip sfx_PlayerShoot;
    public AudioClip sfx_PlayerDie;
    public AudioClip sfx_PlayerSlide;
    public AudioClip sfx_GameSaved;

    public AudioClip sfx_hit;
    public AudioClip sfx_enermyShoot;

    public AudioClip sfx_boss_rage;
    //튜토리얼 보스 효과음
    public AudioClip sfx_Boss0_hit;
    public AudioClip sfx_Boss0_landing;

    public static SoundManage soundManage;
    private void Awake()
    {
        if (SoundManage.soundManage == null)
            SoundManage.soundManage = this;
        audio = GetComponent<AudioSource>();
        
    }

    private void Start()
    {
        setPlayerSfx();
        setBossSfx();
    }
    void setPlayerSfx()
    {
        sfx.Add(sfx_PlayerJump);
        sfx.Add(sfx_PlayerDJump);
        sfx.Add(sfx_PlayerShoot);
        sfx.Add(sfx_PlayerDie);
        sfx.Add(sfx_GameSaved);
        sfx.Add(sfx_PlayerSlide);
    }
    void setBossSfx()
    {
        sfx.Add(sfx_boss_rage);
        sfx.Add(sfx_enermyShoot);
        sfx.Add(sfx_hit);
        sfx.Add(sfx_Boss0_hit);
        sfx.Add(sfx_Boss0_landing);
        
    }
    public void SoundPlay(string name)
    {
        for(int i = 0;i < sfx.Count;i++)
        {
            //Debug.Log("sound: "+ sfx[i].name);
            if(sfx[i].name == name) audio.PlayOneShot(sfx[i]);
        }
        
    }
    
}
