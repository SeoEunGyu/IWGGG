using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermyBullet : MonoBehaviour
{
    Collider2D coll;
    public float moveSpeed = 20.0f;
    // Use this for initialization
    void Start()
    {
        coll = gameObject.GetComponent<Collider2D>();
        StartCoroutine("destroy");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector2(transform.localScale.x, 0) * moveSpeed * Time.deltaTime);
    }
    IEnumerator destroy()
    {
        yield return new WaitForSeconds(3f);
        coll.enabled = false;
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("coll :" + collision.gameObject.layer);
        if (collision.gameObject.layer == 8 || collision.gameObject.layer == 9)
        {
            coll.enabled = false;
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == 10) //player
        {
            if (!GameManager.instance.player_data.invincibility)
            {
                GameManager.instance.player_data.playerDieBySystem();
                coll.enabled = false;
                Destroy(gameObject);
            }
        }
    }
}
