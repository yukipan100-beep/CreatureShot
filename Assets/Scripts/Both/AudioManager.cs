using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[Serializable]
public class SEData
{
    public SeType seType;
    public AudioClip seClip;
}

public enum SeType
{
    Button,
    //CameraShutter,
    NiceShot,
    BestShot,
    Goal,
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager audioInstance;

    [SerializeField] AudioMixer mixer;

    [SerializeField] SEData[] seDatas;

    [Header("BGM")]
    [SerializeField] Slider bgmSlider;
    [SerializeField] Text bgmVolumeText;

    [Header("SE")]
    [SerializeField] Slider seSlider;
    [SerializeField] Text seVolumeText;

    [SerializeField] AudioSource seSource;

    [Header("サウンド画像設定")]
    [SerializeField] Button bgmFrameButton;
    [SerializeField] Button seFrameButton;
    [SerializeField] Image bgmImage;
    [SerializeField] Image seImage;

    [Header("初期設定音量")]
    [SerializeField] float defaultBGMVolume;
    [SerializeField] float defaultSEVolume;

    [Header("サウンド画像とミュート画像  0: ON | 1: OFF")]
    [SerializeField] Sprite[] soundSprite;

    bool isBGMMute = false;
    bool isSEMute = false;

    float bgmVolume;
    float seVolume;

    Dictionary<SeType, AudioClip> seDictionary;

    private void Awake()
    {
        if(bgmFrameButton == null) return;
        if(seFrameButton == null) return;

        if(audioInstance == null)
        {
            audioInstance = this;
        }
        else
        {
            Destroy(audioInstance);
        }

            seDictionary = new Dictionary<SeType, AudioClip>();

        bgmFrameButton.onClick.AddListener(() => { ChangeBGMImage(); });
        seFrameButton.onClick.AddListener(() => { ChangeSEImage(); });
    }

    void Start()
    {
        if (bgmSlider == null) return;
        if(seSlider == null) return;

        //保存されている音量を取得
        bgmVolume = PlayerPrefs.GetFloat("BGM", defaultBGMVolume);
        seVolume = PlayerPrefs.GetFloat("SE", defaultSEVolume);

        //音量の数値を更新
        bgmSlider.value = bgmVolume;
        seSlider.value = seVolume;

        //Sliderの値をAudioMixerに反映
        ApplyVolume(bgmVolume, "BGM");
        ApplyVolume(seVolume, "SE");

        UpdateText(bgmVolumeText, bgmSlider);
        UpdateText(seVolumeText, seSlider);

        //初期音量設定画像
        bgmImage.sprite = soundSprite[0];
        seImage.sprite = soundSprite[0];

        //Sliderの値が変更された時に呼ばれるイベントを登録
        bgmSlider.onValueChanged.AddListener((value) =>
        {
            SetBGMVolume(value);

            if(!isBGMMute)
            {
                bgmImage.sprite = soundSprite[0];
            }
        });

        seSlider.onValueChanged.AddListener((value) =>
        {
            SetSEVolume(value);

            if(!isSEMute)
            {
                seImage.sprite = soundSprite[0];
            }
        });

        foreach (SEData data in seDatas)
        {
            seDictionary.Add(data.seType, data.seClip);
        }
    }


    public void SetBGMVolume(float bgmValue)
    {
        bgmVolume = bgmValue;

        UpdateText(bgmVolumeText, bgmSlider);

        ApplyVolume(bgmValue, "BGM");

        VolumeSave("BGM", bgmValue);
    }

    public void SetSEVolume(float seValue)
    {
        seVolume = seValue;

        UpdateText(seVolumeText, seSlider);

        ApplyVolume(seValue, "SE");

        VolumeSave("SE", seValue);
    }

    void ApplyVolume(float value, string soundType) //音量の適用
    {
        float volume = Mathf.Clamp(value, 0.0001f, 1f);
        mixer.SetFloat(soundType, Mathf.Log10(volume) * 20);
    }

    public void PlaySE(SeType seType) //SEの再生
    {
        if (!seDictionary.TryGetValue(seType, out AudioClip clip))
        {
            Debug.LogWarning("SEが見つかりませんでした");
            return;
        }

        seSource.PlayOneShot(clip);
    }

    public void HandleUpSE(AudioClip clip) //SEの再生(ボタンを離した時)
    {
        seSource.PlayOneShot(clip);
    }

    void VolumeSave(string soundType, float value) //音量の保存
    {
        PlayerPrefs.SetFloat(soundType, value);
        PlayerPrefs.Save();
    }

    void ChangeBGMImage() //BGMサウンド画像の切り替え
    {
        isBGMMute = !isBGMMute;

        if (isBGMMute)
        {
            //ミュート
            bgmImage.sprite = soundSprite[1];
            mixer.SetFloat("BGM", -80f);

            bgmSlider.SetValueWithoutNotify(0f);
            bgmVolumeText.text = "0";
        }
        else
        {
            //ミュート解除
            bgmImage.sprite = soundSprite[0];

            // 保存していた音量に戻す(onValueChangedは発火させない)
            bgmSlider.SetValueWithoutNotify(bgmVolume);
            UpdateText(bgmVolumeText, bgmSlider);

            ApplyVolume(bgmSlider.value, "BGM");
        }

        UpdateText(bgmVolumeText, bgmSlider);
    }

    void ChangeSEImage() //SEサウンド画像の切り替え
    {
        isSEMute = !isSEMute;

        if (isSEMute)
        {
            //ミュート
            seImage.sprite = soundSprite[1];
            mixer.SetFloat("SE", -80f);

            seSlider.SetValueWithoutNotify(0f);
            seVolumeText.text = "0";
        }
        else
        {
            //ミュート解除
            seImage.sprite = soundSprite[0];

            // 保存していた音量に戻す(onValueChangedは発火させない)
            seSlider.SetValueWithoutNotify(seVolume);
            UpdateText(seVolumeText, seSlider);

            ApplyVolume(seSlider.value, "SE");
        }

        UpdateText(seVolumeText, seSlider);
    }

    void UpdateText(Text text, Slider slider) //音量の数値を更新
    {
        text.text = (slider.value * 100).ToString("F0");
    }
}
