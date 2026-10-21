using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public enum ShootResult
{ 
    Nice,
    Best,
}

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager uiInstance;

    [SerializeField] PhotoCamera photoCamera;

    [Header("スコアアニメーション")]
    [SerializeField] Text scoreText;
    [SerializeField] float s_punchMultiplayer;
    [SerializeField] float s_punchDuration;
    [SerializeField] int s_vibrato;
    [SerializeField] float s_elasticity;

    [Header("加算スコアアニメーション")]
    [SerializeField] Text addScoreText;
    [SerializeField] float addScoreDuration;
    [SerializeField] Vector2Int addScoreStartPosY = new Vector2Int(360, -60);
    [SerializeField] Vector2Int addScoreEndPosY = new Vector2Int(360, 55);
    RectTransform addScoreRect;

    [Header("撮った画像の表示アニメーション")]
    [SerializeField] Image shotImage;
    [SerializeField] float showImageDuration;
    [SerializeField] float showInterval;

    [Header("評価テキストアニメーション")]
    [SerializeField] Text shotResultText;
    [SerializeField] float r_Duration;
    [SerializeField] float r_Interval;
    [SerializeField] Color niceShotColor;
    [SerializeField] Color bestShotColor;

    [Header("ゲーム終了アニメーション")]
    [SerializeField] Text finishText;
    [SerializeField] float finishDuration;

    [SerializeField] CanvasGroup resultCanvasGroup;
    [SerializeField] float y_ScaleDuration;

    [SerializeField] float finishDisplayDuration;

    [Header("シャッター時アニメーション")]
    [SerializeField] Text shotNumText;
    [SerializeField] Text niceShotNumText;
    [SerializeField] Text bestShotNumText;
    [SerializeField] float textDuration;

    [Header("リザルト")]
    [SerializeField] Text playerScoreText;
    [SerializeField] Text totalScoreText;
    [SerializeField] Button titleButton;
    [SerializeField] Outline outLine;

    //進行度の画像
    [SerializeField] Image progressFillImage;

    int score;
    RectTransform showImageRect;
    Vector2Int showStartPos = new Vector2Int(600, 130);

    Sequence addScoreSeqence;
    Sequence shotSeqence;
    Sequence shotTextSeq;
    Sequence finishSeq;

    private void Awake()
    {
        if (uiInstance == null)
        {
            uiInstance = this;
        }

        showImageRect = shotImage.GetComponent<RectTransform>();
        addScoreRect = addScoreText.GetComponent<RectTransform>();
    }

    void Start()
    {
        //イベント登録
        photoCamera.gameFinish += GameFinish;

        scoreText.text = "0";
        playerScoreText.text = "0";

        progressFillImage.fillAmount = 0;

        finishText.transform.localScale = Vector3.zero;

        resultCanvasGroup.transform.localScale = new Vector3(1, 0, 1);

        shotImage.DOFade(0, 0);

        shotResultText.gameObject.SetActive(false);

        showImageRect.anchoredPosition = showStartPos;
        addScoreRect.anchoredPosition = addScoreStartPosY;

        addScoreText.enabled = false;
        outLine.enabled = false;

        //シーン上にあるすべてのCharacterコンポーネントを取得
        Character[] characters = FindObjectsByType<Character>(FindObjectsSortMode.None);

        int allScorePoint = 0;

        foreach (Character character in characters)
        {
            allScorePoint += character.CenterScore;
        }

        //初めに総合スコアを代入しておく
        totalScoreText.text = allScorePoint.ToString();
        Debug.Log("トータルのスコア" + totalScoreText.text);
    }

    private void Update()
    {
        UpdateProgressImage();
        UpdateShotNum();
    }

    private void OnDestroy()
    {
        //イベント解除
        photoCamera.gameFinish -= GameFinish;
    }

    public void UpdateScore(int addScore)
    {
        //0点なら処理をスキップ
        if (addScore <= 0) return;

        ScoreAnimation();
        AddScoreAnimation(addScore);

        this.score += addScore;
        scoreText.text = score.ToString();
    }

    void ScoreAnimation() //スコアアニメーション
    {
        scoreText.transform.DOKill();

        scoreText.transform.localScale = Vector3.one;
        scoreText.transform.DOPunchScale(Vector3.one * s_punchMultiplayer, s_punchDuration, s_vibrato, s_elasticity).SetEase(Ease.OutQuad);
    }

    void AddScoreAnimation(int addScore) //加算スコアアニメーション
    {
        addScoreSeqence?.Kill();

        addScoreText.text = "+" + addScore.ToString();
        addScoreText.enabled = true;

        Color color = addScoreText.color;
        color.a = 1f;
        addScoreText.color = color;

        addScoreRect.DOKill();

        addScoreRect.anchoredPosition = addScoreStartPosY;

        addScoreSeqence = DOTween.Sequence();
        addScoreSeqence.Append(addScoreRect.DOAnchorPos(addScoreEndPosY, addScoreDuration).SetEase(Ease.OutCubic).SetLink(addScoreRect.gameObject));
        addScoreSeqence.Join(addScoreText.DOFade(0, addScoreDuration).SetEase(Ease.OutCubic).SetLink(addScoreText.gameObject));
        addScoreSeqence.OnComplete(() =>{addScoreText.enabled = false;});
    }

    void UpdateShotNum() //シャッターを押した回数をUIに反映
    {
        shotNumText.text = photoCamera.ShotNum.ToString();
    }

    public void ShotTextAnimation(ShootResult result)
    {
        shotTextSeq?.Kill();

        shotResultText.gameObject.SetActive(true);

        switch (result)
        {
            case ShootResult.Nice:
                shotResultText.text = "＼ NICE SHOT! ／";
                shotResultText.color = niceShotColor;
                break;
                
            case ShootResult.Best:
                shotResultText.text = "＼ Best SHOT! ／";
                shotResultText.color = bestShotColor;
                break;
        }

        //初期状態に戻す
        shotResultText.transform.localScale = Vector3.zero;
        Color alph = shotResultText.color;
        alph.a = 1;
        shotResultText.color = alph;

        shotTextSeq = DOTween.Sequence();

        shotTextSeq.Append(shotResultText.transform.DOScale(Vector3.one, r_Duration).SetEase(Ease.OutBack));
        shotTextSeq.AppendInterval(r_Interval);
        shotTextSeq.Append(shotResultText.DOFade(0, r_Duration));
        shotTextSeq.OnComplete(() => { shotResultText.gameObject.SetActive(false);});
    }

    public void ShowShotImage(Sprite sprite) 
    {
        Vector2Int showPos = new Vector2Int(230, 130);
        Vector2Int endPos = new Vector2Int(-220, 130);

        shotSeqence?.Kill();

        //初期状態に戻す
        showImageRect.anchoredPosition = showStartPos;
        shotImage.color = new Color(1, 1, 1, 0);
       
        shotImage.sprite = sprite; //撮った写真をImage.Spriteに反映

        shotSeqence = DOTween.Sequence();

        //アニメーション
        shotSeqence.Append(showImageRect.DOAnchorPos(showPos, showImageDuration).SetEase(Ease.OutQuint));
        shotSeqence.Join(shotImage.DOFade(1, showImageDuration).SetEase(Ease.OutQuint));
        shotSeqence.AppendInterval(showInterval);
        shotSeqence.Append(showImageRect.DOAnchorPos(endPos, showImageDuration).SetEase(Ease.OutQuint));
        shotSeqence.Join(shotImage.DOFade(0, showImageDuration).SetEase(Ease.OutQuint));
    }

    void UpdateProgressImage()
    {
        float progressRate = Mathf.InverseLerp(0, photoCamera.EndDistance, photoCamera.CurrentDistance);
        progressFillImage.fillAmount = progressRate;
    }


    void  GameFinish(int niceNum, int bestNumint)
    {
        Debug.Log("ゲーム終了");
        FinishAnimation(photoCamera.NiceShotNum, photoCamera.BestShotNum);
    }

    void FinishAnimation(int niceNum, int bestNum)
    {
        finishText.enabled = true;

        finishSeq?.Kill();

        finishSeq = DOTween.Sequence();

        //finishテキスト表示
        finishSeq.Append(finishText.transform.DOScale(1, finishDuration).SetEase(Ease.OutBounce).SetLink(finishText.gameObject));

        // FINISH表示後の待ち時間
        finishSeq.AppendInterval(finishDisplayDuration);

        //finishテキスト非表示
        finishSeq.AppendCallback(() => { finishText.enabled = false; });

        //canvasgroup表示&shot数
        finishSeq.Append(resultCanvasGroup.transform.DOScaleY(1, y_ScaleDuration).SetEase(Ease.OutCubic));
        finishSeq.Append(niceShotNumText.DOCounter(0, niceNum, textDuration, true));
        finishSeq.Append(bestShotNumText.DOCounter(0, bestNum, textDuration, true));
        finishSeq.Append(playerScoreText.DOCounter(0, score, textDuration, true));
    }

    public void ClickTitleButton() //タイトルボタンにアタッチ
    {
        titleButton.interactable = false;
        LoadManager.loadInstance.FadeOutSceneChange("TitleScene");
    }

    public void TitleButtonOutLineVisible(bool isvisible)
    {
        outLine.enabled = isvisible;
    }
}
