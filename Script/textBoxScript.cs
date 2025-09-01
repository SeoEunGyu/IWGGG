using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class textBoxScript : MonoBehaviour
{
    string text = "";
    int textSize = 20;
    public GUISkin textBoxSkin;
    int index = 0;
    string[] texts;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)){
     
            if(index >= texts.Length-1)
            {
                index = 0;
                text = "";
                //대화창 종료
                //NpcCommon.closeMsg = true;
                Debug.Log("대화종료");
                Camera.main.GetComponent<CameraControl>().EventZoomOut();
                Camera.main.GetComponent<CameraControl>().TextBox(false);
                GameObject.Find("player").GetComponent<playerControl>().enable = true;
                if (NpcCommon.talk) NpcCommon.talk = false;
            }
            else
            {
                index++;
                text = texts[index];
            }
        }
    }
    private void OnGUI()
    {
        GUI.skin = textBoxSkin;
        GUI.skin.label.fontSize = textSize;
        GUILayout.BeginArea(new Rect(0, 0, Screen.width, Screen.height));
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.BeginVertical();
        GUILayout.FlexibleSpace();
        GUILayout.FlexibleSpace();
        GUILayout.FlexibleSpace();
        GUILayout.Label(text);
        GUILayout.FlexibleSpace();
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
    public void getText(string[] t)
    {
        texts = t;
        text = texts[index];
    }
}
