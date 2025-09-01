using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermyCtrl : MonoBehaviour {
    Animator ObjAnimator;
    Vector3 movement;
    public int moveType = 0; //0= idle, 1= left, 2=right
    float moveSpeed = 4.0f;
    float attckDelay = 1.5f; //공격 딜레이
    public bool enermyShoot = true; //공격 여부
    bool isBackStep = false; //후방 이동
    public int siturationLv = 0; //경계 레벨

    private float minVelocityY = -40.0f;
    public float distance;
    public bool isTracing = false;
    public bool isTargetDitected = false;
    GameObject traceTarget;
    public Transform firePos;
    public GameObject bullet;
    GameObject ChaseRange;
    public GameObject effect_blood;
    public float searchRange;

    public int enermyType = 0; //0이면 랜덤 돌려서 이동, 1이면 플레이어 탐지 범위
    public int hp;
    public int MaxHp;
    private bool death = false;
    Vector3 bornTr;
    Collider2D coll;
    SpriteRenderer sprRenderer;
    Sprite sprite;
    Color color;
    Rigidbody2D rigid;
    Vector3 moveVelocity = Vector3.zero;
    Vector2[] chaseBoxPoint;

    // Use this for initialization
    void Start()
    {
        effect_blood.SetActive(false);
        ObjAnimator = gameObject.GetComponentInChildren<Animator>();
        coll = GetComponent<Collider2D>();
        rigid = GetComponent<Rigidbody2D>();
        sprRenderer = GetComponentInChildren<SpriteRenderer>();
        sprite = sprRenderer.sprite;
        color = sprRenderer.color;
        bornTr = transform.position;

        if(enermyType == 1)
        {
            ChaseRange = new GameObject("EnermyChase");
            ChaseRange.transform.SetParent(transform);
            ChaseRange.transform.position = transform.position;
            ChaseRange.layer = LayerMask.NameToLayer("Default");
            PolygonCollider2D chaseBox = ChaseRange.AddComponent<PolygonCollider2D>();
            chaseBoxPoint = new Vector2[] {new Vector2(0.08f, 0.7f), new Vector2(-searchRange, 3.7f), new Vector2(-searchRange, -0.8f), new Vector2(0.08f, -1f) };
            chaseBox.SetPath(0, chaseBoxPoint);
            chaseBox.isTrigger = true;
        }
        StartCoroutine("ChangeMoveType");
    }
    private IEnumerator ChangeMoveType()
    {
        moveType = Random.Range(0, 3);// 0,1,2
        //Debug.Log("moveType : " + moveType);
        if (!enermyShoot) moveType = 0;

        if (moveType == 0)
            ObjAnimator.SetBool("isMoving", false);
        else
            ObjAnimator.SetBool("isMoving", true);
        yield return new WaitForSeconds(2f);
        StartCoroutine("ChangeMoveType");
    }

    // Update is called once per frame
    void Update()
    {
        //if (death) Dead(); // 투명도 조절하며 삭제
        if (!death) Move();
    }

    void Move()
    {
        if (isTracing) //플레이어 추적 상태일때
        {
            Movement_Trace();
        }
        else //추적타겟이 없을 경우
        {
            Movement_Neutral();
        }
    }
    void EnermyAttack()
    {
            ObjAnimator.SetTrigger("isAttack");
            GameObject ins_bullet = Instantiate(bullet);
            ins_bullet.transform.position = firePos.position;
            ins_bullet.transform.localScale = new Vector3(transform.localScale.x * -1,1,1);
            SoundManage.soundManage.SoundPlay("sfx_enermyshoot");
            StartCoroutine(EnermyShoot(attckDelay));
        
    }
    IEnumerator EnermyShoot(float Delay)
    {
        enermyShoot = false;
        yield return new WaitForSeconds(Delay);
        enermyShoot = true;
        if (!isTargetDitected && isTracing) isTracing = false; //타겟을 놓치면 추적 종료
    }
    /// <summary>
    /// 플레이어를 추적하고 공격하는 행동패턴
    /// </summary>
    void Movement_Trace()
    {
        Vector2 playerPos = traceTarget.transform.position;
        Vector2 distancePos = (Vector2)transform.position - playerPos;
        distance = Mathf.Sqrt((distancePos.x * distancePos.x) + (distancePos.y * distancePos.y)); //플레이어와 거리 계산

        if (enermyShoot) //공격 가능 상태
        {
            //플레이어 캐릭터를 바라봄
            if (playerPos.x < transform.position.x)
            {
                moveVelocity = Vector3.left;
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (playerPos.x > transform.position.x)
            {
                moveVelocity = Vector3.right;
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        if (isBackStep) //거리 벌리기
        {
            if (distance <= 3.5) //플레이어와 근접상태
            {
                if (checkPlatform(1))
                {
                    ObjAnimator.SetBool("isMoving", true);
                    moveVelocity = new Vector3(moveVelocity.x * -1, 0, 0);
                    transform.position += moveVelocity * moveSpeed * Time.deltaTime;
                }
                else
                {
                    ObjAnimator.SetBool("isMoving", false);
                    isBackStep = false;
                    //근접 공격 필요
                    Debug.Log("근접공격");
                }
            }
            else isBackStep = false;
        }
        else
        {
            if (distance+0.1f < searchRange) //플레이어가 사격 범위내에 들어오면
            {
                if (distance < 1.5 && !isBackStep) //거리 벌리기
                    isBackStep = true;
                else
                {
                    if (enermyShoot)
                    {
                        //공격 트리거
                        Debug.Log("공격");
                        ObjAnimator.SetBool("isMoving", false);
                        EnermyAttack();
                    }
                }
            }
            else //플레이어 추적
            {
                if (checkPlatform(-1))
                {
                    ObjAnimator.SetBool("isMoving", true);
                    transform.position += moveVelocity * moveSpeed * Time.deltaTime;
                }
                else ObjAnimator.SetBool("isMoving", false);
            }
        }
    }
    
    /// <summary>
    /// 일반 경계 상태 행동패턴
    /// </summary>
    void Movement_Neutral()
    {
        //moveType에 따라 sprite 방향 수정 
        SetSpriteDirectrion(moveType);

        //전방에 플랫폼이 있고 공격 애니메이션이 모두 종료 되었을 때
        if (checkPlatform(-1) && enermyShoot && (moveType == 1 || moveType ==2))
        {
            ObjAnimator.SetBool("isMoving", true);
            transform.position += moveVelocity * moveSpeed * Time.deltaTime;
        }
        else ObjAnimator.SetBool("isMoving", false);
    }
    /// <summary>
    /// moveType으로 오브젝트의 보는 방향 결정, type이 1이면 왼쪽, 2면 오른쪽
    /// </summary>
    /// <param name="moveType"></param>
    void SetSpriteDirectrion(int moveType)
    {
        if (moveType == 1)
        {
            moveVelocity = Vector3.left;
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveType == 2)
        {
            moveVelocity = Vector3.right;
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    /// <summary>
    /// 진행 방향에 Raycast로 플랫폼이 있는지 체크하고 이동 방향 결정 처리, 방향은 전방 -1, 후방 1
    /// </summary>
    /// <param name="direction"></param>
    /// <returns></returns>
    bool checkPlatform(int direction) // 보통은 -1, 후방은 1
    {
        Vector2 turmPos = new Vector2(direction*transform.localScale.x, -0.5f);
        Debug.DrawRay(rigid.position+turmPos, Vector3.down, new Color(0, 1, 0));
        RaycastHit2D rayHit = Physics2D.Raycast(rigid.position + turmPos, Vector3.down, 1, LayerMask.GetMask("platform"));
        //RaycastHit2D rayHit = Physics2D.BoxCast(rigid.position - new Vector2(0, sprite.bounds.extents.y * 0.58f + boxsize.y), boxsize, 0, Vector2.down, boxsize.y, LayerMask.GetMask("platform"));

        if (rayHit.collider == null)
        {
            bool result = false;
            //Debug.Log("방향전환");
            if (moveType == 1)
            {
                moveType = 2;
                moveVelocity = Vector2.right;
                transform.localScale = new Vector3(-1, 1, 1);
                result= true;
            }
            else if (moveType == 2)
            {
                moveType = 1;
                moveVelocity = Vector2.left;
                transform.localScale = new Vector3(1, 1, 1);
                result= true;
            }
            if (isTracing)
            {
                moveType = 0;
                moveVelocity = Vector2.zero;
                result= false;
            }
            return result;
        }
        else return true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (enermyType == 0)
            return;
        if(collision.gameObject.tag == "Player")
        {
            traceTarget = collision.gameObject;
            isTargetDitected = true;

            //처음 플레이어를 인식했으면 1.5초 이후 반응, 경계레벨이 올라 있으면 0.5초만에 반응
            if (siturationLv == 0) StartCoroutine(CheckSituration(1.0f));
            else StartCoroutine(CheckSituration(0.5f));

            StopCoroutine("ChangeMoveType");
            Debug.Log("플레이어 인식");
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (enermyType == 0)
            return;

        if (collision.gameObject.tag == "Player")
        {
            StopCoroutine("ChangeMoveType");
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (enermyType == 0)
            return;
        if (collision.gameObject.tag == "Player")
        {
            isTracing = false;
            isTargetDitected = false;
            if(siturationLv == 0)
            {
                siturationLv = 1;
            }
            StartCoroutine("ChangeMoveType");
            Debug.Log("chase End");
        }
    }
    private IEnumerator CheckSituration(float delay)
    {
        moveType = 0;
        Debug.Log("상황파악");
        yield return new WaitForSeconds(delay);
        isTracing = true;
    }
 
    public void hit()
    {
        SoundManage.soundManage.SoundPlay("hit03");
        hp--;
        if (hp <= 0)
        {
            EnermyDie();
        }
        
    }
    public void EnermyDie()
    {
        if (!death)
        {
            hp = 0;
            death = true;
            effect_blood.SetActive(true);
            GameManager.instance.cameraControl.SetCameraShake(0.05f,0.1f);
            ObjAnimator.SetTrigger("isDead");
            coll.enabled = false;
            Destroy(ChaseRange);
            //ChaseRange.SetActive(false);
            rigid.bodyType = RigidbodyType2D.Static;
        }
    }
    public void Dead()
    {
        color.a -= 2f * Time.deltaTime;
        sprRenderer.color = color;
        if (color.a <= 0)
        {
            Debug.Log("몬스터 삭제");
            gameObject.SetActive(false);
        }
    }
    public void ReBorn()
    {
        death = false;
        hp = MaxHp;
        color.a = 1;
        sprRenderer.color = color;
        transform.position = bornTr;
        StopAllCoroutines();
        StartCoroutine("ChangeMoveType");
        coll.enabled = true;
    }
}
