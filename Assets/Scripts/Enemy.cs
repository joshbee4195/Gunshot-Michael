using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public Player player;

    public bool target;

    public Material white;
    public Material red;

    public Renderer rend;


    public float distToPlayer;

    public float speed;
    public int dir;

    public Manager manager;

    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>();

        rend = GetComponent<Renderer>();

        speed = Random.Range(0, 0.06f);

        manager = FindObjectOfType<Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target)
        {
            rend.material = red;
        }

        else
        {
            rend.material = white;
        }


        //movement


        //distance check

        //if target
        distToPlayer = Vector3.Distance(player.transform.position, transform.position);


        //move across road

        //slide between players

        if (!player.isPaused)
        {

            if (dir == 0)
            {
                transform.position += new Vector3(-speed, 0, 0);
            }

            else
            {
                transform.position += new Vector3(speed, 0, 0);
            }

        }

    }

    public void OnTriggerEnter(Collider other)
    {
        if (target)
        {
            if (other.gameObject.tag == "bullet")
            {


                //progress to next target

                manager.AddCharacters();

                player.score += 1;

                player.score += (int)distToPlayer;

                Destroy(other.gameObject);
                Destroy(gameObject);
            }
        }

        else
        {
            //fail

            if (other.gameObject.tag == "bullet")
            {


               // Time.timeScale = 0;

                player.isPaused = true;
            }
        }
    }
}
