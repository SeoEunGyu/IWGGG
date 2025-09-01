using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerControl : MonoBehaviour {

    private float moveSpeed = 6.0f;
    private float jumpSpeed = 23.0f;
    private float minVelocityY = -40.0f;
    private float gravity = 3;
    int jumpCount = 0;

    //무기 시스템 변수
    public int weaponMode = 0;
    private int bullets_weapon = 0; //무기 탄창 수
    public int usedBullets = 0; //사격한 총알 수

    public bool enable = true;
    public bool invincibility = false; // 무적 여부

    // 공격 변수
    public bool playerShoot = true; // true 면 발사가능
    bool isReloading = false;
    private float attackCoolTime = 1.5f; //탄창 교체 시간
    private float attackDelay = 0.2f; //사격 딜레이

    //대쉬 변수
    public bool dash = false;
    bool isDash = false;
    public float dashCoolTime; //대쉬 쿨타임
    public float dashSpeed; //대쉬 속도
    public float dashTime; //대쉬 지속시간
    float curruntDash = 0;
    
    //점프 관련 변수
    public bool jump = false; // false 면 점프 가능
    public bool dJump = false;
    bool isJumping = false;
    public bool isAir = false; //체공 여부 변수

    public GameObject effect_jump;
    private GameObject obj_effect_jump;

    //히트박스
    //BoxCollider2D playerHitBox;
    BoxCollider2D playerHitBox;
    float collOffsetY;

    //UI
    UI_Gunner_Bullet ui_gunner;

    Rigidbody2D rigid;
    Animator playerAnimator, weaponAnimator;
    Sprite sprite;
    Vector3 movement;
    
    public GameObject firePosition;
    public GameObject bullet;
    public GameObject blood;

    public int bulletMaxPool;
    public int bloodMaxPool;

    public Vector2 moveVelocity;
    private MemoryPool memoryPool;
    private MemoryPool bloodPool;

    private GameObject[] bulletArray;
    private GameObject[] bloodArray;


    private void OnApplicationQuit()
    {
        memoryPool.Dispose();
    }

    // Use this for initialization
    void Start () {
        memoryPool = new MemoryPool();
        memoryPool.Create(bullet, bulletMaxPool);
        bulletArray = new GameObject[bulletMaxPool];

        bloodPool = new MemoryPool();
        bloodPool.Create(blood, bloodMaxPool);
        bloodArray = new GameObject[bloodMaxPool];

        rigid = gameObject.GetComponent<Rigidbody2D>();
        playerHitBox = GetComponent<BoxCollider2D>();
        collOffsetY = playerHitBox.offset.y;
        sprite = transform.Find("spr_player").GetComponent<SpriteRenderer>().sprite;
        playerAnimator = gameObject.GetComponentInChildren<Animator>();
        weaponAnimator = transform.Find("sprGun").GetComponent<Animator>();

        ui_gunner = GameObject.Find("Player_UI").transform.Find("UI_Gunner_Bullet").GetComponent<UI_Gunner_Bullet>();
        SetWeapon();
    }
	
	// Update is called once per frame
	void Update () {

        //이동 모션 제어
        if (Input.GetButtonUp("Horizontal"))
        {
            playerAnimator.SetBool("isMoving", false);
            weaponAnimator.SetBool("isMoving", false);
            rigid.velocity = new Vector2(rigid.velocity.normalized.x * 0.1f, rigid.velocity.y);
        }


        //점프
        if (Input.GetButtonDown("Jump") && (!jump || !dJump) && enable && !isDash)
        {
            isJumping = true;// 점프 함수 실행
            if (!jump)
            {
                jump = true;
                SoundManage.soundManage.SoundPlay("sndJump");
            }
            else
            {
                if (!dJump) dJump = true;
                SoundManage.soundManage.SoundPlay("sndDJump");
            }
            
        }

        //공격
        if (enable) //제어 가능 여부
        {
            if (Input.GetButton("Fire1") && !isDash)
            {
                if(playerShoot) //공격 딜레이가 끝났으면
                {
                    for (int i = 0; i < bulletMaxPool; i++)
                    {
                        if (bulletArray[i] == null) //발사 가능 총알이 있을때
                        {
                            if (playerAnimator.GetBool("isAttackWaiting")) playerAnimator.SetBool("isAttackWaiting", false);
                            if (weaponAnimator.GetBool("isAttackWaiting")) weaponAnimator.SetBool("isAttackWaiting", false);

                            playerAnimator.SetBool("isAttack", true); //플레이어 공격 애니메이션
                            weaponAnimator.SetBool("isAttack", true);
                            bulletArray[i] = memoryPool.NewItem();
                            bulletArray[i].transform.position = firePosition.transform.position;
                            bulletArray[i].transform.localScale = gameObject.transform.localScale;
                            bulletArray[i].GetComponent<playerBullet>().BulletDestroy();
                            SoundManage.soundManage.SoundPlay("sndShoot");
                            usedBullets++;
                            ui_gunner.SetUsedBullet(usedBullets);
                            if (usedBullets >= bullets_weapon) StartCoroutine("ReLoad"); //탄창을 다 썻으면 재장전
                            else StartCoroutine("Shoot"); //공격 딜레이
                            break;
                        }
                    }
                }else if (isReloading)
                {
                    if (playerAnimator.GetBool("isAttack")) playerAnimator.SetBool("isAttack", false);
                    if (weaponAnimator.GetBool("isAttack")) weaponAnimator.SetBool("isAttack", false);

                    playerAnimator.SetBool("isAttackWaiting", true);
                    weaponAnimator.SetBool("isAttackWaiting", true);
                }

            }
            else if(Input.GetButtonUp("Fire1"))
            {
                if (playerAnimator.GetBool("isAttackWaiting")) playerAnimator.SetBool("isAttackWaiting", false);
                if (weaponAnimator.GetBool("isAttackWaiting")) weaponAnimator.SetBool("isAttackWaiting", false);

                if (playerAnimator.GetBool("isAttack")) playerAnimator.SetBool("isAttack", false);
                if (weaponAnimator.GetBool("isAttack")) weaponAnimator.SetBool("isAttack", false);
            }
            
        }
        
        for (int i = 0; i < bulletMaxPool; i++)
        {
            if (bulletArray[i])
            {
                if (bulletArray[i].GetComponent<Collider2D>().enabled == false)
                {
                    bulletArray[i].GetComponent<Collider2D>().enabled = true;
                    memoryPool.RemoveItem(bulletArray[i]);
                    bulletArray[i] = null;
                }
            }
        }

        //대쉬
        if (enable)
        {
            if (Input.GetButtonDown("Dash") && !dash && !isAir)
            {
                Debug.Log("대쉬");
                dash = true;
                isDash = true;
                curruntDash = dashTime;
                SoundManage.soundManage.SoundPlay("sfx_slide");
                StartCoroutine(CheckDashCooltime());
            }
        }

        //자살
        if (Input.GetButtonDown("suiside") && enable)
        {
            playerDie();
        }
	}
    private void FixedUpdate()
    {
        moveVelocity = rigid.velocity;
        rigid.gravityScale = gravity;

        if (isAir) playerHitBox.offset = new Vector2(playerHitBox.offset.x, 0.1f);

        //Debug.DrawRay(rigid.position, Vector3.down, new Color(0, 1, 0));
        Vector2 boxsize = new Vector2(0.69f, 0.08f);
        GameObject box = GameObject.Find("box");
        //RaycastHit2D rayHit = Physics2D.Raycast(rigid.position, Vector3.down,1,LayerMask.GetMask("platform"));
       
        RaycastHit2D rayHit = Physics2D.BoxCast(rigid.position - new Vector2(0, sprite.bounds.extents.y * 0.52f - playerHitBox.offset.y), boxsize, 0, Vector2.down, boxsize.y , LayerMask.GetMask("platform"));
        box.transform.position = rigid.position - new Vector2(0, sprite.bounds.extents.y * 0.52f - playerHitBox.offset.y);
        box.transform.localScale = boxsize;
        if (rayHit.collider != null)
        {
            //Debug.Log(rayHit.distance);
            if (rayHit.distance < 0.1f)
            {
                playerAnimator.SetBool("isFalling", false);
                playerAnimator.SetBool("isJumping", false);

                weaponAnimator.SetBool("isFalling", false);
                weaponAnimator.SetBool("isJumping", false);

                jump = false;
                dJump = false;
                if (isAir)
                {
                    isAir = false;
                    playerHitBox.offset = new Vector2(playerHitBox.offset.x, collOffsetY);

                    if (Input.GetAxisRaw("Horizontal") == 0)
                    {
                        rigid.velocity = Vector2.zero;
                        Debug.Log("벡터 초기화");
                    }
                    else
                    {
                        rigid.velocity *= Vector2.right;
                    }   
                }
                //Debug.Log(rayHit.collider.name + ":" + rayHit.distance);
            }
        }
        else //바닥이 없을때
        {
            if (rigid.velocity.y < 0)
            {
                if (rigid.velocity.y < minVelocityY) rigid.velocity = new Vector2(rigid.velocity.x, minVelocityY); //최대 낙하 속도 제어

                if (!isAir)
                {
                    isAir = true;
                    if (!jump) jump = true;
                    playerAnimator.SetBool("isFalling", true);
                    playerAnimator.SetBool("isJumping", false);

                    weaponAnimator.SetBool("isFalling", true);
                    weaponAnimator.SetBool("isJumping", false);

                }
                else
                {
                    playerAnimator.SetBool("isFalling", true);
                    playerAnimator.SetBool("isJumping", false);

                    weaponAnimator.SetBool("isFalling", true);
                    weaponAnimator.SetBool("isJumping", false);
                }
            }
        }
        if (enable && !isDash) Move();
        Jump();
        if (enable) Dash();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ////Debug.Log("Attach : " + collision.gameObject.layer);
        //if (
        //    (collision.gameObject.layer == 8 ||
        //    (collision.gameObject.layer == 9 && collision.gameObject.GetComponent<BlockStatus>().type != "Up")) &&
        //        (rigid.velocity.y < 0) || (rigid.velocity.y == 0))
        //{
        //    dJump = false;
        //    jump = false;
        //    isAir = false;
        //}

        //if (collision.gameObject.layer == 9 && rigid.velocity.y < 0)
        //{
        //    GetEventBlock(collision);
        //}

        //if ((collision.gameObject.tag == "Enermy" && !collision.isTrigger) || (collision.gameObject.tag == "Boss" && !collision.isTrigger))
          //  playerDie();
    }
    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    //Debug.Log("exit : " + collision.gameObject.layer);
    //    if ((collision.gameObject.layer == 8 || collision.gameObject.layer == 9) &&
    //        rigid.velocity.y < 0)
    //    {
    //        if (!jump)
    //        {
    //            jump = true;
    //            isAir = true;
    //        }

    //    }
    //}
    /// //////////////////////////////////////////////////////
    void GetEventBlock(Collider2D collision)
    {
        BlockStatus block = collision.gameObject.GetComponent<BlockStatus>();
        //Debug.Log("block.type: " + block.type);
        switch (block.type)
        {
            case "Up":
                rigid.velocity = Vector2.zero;
                Vector2 upVelocity = new Vector2(0, block.value);
                rigid.AddForce(upVelocity, ForceMode2D.Impulse);
                playerAnimator.SetBool("isJumping", true);
                Debug.Log("up");
                isAir = true;
                break;
        }
    }
    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        //rigid.velocity = new Vector2(h * moveSpeed, rigid.velocity.y);
        rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);
        if (h != 0)
        {
            if (!isAir)
            {
                playerAnimator.SetBool("isMoving", true);
                weaponAnimator.SetBool("isMoving", true);
                rigid.velocity = new Vector2(rigid.velocity.x, 0);
                rigid.gravityScale = 0.1f;
                //Debug.Log("이동");
            }
            else
            {
                if (playerAnimator.GetBool("isMoving")) playerAnimator.SetBool("isMoving", false);
                if (weaponAnimator.GetBool("isMoving")) weaponAnimator.SetBool("isMoving", false);
            }
        }
        else //좌우 이동입력이 없는 경우
        {
            playerAnimator.SetBool("isMoving", false);
            weaponAnimator.SetBool("isMoving", false);
            if (!isAir)
            {
                rigid.velocity = Vector2.zero;
                rigid.gravityScale = 0.1f;
            }
            else
            {
                rigid.velocity = new Vector2(0,rigid.velocity.y);
            }
        }
        if (h < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (h > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        if (rigid.velocity.x > moveSpeed)
        {
            rigid.velocity = new Vector2(moveSpeed, rigid.velocity.y);

        }else if(rigid.velocity.x < moveSpeed*(-1))
        {
            rigid.velocity = new Vector2(moveSpeed*(-1), rigid.velocity.y);
        }
    }
    void Jump()
    {
        if (!isJumping)
            return;
        rigid.velocity = new Vector2(rigid.velocity.x, 0);
        rigid.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        isJumping = false;
        isAir = true;
        jump = true;

        playerAnimator.SetBool("isJumping", true);
        weaponAnimator.SetBool("isJumping", true);
        CreateJumpEffect();
        Debug.Log("점프");
    }

    void Dash()
    {
        if (isDash)
        {
            curruntDash -= Time.deltaTime;
            if (curruntDash < 0)
            {
                //대쉬 종료
                playerAnimator.SetBool("isDash", false);
                weaponAnimator.SetBool("isDash", false);
                invincibility = false;
                isDash = false;
            }
            else //대쉬 진행
            {
                playerAnimator.SetBool("isDash", true);
                weaponAnimator.SetBool("isDash", true);
                rigid.velocity = new Vector2(transform.localScale.x * dashSpeed,0);
                invincibility = true;
            }
        }
    }
    void CreateJumpEffect()
    {
        //오브젝트가 없으면 생성
        if(obj_effect_jump == null)
        {
            obj_effect_jump = Instantiate(effect_jump, transform);
        }
        else
        {
            obj_effect_jump.SetActive(true);
            obj_effect_jump.GetComponent<Animator>().Play(Animator.StringToHash("effect_jump1"),-1,0);
        }
    }

    IEnumerator CheckDashCooltime()
    {
        yield return new WaitForSeconds(dashCoolTime);
        dash = false;
        Debug.Log("대쉬 쿨타임 온");
    }
    IEnumerator Shoot()
    {
        playerShoot = false;
        yield return new WaitForSeconds(attackDelay);
        playerShoot = true;
    }
    IEnumerator ReLoad()
    {
        playerShoot = false;
        isReloading = true;
        Debug.Log("재장전");
        yield return new WaitForSeconds(attackCoolTime);
        isReloading = false;
        usedBullets = 0;
        ui_gunner.SetUsedBullet(usedBullets);
        playerShoot = true;
    }

    void SetWeapon()
    {
        switch (weaponMode)
        {
            case 0: //핸드건
                bullets_weapon = 6;
                usedBullets = 0;
                attackCoolTime = 1.5f;
                attackDelay = 0.2f;
                break;
        }

        ui_gunner.SetBulletUI(bullets_weapon,attackCoolTime);
    }
    void playerDie() // 플레이어가 죽을때
    {
        SoundManage.soundManage.SoundPlay("sndEnemyHit");
        for (int i = 0; i < bloodMaxPool; i++)
        {
            if (bloodArray[i] == null)
            {
                bloodArray[i] = bloodPool.NewItem();
                bloodArray[i].transform.position = transform.position;
                bloodArray[i].transform.localScale = gameObject.transform.localScale;
            }
        }
        GameManager.gameOver = true;
        gameObject.SetActive(false);
        //Destroy(gameObject);
    }
    public void playerDieBySystem()
    {
        playerDie();
    }
    public void setRestart()
    {
        Camera.main.GetComponent<CameraControl>().moveToPlayer = true;
        if (!playerShoot)
            playerShoot = true;

        for (int i = 0; i < bloodMaxPool; i++)
        {
            if (bloodArray[i] != null)
            {
                bloodArray[i].GetComponent<blood>().isPlayerDead = false;
                bloodPool.RemoveItem(bloodArray[i]);
                bloodArray[i] = null;
            }
        }
    }
}
