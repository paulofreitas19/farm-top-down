using UnityEngine;

public class Fishing : MonoBehaviour
{
    [SerializeField]private GameObject fishPrefab;

    private bool detectingPlayer;
    [SerializeField]private int percentege;

    private PlayerItens playerItens;
    private PlayerAnim playerAnim;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerItens = FindObjectOfType<PlayerItens>();
        playerAnim = playerItens.GetComponent<PlayerAnim>();
        
    }

    private void Update()
    {
        if (detectingPlayer && Input.GetKeyDown(KeyCode.E))
        {
            playerAnim.OnFishingStarted();
            
        }
    }

    public void OnFishing()
    {
        int randomValue = Random.Range(0, 100);

        if (randomValue <= percentege)
        {
            //pescou o peixe
            //Debug.Log("Pesquémo!");
            Instantiate(fishPrefab, playerItens.transform.position + new Vector3(Random.Range(-2, -0.5f), 0, 0), Quaternion.identity);
        }

        else
        {
            //percou ar
            Debug.Log("Não Pesquémo!");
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
