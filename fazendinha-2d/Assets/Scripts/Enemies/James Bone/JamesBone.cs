using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class JamesBone : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private AnimControl animControl;
    [SerializeField] private NavMeshAgent agent;

    [Header("Stats")]
    [SerializeField] private float currentHealth;
    [SerializeField] private float totalHealth;
    public Image healthBar;
    private bool isDead;

    public float CurrentHealth
    {
        get { return currentHealth; }
        set { currentHealth = value; }
    }
    public float TotalHealth
    {
        get { return totalHealth; }
        set { totalHealth = value; }
    }

    public bool IsDead
    {
        get { return isDead; }
        set { isDead = value; }
    }

    private Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindObjectOfType<Player>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentHealth = totalHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead)
        {
            agent.SetDestination(player.transform.position);

            if (Vector2.Distance(transform.position, player.transform.position) <= agent.stoppingDistance)
            {
                // inimigo alcança o personagem e para...
                animControl.PlayAnim(2);
            }

            else
            {
                //inimigo perseguindo o personagem...
                animControl.PlayAnim(1);
            }

            float posX = player.transform.position.x - transform.position.x;

            if (posX > 0)
            {
                transform.eulerAngles = new Vector2(0, 0);
            }

            else
            {
                transform.eulerAngles = new Vector2(0, 180);
            }
        }
        
    }
}
