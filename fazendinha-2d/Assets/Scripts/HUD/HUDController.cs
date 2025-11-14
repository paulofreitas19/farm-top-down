using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Itens")]
    [SerializeField] private Image waterUIBar;
    [SerializeField] private Image woodUIBar;
    [SerializeField] private Image carrotUIBar;
    [SerializeField] private Image fishUIBar;

    [Header("Tools")]
    public List<Image> toolsUI = new List<Image>();
    [SerializeField]private Color selectColor;
    [SerializeField]private Color alphaColor;

    private PlayerItens playerItens;
    private Player player;

    private void Awake()
    {
        playerItens = FindObjectOfType<PlayerItens>();
        player = playerItens.GetComponent<Player>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waterUIBar.fillAmount = 0f;
        woodUIBar.fillAmount = 0f;
        carrotUIBar.fillAmount = 0f;
        fishUIBar.fillAmount = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        waterUIBar.fillAmount = playerItens.CurrentWater / playerItens.LimitWater;
        woodUIBar.fillAmount = playerItens.TotalWood / playerItens.LimitWood;
        carrotUIBar.fillAmount = playerItens.Carrots / playerItens.LimitCarrot;
        fishUIBar.fillAmount = playerItens.Fishes / playerItens.LimitFish;

        //toolsUI[player.HandlingObjt].color = selectColor;
        for (int i = 0; i < toolsUI.Count; i++)
        {
            if(i == player.HandlingObjt)
            {
                toolsUI[i].color = selectColor;
            }

            else
            {
                toolsUI[i].color = alphaColor;
            }
        }
    }
}
