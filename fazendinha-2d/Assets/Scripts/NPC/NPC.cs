using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField]private float speed;
    private float initialSpeed;
    private int index;
    private Animator anim;
    
    public List<Transform> paths = new List<Transform>();

    private void Start()
    {
        initialSpeed = speed;
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (DialogueControl.instance.isShowing)
        {
            speed = 0;
            anim.SetBool("isWalk", false);
        }

        else
        {
            speed = initialSpeed;
            anim.SetBool("isWalk", true);
        }

        transform.position = Vector2.MoveTowards(transform.position, paths[index].position, speed * Time.deltaTime);

        if(Vector2.Distance(transform.position, paths[index].position) < 0.1)
        {
            if (index < paths.Count - 1)
            {
                //index++;
                index = Random.Range(0, paths.Count - 1);
            }

            else
            {
                index = 0;
            }
        }

        Vector2 direction = paths[index].position - transform.position;

        if(direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }

        if(direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }
    }
}
