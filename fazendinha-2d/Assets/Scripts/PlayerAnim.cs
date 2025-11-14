using UnityEngine;
using UnityEngine.Rendering;

public class PlayerAnim : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask enemyLayer;

    private Player player;
    //private AnimControl animControl;

    private Animator anim;
    private Fishing fishing;
    private float recoveryTime = 1f;
    private float timeCount;
    private bool isHitting;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Player>();
        anim = GetComponent<Animator>();
        fishing = FindObjectOfType<Fishing>();
        //animControl = GetComponentInChildren<AnimControl>();
    }

    // Update is called once per frame
    void Update()
    {

        OnMove();
        OnRun();
        OnAttackAnim();

        if (isHitting)
        {
            timeCount += Time.deltaTime;

            if (timeCount >= recoveryTime)
            {
                isHitting = false;
                timeCount = 0;
            }

        }
    }

    private void FixedUpdate()
    {
        //OnAttackHit();
    }

    #region Movement

    void OnMove()
    {
        if (player.Direction.sqrMagnitude > 0)
        {
            if (player.IsRolling)
            {
                anim.SetTrigger("isRoll");
            }
            anim.SetInteger("transition", 1);
        }

        else
        {
            anim.SetInteger("transition", 0);
        }

        if (player.Direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }

        if (player.Direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }

        if (player.IsCutting)
        {
            anim.SetInteger("transition", 3);
        }

        if (player.IsDigging)
        {
            anim.SetInteger("transition", 4);
        }

        if (player.IsWatering)
        {
            anim.SetInteger("transition", 5);
        }
    }

    void OnRun()
    {
        if (player.IsRunning)
        {
            anim.SetInteger("transition", 2);
        }
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.transform.position, radius);
    }

    public void OnFishingStarted()
    {
        anim.SetTrigger("isFishing");
        player.IsPaused = true;
    }

    public void OnFishingEnded()
    {
        fishing.OnFishing();
        player.IsPaused = false;
    }

    public void OnHammeringStarted()
    {
        anim.SetBool("isHammering", true);
    }

    public void OnHammeringEnded()
    {
        anim.SetBool("isHammering", false);
    }

    public void OnAttackAnim()
    {
        if (player.IsAttacking)
        {
            anim.SetTrigger("isAttacking");
            player.IsAttacking = false;
        }
    }

    public void OnAttackHit()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.transform.position, radius, enemyLayer);

        if (hit != null)
        {
            hit.GetComponentInChildren<AnimControl>().OnHit();
        }
    }
  
    public void OnHit()
    {
        if (!isHitting)
        {
            isHitting = true;
            player.Health--;
            
            anim.SetTrigger("hit");
            
            if (player.Health <= 0)
            {
                anim.SetTrigger("death");
                Destroy(gameObject, 1f);
            }

            else
            {
                anim.SetTrigger("hit");
            }
        }
        
    }

}
