using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodenBlock : MonoBehaviour
{
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.tag == "ZombieHead")
    //    {
    //        other.gameObject.tag = "Untagged";
    //        Destroy(other.GetComponent<BoxCollider>());
    //        Transform die = other.gameObject.transform;
    //        GameObject a = Instantiate(other.GetComponentInParent<Zombie>().diePrefabe, die.position, Quaternion.identity);
    //        a.transform.localScale = die.transform.parent.localScale;

    //        SoundManager.instance.SoundPlay(SoundName.Zombie_Dead);
    //        Shoot.Instent.CheckLevelComplte(other.transform);
    //        Destroy(other.transform.parent.gameObject);
    //    }

    //}
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "ZombieHead" || collision.gameObject.tag == "ZombieBody")
        {
            if (collision.transform.GetComponentInParent<Zombie>().ZombieAlive == true)
            {
                collision.transform.GetComponentInParent<Zombie>().ZombieAlive = false;
                Transform die = collision.gameObject.transform;
                GameObject a = Instantiate(collision.gameObject.GetComponentInParent<Zombie>().diePrefabe, die.position, Quaternion.identity);
                a.transform.localScale = die.transform.parent.localScale;

                SoundManager.instance.SoundPlay(SoundName.Zombie_Dead);
                Shoot.Instent.CheckLevelComplte(collision.transform);
                Destroy(collision.transform.parent.gameObject);
            }
        }
    }
}
