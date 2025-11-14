using UnityEngine;

public class PlayerItens : MonoBehaviour
{
    [Header("Amount")]
    [SerializeField] private float _currentWater;
    [SerializeField] private int _totalWood;
    [SerializeField] private int carrots;
    [SerializeField] private int fishes;

    [Header("Limit")]
    private float limitWater = 20f;
    private float limitWood = 4f;
    private float limitCarrot = 4f;
    private float limitFish = 4f;

    public float LimitFish
    {
        get { return limitFish; }
        set { limitFish = value; }
    }

    public float LimitWater
    {
        get { return limitWater; }
        set { limitWater = value; }
    }

    public float LimitWood
    {
        get { return limitWood; }
        set { limitWood = value; }
    }

    public float LimitCarrot
    {
        get { return limitCarrot; }
        set { limitCarrot = value; }
    }

    public int TotalWood
    {
        get { return _totalWood; }
        set { _totalWood = value; }
    }

    public float CurrentWater
    {
        get { return _currentWater; }
        set { _currentWater = value; }
    }

    public int Carrots
    {
        get { return carrots; }
        set { carrots = value; }
    }
    
    public int Fishes
    {
        get { return fishes; }
        set { fishes = value; }
    }

    public void WaterLimit(float water)
    {
        if(_currentWater < limitWater)
        {
            _currentWater += water;
        }
    }

}
