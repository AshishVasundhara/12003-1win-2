using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : InputManager
{
    public static PlayerManager instance { get; set; }
    public float PlayerSpeed = 10;
    public AnimationController PlayerAnimControl;
    public GameObject[] Player;

    void Awake()
    {
        instance = this;

    }
    private void Start()
    {
        Player[PlayerPrefs.GetInt("PlayerType", 0)].SetActive(true);
    }
    private void Update()
    {
        if (move)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * PlayerSpeed);
        }
    }
}
