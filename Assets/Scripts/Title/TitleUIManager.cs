using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class TitleUIManager : MonoBehaviour
{
    [Header("スタート画面")]
    [SerializeField] Button startButton;

    [Header("アルバム画面")]
    [SerializeField] Button photoAlbumOpenButton;
    [SerializeField] Button photoAlbumCloseButton;
    [SerializeField] GameObject photoAlbumCanvas;

    [Header("設定画面")]
    [SerializeField] Button settingOpenButton;
    [SerializeField] Button settingCloseButton;
    [SerializeField] Volume blurBolume;
    [SerializeField] GameObject SettingPanel;
    [SerializeField] float settingCanvasMoveDuration;


    [Header("ステージ選択画面")]
    [SerializeField] Image stageImage;
    [SerializeField] CanvasGroup stageSelectGroup;


    LoadManager loadManager;
    private void Awake()
    {
        startButton.onClick.AddListener(() =>
        {
            AudioManager.audioInstance.PlaySE(SeType.Button);
            startButton.enabled = false;
            photoAlbumOpenButton.enabled = false;
            loadManager.FadeIn_Out();
        });

        photoAlbumOpenButton.onClick.AddListener(() =>
        {
            AudioManager.audioInstance.PlaySE(SeType.Button);
            PhotoAlbumVisible(true);
            photoAlbumOpenButton.enabled = false;

        });

        photoAlbumCloseButton.onClick.AddListener(() =>
        {
            AudioManager.audioInstance.PlaySE(SeType.Button);
            PhotoAlbumVisible(false);
            photoAlbumOpenButton.enabled = true;
        });

       settingOpenButton.onClick.AddListener(() =>
       {
           AudioManager.audioInstance.PlaySE(SeType.Button);
           OpenSettingCanvas();
       });

        settingCloseButton.onClick.AddListener(() =>
        {
            AudioManager.audioInstance.PlaySE(SeType.Button);
            CloseSettingCanvas();
        });
    }

    void Start()
    {
        loadManager = LoadManager.loadInstance;

        photoAlbumCanvas.SetActive(false);
        blurBolume.enabled = false;

        //ステージ選択キャンバス非表示
        StageSelectVisible(false, 0);

        SettingPanel.transform.localScale = new Vector3(0, 1, 1);
    }


    public void StageSelectVisible(bool visible, float value) //ステージ選択画面
    {
        stageSelectGroup.alpha = value;
        stageSelectGroup.interactable = visible;
        stageSelectGroup.blocksRaycasts = visible;
    }

    public void ShowStageImage(Sprite stageSprite) //ボタン選択時にステージ画像を切り替える
    {
        stageImage.sprite = stageSprite;
    }

    void OpenSettingCanvas() //設定画面を開く
    {
        //ぼかしエフェクトを有効化
        blurBolume.enabled = true;
        SettingPanel.transform.DOScaleX(1, settingCanvasMoveDuration).SetEase(Ease.OutBack);

        //ステージ選択キャンバスの判定を無効化
        StageSelectVisible(false, 1);
    }

    void CloseSettingCanvas() //設定画面を閉じる
    {
        //Debug.Log("設定画面閉じる");

        //ぼかしエフェクトを無効化
        blurBolume.enabled = false;
        SettingPanel.transform.DOScaleX(0, settingCanvasMoveDuration).SetEase(Ease.InBack);

        //ステージ選択キャンバスの判定を有効化
        StageSelectVisible(true, 1);
    }


    void PhotoAlbumVisible(bool visible) //アルバムパネルの表示切り替え
    {
        photoAlbumCanvas.SetActive(visible);
    }
}