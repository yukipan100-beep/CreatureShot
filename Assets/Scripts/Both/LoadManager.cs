using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadManager : MonoBehaviour
{
    public static LoadManager loadInstance;

    [SerializeField] TitleUIManager titleUIManager;

    [SerializeField] CanvasGroup MainPanel;

    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration;

    bool hasStartClick = false;
    string sceneName;

    private void Awake()
    {
        loadInstance = this;
    }
    void Start()
    {
        FadeIn();
        sceneName = SceneManager.GetActiveScene().name;

        SettingPanelVisible(true, 1);
    }


    public void FadeOutSceneChange(string sceneName)
    {
        fadeImage.DOKill();

        fadeImage.DOFade(1, fadeDuration).SetEase(Ease.InOutSine).SetLink(fadeImage.gameObject)
            .OnComplete(() =>
            {
                LoadScene(sceneName);
            });
    }

    void LoadScene(string sceneName)
    {
        //シーン遷移後のフェードが機能しなかったので非同期でシーンをロードするように変更w
        SceneManager.LoadSceneAsync(sceneName);
    }

    void FadeIn()
    {
        fadeImage.enabled = true;

        fadeImage.DOKill();

        fadeImage.DOFade(0, fadeDuration)
       .SetEase(Ease.InOutSine)
       .SetLink(fadeImage.gameObject);
    }

    public void FadeIn_Out() //Titleでマウスクリック時
    {
        if (hasStartClick) return;
        hasStartClick = true;

        fadeImage.DOFade(1, fadeDuration).SetEase(Ease.InOutSine).SetLink(fadeImage.gameObject)
            .OnComplete(() =>
            {
                if (titleUIManager != null)
                {
                    titleUIManager.StageSelectVisible(true, 1);
                    SettingPanelVisible(false, 0);
                }

                FadeIn();
            });
    }

    public void SettingPanelVisible(bool visible, float value) //ステージ選択画面
    {
        if (MainPanel == null) return;
       
        MainPanel.alpha = value;
        MainPanel.interactable = visible;
        MainPanel.blocksRaycasts = visible;
    }
}
