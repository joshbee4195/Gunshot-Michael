using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Manager : MonoBehaviour
{

    public GameObject person;
    public GameObject ammoPickup;

    public Transform spawnpoint;

    public Player player;

    public GameObject currentTarget;

    public List<GameObject> characters;
    public int characterThresh;
    public int characterInitial;
    public int minChars;


    public List<GameObject> pickups;
    public int pickupThresh;

    public float[] randomZ;

    public bool dir;


    public AudioSource shutup;

    public bool played;

    public GameObject gun;

    public GameObject crosshair;

    public VideoPlayer skengman;

    public int pointThresh;

    private bool skengmanSubscribed = false;

    public GameObject endScreen;
    public GameObject pointsText;

    public TextMeshProUGUI endPointsText;

    // Start is called before the first frame update
    void Start()
    {
        characterInitial = characterThresh;

        endScreen.SetActive(false);

        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        //choose new target when current one destroyed

        //spawn new people

        if (characters.Count < characterThresh)
        {
            //spawn character at random point


            int dirT = (Random.Range(0, 2));

            if (dirT == 0)
            {
                dir = true;
            }

            else
            {
                dir = false;
            }

            spawnpoint.transform.position = new Vector3(22, 2, randomZ[Random.Range(0, randomZ.Length)]);


            if (dir)
            {
                spawnpoint.transform.position += new Vector3(-40, 0, 0);
            }

            GameObject p1 = Instantiate(person, spawnpoint.transform.position, Quaternion.identity);

            characters.Add(p1);

            p1.GetComponent<Enemy>().dir = 0;
            // 
            if (dir)
            {
                p1.GetComponent<Enemy>().dir = 1;
            }


        }


        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i] == null)
            {
                characters.RemoveAt(i);
            }
        }

            int targetNum = 0;

        for (int i = 0; i < characters.Count; i++)
        {

            if (characters[i] != null)
            {
                if (characters[i].GetComponent<Enemy>().target)
                {
                    targetNum += 1;
                }
            }
        }

        if (targetNum == 0)
        {
            Debug.Log(characters.Count);

            if (characters.Count > minChars)
            {
                int randChar = Random.Range(0, characters.Count);

                characters[randChar].GetComponent<Enemy>().target = true;
            }
        }


        //pickups
        if (pickups.Count < pickupThresh)
        {
            //spawn character at random point

            GameObject p1 = Instantiate(ammoPickup, spawnpoint.transform.position, Quaternion.identity);

            pickups.Add(p1);
        }

        if (player.isPaused)
        {
            Time.timeScale = 0;

            if (!played)
            {
                shutup.Play();
                played = true;
            }

            crosshair.SetActive(false);
            gun.SetActive(false);

            // skengman.Play();
            pointsText.SetActive(false);

            if (skengman != null)
            {
                // play the video
                if (!skengman.isPlaying) skengman.Play();

                // subscribe once to the loopPointReached event
                if (!skengmanSubscribed)
                {
                    skengman.loopPointReached += Skengman_loopPointReached;
                    skengmanSubscribed = true;
                }
            }

            // skengman.loopPointReached += Skengman_loopPointReached; 
        }



        //difficulty increase


       // if (player.score intThresh)
        {
           // characterThresh = 6;
        }

      //  int scores = player.score % pointThresh;

      //  characterThresh = characterInitial + scores;
    }


    private void Skengman_loopPointReached(VideoPlayer source)
    {
        // unsubscribe first to avoid duplicate callbacks
        source.loopPointReached -= Skengman_loopPointReached;

        // stop playback and destroy the VideoPlayer's GameObject
        if (source.isPlaying) source.Stop();
        Destroy(source.gameObject);


        endScreen.SetActive(true);

        endPointsText.SetText(player.score.ToString() + " points");
        /*
        // restore game state
        Time.timeScale = 1f;
        crosshair.SetActive(true);
        gun.SetActive(true);
        played = false;
        player.isPaused = false;

        // reset subscription flag
        skengmanSubscribed = false;
        // clear reference to avoid using the destroyed player later
        skengman = null;

        */

    }

    public void AddCharacters()
    {
        int scores = (int)(player.score / pointThresh);

        characterThresh = characterInitial + scores;
    }


    public void Restart()
    {

        Time.timeScale = 1;
        endScreen.SetActive(false);

        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

   
    public void QuitGame()
    {
        Application.Quit();
    }


    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "enemy")
        {
            Destroy(other.gameObject);
        }
    }
}
