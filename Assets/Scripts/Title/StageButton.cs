using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StageButton : MonoBehaviour, IPointerClickHandler,IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] TitleUIManager titleUIManager;

    [SerializeField] string sceneName;

    [SerializeField] Sprite stageSprite; 

    [Header("ボタンクリック時のアニメーション")]
    [SerializeField] float scaleMultiplier;
    [SerializeField] float punchDuration;
    [SerializeField] int vibrato;
    [SerializeField] float elasticity;

    [Header("ホバー時のアニメーション")]
    [SerializeField] Image arrowImage;
    [SerializeField] float endPos = 95;
    [SerializeField] float moveDuration;

    [Header("ルール説明")]
    [SerializeField] Text rulesText;
    [SerializeField] string rules;

    Tween buttonTween;
    RectTransform rect;
    LoadManager loadManager;
    bool hasClick = false;

    AudioManager audioManager;

    void Start()
    {
        audioManager = AudioManager.audioInstance;
        loadManager = LoadManager.loadInstance;

        rect = GetComponent<RectTransform>();

        arrowImage.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (hasClick) return;
        if (string.IsNullOrEmpty(sceneName)) return;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        audioManager.PlaySE(SeType.Button);
    
        hasClick = true;

        loadManager.FadeOutSceneChange(sceneName);

        buttonTween?.Kill();

        transform.localScale = Vector3.one;

        buttonTween = transform.DOPunchScale(Vector3.one * scaleMultiplier, punchDuration, vibrato, elasticity)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        arrowImage.enabled = true;

        if (stageSprite != null)
        {
            titleUIManager.ShowStageImage(stageSprite);
        }

        rect.DOAnchorPosX(endPos, moveDuration).SetEase(Ease.OutCirc).SetLink(gameObject);

<<<<<<< HEAD
        if (rulesText != null) rulesText.text = rules;
=======
        if(rulesText != null) rulesText.text = rules;
>>>>>>> b7f43a9 (繧ｳ繝ｼ繝峨�ｮ菫ｮ豁｣)
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        arrowImage.enabled = false;

        rect.DOAnchorPosX(0, moveDuration).SetEase(Ease.OutCirc).SetLink(gameObject);
    }
}
