using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SoundManager : MonoBehaviour
{ public static SoundManager instance;
//电子邮件puhalskijsemen@gmail.com
//源码网站 开vpn全局模式打开 http://web3incubators.com/
//电报https://t.me/gamecode999
//网页客服 http://web3incubators.com/kefu.html
    public AudioSource clickSound;
    public AudioSource RingFalling;
    public AudioSource winningSound;
    public AudioSource poleCompletedSound;
    [SerializeField] private bool isSoundOn = true;
    public bool isVibrationOn = true;
    public Text CanvaslevelNumberText;
    public GameObject ButtonsPanel;
    public GameObject settingPanel;

    public Toggle soundButton;
    public Sprite soundOnSprite;
    public GameObject soundOnToggleImage; // Reference to the Image component of the sound toggle

    public Toggle vibrationButton;
    public Sprite vibrationOnSprite;
    public GameObject vibrationOnToggleImage; // Reference to the Image component of the vibration toggle

    public Text ReverseCount;
    public Text NewPoleCount;

    public Button ReverseButton;
    public bool ReverseActive;

    public Button newPoleButton;
   // public GameObject crushUiPanel;
    //public Sprite soundOffSprite;
    public AudioClip UpwardClickSound;
    public AudioClip DownwardClickSound;
    public AudioClip NewPoleSound;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
           
            isVibrationOn = PlayerPrefs.GetInt("IsVibrationOn", 1) == 1 ? true : false;
            isSoundOn = PlayerPrefs.GetInt("isSoundOn", 1) == 1 ? true : false;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        // soundOnSprite = soundButton.GetComponent<Image>().sprite;
        // vibrationOnSprite = vibrationButton.GetComponent<Image>().sprite;
        UpdateSoundButton();
        UpdateButtonState();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ToggleSound()
    {
        isSoundOn = !isSoundOn;
        AudioListener.pause = !isSoundOn;
        PlayerPrefs.SetInt("isSoundOn", isVibrationOn ? 1 : 0);
        PlayerPrefs.Save();// Mute or unmute all audio
        UpdateSoundButton();
        Debug.Log("Sound toggled: " + isSoundOn);


    }
    private void UpdateSoundButton()
    {
        // soundButton.GetComponent<Toggle>().isOn = isSoundOn;
        if (isSoundOn)
        {
            // Sound is on, set soundOnSprite and full alpha
            // soundButton.image.sprite = soundOnSprite;
            // ChangeButtonColor(soundButton.image, Color.white, 1f); // Full opacity and white color
            
            // Change child images as well
            // foreach (Image childImage in soundButton.GetComponentsInChildren<Image>())
            // {
            //     ChangeButtonColor(childImage, Color.white, 1f);
            // }
            soundOnToggleImage.active = true;
        }
        else
        {
            // Sound is off, set soundOffSprite, lower alpha, and change color to gray
            // soundButton.image.sprite = soundOnSprite;
            // ChangeButtonColor(soundButton.image, Color.gray, 0.5f); // Half opacity and gray color

            // // Change child images as well
            // foreach (Image childImage in soundButton.GetComponentsInChildren<Image>())
            // {
            //     ChangeButtonColor(childImage, Color.gray, 0.9f);
            // }
            soundOnToggleImage.active = false;
        }
    }

    

    public void ToggleVibration()
    {
        isVibrationOn = !isVibrationOn;
        PlayerPrefs.SetInt("IsVibrationOn", isVibrationOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateButtonState();
        Debug.Log("Vibration toggled: " + isVibrationOn);

    }
    private void UpdateButtonState()
    {
        // vibrationButton.GetComponent<Toggle>().isOn = isVibrationOn;
        if (isVibrationOn)
        {
            // Vibration is on, set vibrationOnSprite
            // vibrationButton.image.sprite = vibrationOnSprite;
            // ChangeButtonColor(vibrationButton.image, Color.white, 1f);
            // ChangeButtonColor(vibrationButton.transform.GetChild(0).GetComponent<Image>(), Color.white, 1f);
            vibrationOnToggleImage.active = true;
        }
        else
        {
            // Vibration is off, set vibrationOffSprite
            // vibrationButton.image.sprite = vibrationOnSprite;
            // ChangeButtonColor(vibrationButton.image, Color.gray, 0.85f);
            // ChangeButtonColor(vibrationButton.transform.GetChild(0).GetComponent<Image>(), Color.gray, 0.9f);
            vibrationOnToggleImage.active = false;
        }

       
       
    }
    private void ChangeButtonColor(Image image, Color color, float alpha)
    {
        Color newColor = color;
        newColor.a = alpha; // Set alpha value
        image.color = newColor;
    }


    public void SetingButton()
    {
        Time.timeScale = 0f;
        settingPanel.SetActive(true);
        ButtonsPanel.SetActive(false);
        Vibration.Vibrate(30);
    }
    public void Closebutton()
    {
        Time.timeScale = 1f;
        settingPanel.SetActive(false);
        ButtonsPanel.SetActive(true);
        Vibration.Vibrate(30);
    }

    public void UpdateReverseButton()
    {
        if(ReverseActive)
        {
            ChangeButtonColor(ReverseButton.image, Color.white, 1f);
            ChangeButtonColor(ReverseButton.transform.GetChild(0).GetComponent<Image>(), Color.white, .9f);
        }
        else
        {
            ChangeButtonColor(ReverseButton.image, Color.gray, 1f);
            ChangeButtonColor(ReverseButton.transform.GetChild(0).GetComponent<Image>(), Color.gray, .9f);
        }
    }


    
}
