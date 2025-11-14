using UnityEngine;

public class House : MonoBehaviour
{
    private int woodAmount = 2;
    [SerializeField] private GameObject houseCollider;
    [SerializeField] private Transform point;
    private bool detectingPlayer;

    [SerializeField] private SpriteRenderer spriteHouse; 
    [SerializeField] private Color startColor;
    [SerializeField] private Color endColor;

    [SerializeField] private float timeAmount;
    private float timeCount;

    private bool isBeginning;

    private PlayerItens playerItens;
    private PlayerAnim playerAnim;
    private Player player;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerItens = FindObjectOfType<PlayerItens>();
        playerAnim = playerItens.GetComponent<PlayerAnim>();
        player = playerItens.GetComponent<Player>();
    }

    private void Update()
    {
        if (detectingPlayer && Input.GetKeyDown(KeyCode.E) && playerItens.TotalWood >= woodAmount)
        {
            isBeginning = true;
            playerAnim.OnHammeringStarted();
            spriteHouse.color = startColor;
            playerItens.transform.position = point.position;
            player.IsPaused = true;
            
        }

        OnHammering();
    }

    void OnHammering()
    {
        if (isBeginning)
        {
            timeCount += Time.deltaTime;

            if (timeCount >= timeAmount)
            {
                //CASA FOI CONSTRUIDA
                playerAnim.OnHammeringEnded();
                spriteHouse.color = endColor;
                houseCollider.SetActive(true);
                playerItens.TotalWood -= woodAmount;
                player.IsPaused = false;
                isBeginning = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            detectingPlayer = true;
        }

    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            detectingPlayer = false;
        }
    }
}
