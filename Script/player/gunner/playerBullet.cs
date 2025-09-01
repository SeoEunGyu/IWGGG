using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerBullet : MonoBehaviour {
    public Collider2D coll;
    float moveSpeed = 20.0f;
    public Rigidbody2D rigid;
	// Use this for initialization
	void Start () {
        //
    }
	
	// Update is called once per frame
	void Update () {
        transform.Translate(new Vector2(transform.localScale.x,0) * moveSpeed * Time.deltaTime);

        Vector3 direction = new Vector3(transform.localScale.x, 0,0); 
        RaycastHit2D[] rayHit = Physics2D.RaycastAll(rigid.position, direction, 0.2f);
        int num = rayHit.Length;
        for(int i = 0; i< num; i++)
        {
            if (rayHit[i].collider != null)
            {
                
                if(rayHit[i].collider.gameObject.layer == 8)
                {
                    coll.enabled = false;
                    Debug.Log(rayHit[i].collider.gameObject.layer);
                }
                else if(rayHit[i].collider.gameObject.layer == 12)
                {
                    rayHit[i].collider.GetComponent<EnermyCtrl>().hit();
                    coll.enabled = false;
                    Debug.Log(rayHit[i].collider.gameObject.layer);
                }
            }
        }
        
    }
    public void BulletDestroy()
    {
        StartCoroutine("destroy");
    }
    IEnumerator destroy()
    {
        yield return new WaitForSeconds(0.5f);
        //gameObject.SetActive(false);
        coll.enabled = false;
    }
}
