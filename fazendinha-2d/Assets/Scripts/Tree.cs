using UnityEngine;

public class Tree : MonoBehaviour
{

    [SerializeField] private int treeHealth;

    private Animator anim;

    public GameObject woodPrefab;

    [SerializeField] private int totalWood;

    [SerializeField] private ParticleSystem leafs;

    private bool isCut;


    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnHit()
    {
        treeHealth--;

        anim.SetTrigger("isHit");

        leafs.Play();

        if (treeHealth <= 0)
        {
            for (int i = 0; i < totalWood; i++)
            {
                Instantiate(woodPrefab, transform.position + new Vector3(Random.Range(-2, 2), Random.Range(-2, 2), 0), transform.rotation);  
            }

            anim.SetTrigger("cut");

            isCut = true;

        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Axe") && !isCut)
        {
            OnHit();
        }
    }
    
}
