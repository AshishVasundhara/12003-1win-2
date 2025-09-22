using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager instance { get; set; }


    public GameObject HomePanel;
    public GameObject StartPanel;
    public GameObject PlayingPanel;
    public GameObject GameOverPanel;
    public GameObject GameCompletePanel;
    public GameObject SettingPanel;
    public GameObject LevelPanel;
    public GameObject PausePanel;
    public GameObject SubPanel;
    public GameObject ExitPanel;

    [SerializeField]
    Image levelProgressImage;

    [Header("Level Text")]
    [SerializeField]
    Text levelnotxt;
    public List<GameObject> Levels = new List<GameObject>();


    [Header("Next & Home Button")]
    public GameObject Next_Button;
    public GameObject Home_Button;

    [Header("Setting")]
    public Toggle MusicToggle;
    public Toggle SoundToggle;
    public AudioSource MusicAudiosource;
    public AudioSource SoundAudiosource;
    public static int count = 0;
    public Text CompletScoreText;
    public Text GameOverScoreText;
    public List<GameObject> Bullets;
    public GameObject ScorePrefab;


    int quick_count;

    private void Awake()
    {
        instance = this;

        Screen.orientation = ScreenOrientation.LandscapeLeft;

        PlayerPrefs.SetInt("UnlockLevelID_" + 0, 1);
        levelnotxt.text = "Level " + (GameConfige.CurrentLevel+1).ToString();

        if (GameConfige.CurrentLevel >= 44)
        {
            Next_Button.SetActive(false);
            Home_Button.SetActive(true);
        }
        else
        {
            Next_Button.SetActive(true);
            Home_Button.SetActive(false);
        }

        StartPanel.SetActive(false);
        PlayingPanel.SetActive(false);
        GameOverPanel.SetActive(false);
        GameCompletePanel.SetActive(false);

        if (count == 0)
        {
            count = 1;
            HomePanel.SetActive(true);
        }
        else
        {
            HomePanel.SetActive(false);
            SoundManager.instance.SoundPlay(SoundName.Zombie_Live);
            GameStart();
        }

        SetMusicToggle();
        SetSoundToggle();
    }

    private void Start()
    {
        Time.timeScale = 1;
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            quick_count++;

            if (quick_count == 1)
            {
                StartCoroutine(reset());
            }

            if (quick_count >= 2)
            {
                Application.Quit();
            }
        }
    }

    public IEnumerator reset()
    {
        yield return new WaitForSeconds(0.6f);
        quick_count = 0;
        count = 0;
        SceneLoad();
    }



    public void LevlMainBtnClk(int btnNo)
    {
        SubPanel.SetActive(true);
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);

        for (int i = 0; i < SubPanel.transform.childCount-1; i++)
        {
            SubPanel.transform.GetChild(i).gameObject.SetActive(false);
        }

        switch (btnNo)
        {
            case 0:
                SubPanel.transform.GetChild(0).gameObject.SetActive(true);
                PlayerPrefs.SetInt("PlayerType", 0);
                break;
            case 1:
                SubPanel.transform.GetChild(1).gameObject.SetActive(true);
                PlayerPrefs.SetInt("PlayerType", 2);
                break;
            case 2:
                SubPanel.transform.GetChild(2).gameObject.SetActive(true);
                PlayerPrefs.SetInt("PlayerType", 1);
                break;
        }

    }

    public void UpdateScoreText(int IncScroe)
    {
        GameConfige.Score += IncScroe;
        CompletScoreText.text ="Score : "+ GameConfige.Score.ToString();
        GameOverScoreText.text = "Score : " + GameConfige.Score.ToString();
    }
    
    public void ClickOnPlayBtn()
    {
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
        HomePanel.SetActive(false);
        StartPanel.SetActive(true);
    }

    public void GameStart()
    {
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
        StartPanel.SetActive(false);
        PlayingPanel.SetActive(true);
        GameManager.instance.GameStart();
    }

    public void GameOver()
    {
        SoundManager.instance.SoundPlay(SoundName.GameOver);
        PlayingPanel.SetActive(false);
        GameOverPanel.SetActive(true);
    }

    public void GameComplete()
    {
        PlayerPrefs.SetInt("UnlockLevelID_" + GameConfige.LevelID, 1);
        PlayingPanel.SetActive(false);
        GameCompletePanel.SetActive(true);     
    }

    public void LevelPanelOpen(bool toggle)
    {
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
        if (toggle)
        {
            LevelStatusCheck();
            LevelPanel.SetActive(true);
            StartPanel.SetActive(false);
        }
        else
        {
            LevelPanel.SetActive(false);
            StartPanel.SetActive(false);
        }
    }

    public void OpenLevel(int levelNo)
    {
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
        if (PlayerPrefs.GetInt("UnlockLevelID_" + levelNo, 0) == 1)
        {
            GameConfige.CurrentLevel = levelNo;
            HomePanel.SetActive(false);
            LevelPanel.SetActive(false);
            PlayingPanel.SetActive(true);
            SceneLoad();
        }
    }

    public void RestartLevel()
    {
        print("LoadScene------>>");
        count = 0;
        Time.timeScale = 1;
        SceneLoad();
    }

    public void SceneLoad()
    {       
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Home_Click()
    {
        count = 0;
        SceneLoad();
    }

    public void UpdateLevelProgress(float _currentValue, float _totallenght)
    {
        levelProgressImage.fillAmount = _currentValue / _totallenght;
    }


    #region Settings

    public void SettingPanelToggle(bool open)
    {
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);

        if (open)
        {

            SettingPanel.SetActive(true);
            //HomePanel.SetActive(false);
        }
        else
        {
            SettingPanel.SetActive(false);
            //HomePanel.SetActive(false);
        }

    }

    public void SetMusicToggle()
    {
        if (GameConfige.Music == 0)
        {
            MusicToggle.isOn = true;
            MusicAudiosource.volume = 0;
        }
        else
        {
            MusicToggle.isOn = false;
            MusicAudiosource.volume = 1;
        }
    }

    public void SetMusicToogle(Toggle toggle)
    {
        if (toggle.isOn)
        {
            GameConfige.Music =0;
            MusicAudiosource.volume = 0;
            if (SettingPanel.activeSelf)
            {
                SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
            }

        }
        else
        {
            GameConfige.Music = 1;
            MusicAudiosource.volume = 1;
            if (SettingPanel.activeSelf)
            {
                SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
            }
        }
    }


    public void SetSoundToggle()
    {
        if (GameConfige.Sound == 0)
        {
            SoundToggle.isOn = true;
            SoundAudiosource.volume = 0;
        }
        else
        {
            SoundToggle.isOn = false;
            SoundAudiosource.volume = 1;
        }
    }

    public void SetSoundToogle(Toggle toggle)
    {
        if (toggle.isOn)
        {
            GameConfige.Sound = 0;
            SoundAudiosource.volume = 0;
        }
        else
        {
            GameConfige.Sound = 1;
            SoundAudiosource.volume = 1;
            if (SettingPanel.activeSelf)
            {
                SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
            }
        }
    }
    #endregion


    public void LevelStatusCheck()
    {
        for (int i = 0; i < Levels.Count; i++)
        {
            if (PlayerPrefs.GetInt("UnlockLevelID_" + i, 0) == 1)
            {
                Levels[i].GetComponent<LevelBtn>().Unlocked();
            }
            else
            {
                Levels[i].GetComponent<LevelBtn>().locked();
            }
        }
    }


    public void PauseToggele(bool toggle)
    {
        if(toggle)
        {
            Time.timeScale = 0;
            PausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
            PausePanel.SetActive(false);
        }
        SoundManager.instance.SoundPlay(SoundName.ButtonCllick);
    }
}
