using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{
    public static Shoot Instent { get; set; }
    public GameObject Bullet;
    public Transform Hand;
    public Transform GunPoint;
    public Material material;
    public GameObject Gamee;
    public static int reflactionCount = 10;
    public LayerMask lm;
    public int KilledZombies;
    LaserBeam beam;
    public int NoOfBullets = 0;
    public int NoOfBulletsDestroyed = 0;
    // Update is called once per frame

    public int Speed;
    private float rotationSpeed = 10f;
    private void Awake()
    {
        Instent = this;
    }

    private void Start()
    {
        NoOfBullets = 0;
    }

    void Update()
    {
        if (GameManager.instance.Gamestate == GameState.Playing)
        {

            if (Input.touchCount > 0)
            {
                // Get the first touch (user finger touch)
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Moved)
                {
                    // Calculate the direction from the GameObject to the touch position
                    Vector3 direction = touch.position - (Vector2)Camera.main.WorldToScreenPoint(Hand.position);
                    direction.z = 0; // Zero out the z-axis because we only need the 2D direction

                    // Calculate the rotation angle in degrees using the Atan2 function
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                    // Rotate the GameObject towards the touch position
                    Quaternion targetRotation = Quaternion.Euler(new Vector3(-angle, 90, 0));
                    Hand.rotation = Quaternion.Slerp(Hand.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
            }
            //}
            if (Input.GetMouseButtonUp(0) && NoOfBullets < 5 && !EventSystem.current.currentSelectedGameObject)
            {
                Fire();
            }
        }
    }

    public void CheckLevelComplte(Transform pos)
    {
        GameObject Scro = Instantiate(CanvasManager.instance.ScorePrefab);
        Scro.transform.position = pos.position;
        Scro.transform.localScale = new Vector3(0.0015f, 0.0015f, 0.0015f);
        Scro.GetComponentInChildren<Text>().text = "500";
        Destroy(Scro, 0.3f);
        CanvasManager.instance.UpdateScoreText(500);
        KilledZombies++;
        if (LevelManager.instance.Levels[GameConfige.CurrentLevel].NumberOfZombies <= KilledZombies)
        {
            //GameManager.instance.Gamestate = GameState.Complete;
            Win();
        }
    }

    void Win()
    {
        StartCoroutine(GameWin());
    }

    IEnumerator GameWin()
    {
        yield return new WaitForSeconds(2f);
        GameManager.instance.GameComplete();
    }

    public void Fire()
    {
        CanvasManager.instance.Bullets[NoOfBullets].SetActive(false);
        NoOfBullets++;
        beam = new LaserBeam(GunPoint.position, GunPoint.up * -1, material, Gamee, lm);
        GameObject bullet = Instantiate(Bullet, GunPoint.position, Quaternion.identity);
        //bullet.transform.parent = null;
        bullet.GetComponent<Bullet>().points = beam.laserIndices;
        SoundManager.instance.SoundPlay(SoundName.Fire);
    }

}
