using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int Counter = 0;
    public float speed;
    public List<Vector3> points = new List<Vector3>();
    //public GameObject zombie_die;
    public GameObject BluidParticle;

    // Start is called before the first frame update
    void Start()
    {
        transform.LookAt(points[1]);
        Invoke(nameof(OnBulltDestroyCheck), 7);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Mirror")
        {

            if (Counter == points.Count - 1)
            {
                OnBulltDestroyCheck();
                Destroy(gameObject);
            }
            else
            {
                Counter++;
                SoundManager.instance.SoundPlay(SoundName.HitWall);
                transform.LookAt(points[Counter]);
            }

        }

        if (other.gameObject.tag == "ZombieBody" || other.gameObject.tag == "ZombieHead")
        {
            if (other.GetComponentInParent<Zombie>().ZombieAlive == true)
            {
                other.GetComponentInParent<Zombie>().ZombieAlive = false;
                other.gameObject.tag = "Untagged";
                Destroy(other.GetComponent<BoxCollider>());
                Transform die = other.gameObject.transform;
                GameObject a = Instantiate(other.GetComponentInParent<Zombie>().diePrefabe, die.position, Quaternion.identity);
                a.transform.localScale = die.transform.parent.localScale;

                SoundManager.instance.SoundPlay(SoundName.Zombie_Dead);
                Shoot.Instent.CheckLevelComplte(other.transform);
                Destroy(other.transform.parent.gameObject);
            }
        }
        if (other.gameObject.tag == "Box")
        {
            OnBulltDestroyCheck();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        if (other.tag == "WoodenBlock" || other.gameObject.tag == "Box2")
        {
            other.GetComponent<Rigidbody>().AddForce(transform.forward * 50, ForceMode.Impulse);
            StartCoroutine(Wait());
        }
    }

    private void OnBulltDestroyCheck()
    {
        Shoot.Instent.NoOfBulletsDestroyed++;
        if (Shoot.Instent.NoOfBulletsDestroyed >= 5 && Shoot.Instent.NoOfBullets >= 5 && GameManager.instance.Gamestate == GameState.Playing  && Shoot.Instent.KilledZombies != LevelManager.instance.Levels[GameConfige.CurrentLevel].NumberOfZombies)
        {
            GameManager.instance.GameOver();
        }
        Destroy(gameObject);
    }

    IEnumerator Wait()
    {
        gameObject.GetComponent<Collider>().enabled = false;
        gameObject.transform.GetChild(transform.childCount - 1).gameObject.SetActive(false);
        gameObject.GetComponent<TrailRenderer>().enabled = false;
        yield return new WaitForSeconds(1f);
        OnBulltDestroyCheck();
        Destroy(gameObject);
    }
    //private void OnCollisionEnter(Collision collision)
    //{

    //    if (collision.gameObject.tag == "Mirror")
    //    {

    //        if (Counter == points.Count - 1)
    //        {
    //            Destroy(gameObject);
    //        }
    //        else
    //        {
    //            Counter++;
    //            transform.LookAt(points[Counter]);
    //        }

    //    }
    //}
}
