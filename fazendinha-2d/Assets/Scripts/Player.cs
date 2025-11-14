using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rig;
    private PlayerItens playerItens;
    private PlayerAnim playerAnim;

    [Header("Speed Settings")]
    [SerializeField] private float speed;
    [SerializeField] private float runSpeed;
    private float initialSpeed;
    private bool _isRunning;
    private bool _isRolling;
    private bool _isCutting;
    private bool _isDigging;
    private bool _isWatering;
    private bool isPaused;
    private bool isAttacking;
    private bool hit;
    private int handlingObjt;
    private Vector2 _direction;
    [SerializeField] private int health;

    public int Health
    {
        get { return health; }
        set { health = value; }
    }

    public bool IsAttacking
    {
        get { return isAttacking; }
        set { isAttacking = value; }
    }

    public bool Hit
    {
        get { return hit; }
        set { hit = value; }
    }

    public bool IsPaused
    {
        get { return isPaused; }
        set { isPaused = value; }
    }

    public int HandlingObjt
    {
        get { return handlingObjt; }
        set { handlingObjt = value; }
    }

    public Vector2 Direction
    {
        get { return _direction; }
        set { _direction = value; }
    }

    public bool IsRunning
    {
        get { return _isRunning; }
        set { _isRunning = value; }
    } 

    public bool IsRolling
    {
        get { return _isRolling; }
        set { _isRolling = value; }
    }

    public bool IsCutting
    {
        get { return _isCutting; }
        set { _isCutting = value; }
    }

    public bool IsDigging
    {
        get { return _isDigging; }
        set { _isDigging = value; }
    }

    public bool IsWatering
    {
        get { return _isWatering; }
        set { _isWatering = value; }
    }

    private void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        playerItens = GetComponent<PlayerItens>();
        initialSpeed = speed;
    }
   

    private void Update()
    {
        if (!isPaused)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                handlingObjt = 0;
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                handlingObjt = 1;
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                handlingObjt = 2;
            }

            OnInput();
            OnRun();
            OnRoll();
            OnCutting();
            OnDigging();
            OnWatering();
            OnAttack();
          
        }
        
    }

    private void FixedUpdate()
    {
        if (!isPaused)
        {
            OnMove();
        }
        
    }

    #region Movement

    void OnInput()
    {
        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    void OnMove()
    {
        rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
    }

    void OnRun()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = runSpeed;
            _isRunning = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift)) 
        {
            speed = initialSpeed;
            _isRunning = false;
        }
    }

    void OnRoll()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            speed = runSpeed;
            _isRolling = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            speed = initialSpeed;
            _isRolling = false;
        }
    }

    void OnAttack()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isAttacking = true;
        }

        if (Input.GetMouseButtonUp(1))
        {

            isAttacking = false;
        }
    }

    void OnCutting()
    {
        if (handlingObjt == 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _isCutting = true;
                speed = 0;
            }

            if (Input.GetMouseButtonUp(0))
            {
                _isCutting = false;
                speed = initialSpeed;
            }
        }
        
    }

    void OnDigging()
    {
        if(handlingObjt == 1)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _isDigging = true;
                speed = 0;
            }

            if (Input.GetMouseButtonUp(0))
            {
                _isDigging = false;
                speed = initialSpeed;
            }
        }
        
    }

    void OnWatering()
    {
        if(handlingObjt == 2 )
        {
            if (Input.GetMouseButtonDown(0) && playerItens.CurrentWater > 0)
            {
                _isWatering = true;
                speed = 0;
            }

            if (Input.GetMouseButtonUp(0) || playerItens.CurrentWater <= 0)
            {
                _isWatering = false;
                speed = initialSpeed;
            }

            if (_isWatering)
            {
                playerItens.CurrentWater -= 0.03f;
            }

        }
    }

    #endregion

}
