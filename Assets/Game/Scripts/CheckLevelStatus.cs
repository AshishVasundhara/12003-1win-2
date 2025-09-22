using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckLevelStatus : MonoBehaviour
{
    public List<int> EnableLevels;
    public List<GameObject> LevlBunchs;

    private void OnEnable()
    {
        for (int i = 0; i < EnableLevels.Count; i++)
        {
            if (EnableLevels[i] < GameConfige.LevelID || EnableLevels[i] == 0)
            {
                //Unlock
                LevlBunchs[i].transform.GetChild(2).gameObject.SetActive(false);
                LevlBunchs[i].GetComponent<Button>().interactable = true;
            }
            else
            {
                //Lock
                LevlBunchs[i].transform.GetChild(2).gameObject.SetActive(true);
                LevlBunchs[i].GetComponent<Button>().interactable = false;
            }
        }
    }
}
