using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgmManage : MonoBehaviour
{
    bool isMute = false;

    public AudioClip bgm_normal;
    public AudioClip bgm_Boss0;
    AudioSource audio;
    // Start is called before the first frame update
    void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!audio.isPlaying)
        {
            audio.PlayOneShot(bgm_normal);
        }
        if (GameManager.gameOver)
            audio.Stop();
    }

    public void Mute()
    {
        if (!isMute)
        {
            audio.mute = true;
            isMute = true;
        }
        else
        {
            audio.mute = false;
            isMute = false;
        }
    }
    public void PlayingBossBGM(int num)
    {
        audio.Stop();
        switch (num)
        {
            case 0:
               audio.PlayOneShot(bgm_Boss0);
                break;
        }
    }

}
