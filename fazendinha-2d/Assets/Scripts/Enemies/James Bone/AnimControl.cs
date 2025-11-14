using UnityEngine;

public class AnimControl : MonoBehaviour
{
    private PlayerAnim playerAnim;
    private Animator anim;
    [SerializeField]private Transform attackPoint;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask playerLayer;

    private JamesBone jamesBone;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        playerAnim = FindObjectOfType<PlayerAnim>();
        jamesBone = GetComponentInParent<JamesBone>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAnim(int value)
    {
        anim.SetInteger("transition", value);
    }

    public void OnAttack()
    {
        if (!jamesBone.IsDead)
        {
            Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, radius, playerLayer);

            if (hit != null)
            {
                playerAnim.OnHit();
            }
        }  
    }

    public void OnHit()
    {
        jamesBone.CurrentHealth--;

        if (jamesBone.CurrentHealth <= 0)
        {
            jamesBone.IsDead = true;
            anim.SetTrigger("death");
            Destroy(jamesBone.gameObject, 1f);
        }

        else
        {
            anim.SetTrigger("hit");
        }

        jamesBone.healthBar.fillAmount = jamesBone.CurrentHealth / jamesBone.TotalHealth;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, radius);
    }
}
