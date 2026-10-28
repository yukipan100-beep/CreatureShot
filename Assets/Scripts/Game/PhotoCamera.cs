using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PhotoCamera : MonoBehaviour
{
    [SerializeField] float dollySpeed;

    [SerializeField] Camera mainCamera;
    [SerializeField] CinemachineCamera cinemachineCamera;
    [SerializeField] CinemachineSplineDolly splineDolly;

    [SerializeField] RectTransform frameRect; //撮影範囲

    [Header("ゲーム開始(カメラが動く)までの遅延時間"),Range(0,3)]
    [SerializeField] float startDelay = 2;

    [Header("Ray設定")]
    [SerializeField] float defaultRayDistance = 12;
    [SerializeField] float maxRayDistance;
    float currentRayDistance;

    [SerializeField] LayerMask hitLayer;
    [SerializeField] LayerMask obstacleLayer;
    [SerializeField] Image frameImage;

    [Header("ズームイン・アウト")]
    [SerializeField] Slider ZoomSlider;
    [SerializeField] Image zoomInFrameImage;
    [SerializeField] float maxFrameFade = 0.8f;
    [SerializeField] float zoomInFOV = 40;
    [SerializeField] float zoomOutFOV = 70;
    [SerializeField] float zoomSpeed;

    [Header("キャプチャ設定")]
    [SerializeField] int captureWidth = 1000;
    [SerializeField] int captureHeight = 600;

    [Header("撮影可能距離")]
    [SerializeField] float maxPhotoDistance;
    public float MaxPhotoDistance => maxPhotoDistance;

    [SerializeField] GameObject mainCanvas;

    [Header("撮影エフェクト")]
    [SerializeField] Transform shotEffectParent;
    [SerializeField] GameObject shotEffectPrefab;

    [Header("フレームの色")]
    [SerializeField] Color shotColor;
    [SerializeField] Color bestShotColor;

    [Header("シャッターを切るクールタイム")]
    [SerializeField] float shotCoolTime = 0.8f;
    [SerializeField] Image coolTimeImage;
    [SerializeField] Image cantShutterImage; 
    bool canShot = true;

    float currentDistance;
    public float CurrentDistance => currentDistance;

    float endDistance;
    public float EndDistance => endDistance;

    PhotoManager photoManager;
    GameUIManager gameUIManager;
    public event Action<int, int> gameFinish;
    bool isEnd = false;
    bool isStart = false;   

    //何回シャッターを押したか
    int shotNum = 0;
    public int ShotNum => shotNum;

    //NiceShotの数
    int niceShotNum;
    public int NiceShotNum => niceShotNum;

    //BestShotの数
    int bestShotNum;

    public int BestShotNum => bestShotNum;

    Character rayCharacter;
    CinemachineInputAxisController inputController;
    UIController_Overlay uIController_Overlay;
    AudioManager audioManager;

    private void Awake()
    {
        photoManager = FindFirstObjectByType<PhotoManager>();
    }

    async void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        gameUIManager = GameUIManager.uiInstance;

        currentRayDistance = defaultRayDistance;

        inputController = GetComponent<CinemachineInputAxisController>();
        audioManager = AudioManager.audioInstance;

        cantShutterImage.enabled = false;

        coolTimeImage.fillAmount = 0;

        splineDolly.CameraPosition = 0f;

        Color color = zoomInFrameImage.color;
        color.a = 0;
        zoomInFrameImage.color = color;

        await UniTask.Delay(TimeSpan.FromSeconds(startDelay)); 
        isStart = true;
    }

    void Update()
    {
        if(!isStart) return;
        if (isEnd) return;

        CameraTarget();
        ZoomInOut();

        //カメラをSplineに沿って移動
        currentDistance += dollySpeed * Time.deltaTime;
        splineDolly.CameraPosition = currentDistance;

        //現在位置とSplineの終点を取得
        currentDistance = splineDolly.CameraPosition;
        endDistance = splineDolly.Spline.Spline.GetLength(); 

        //Splineの最終地点(ゲーム終了時)
        if (currentDistance >= endDistance)
        {
            GameFinish();
            return;
        }

        if (Input.GetMouseButtonDown(0) && canShot)
        {
            TakePhoto();
        }
    }

    void TakePhoto() //写真を取る
    {
        canShot = false;
        cantShutterImage.enabled = true;

        List<Character> characters = FindPhotoCharacter();

        if (characters.Count == 0)
        {
            Debug.Log("何も映っていません");

            gameUIManager.UpdateScore(0);

            cantShutterImage.enabled = false;

            canShot = true;

            return;
        }

        //クールタイム処理
        CoolTimeAnimation();
        ShotCoolTime().Forget();

        // Rayが当たったCharacterを取得
        Character rayCharacter = null;
        LayerMask combinedLayer = hitLayer | obstacleLayer;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, currentRayDistance, combinedLayer))
        {
            rayCharacter = hit.collider.GetComponentInParent<Character>();
            GameObject parent = hit.collider.gameObject;
        }

        bool isBestShot = false;

        // 写真に写っている動物を1匹ずつ処理
        foreach (Character character in characters)
        {
            int score = character.NormalScore;

            if (rayCharacter == character)
            {
                Debug.Log("中央撮影");

                score = character.CenterScore;
                isBestShot = true;
            }
            else
            {
                Debug.Log("通常撮影");
            }

            int addScore = character.GetBestScore(score);

            gameUIManager.UpdateScore(addScore);
        }

        if (isBestShot)
        {
            if (audioManager != null)
            {
                audioManager.PlaySE(SeType.BestShot);
            }

            Instantiate(shotEffectPrefab, shotEffectParent.position, Quaternion.identity, shotEffectParent);

            //UIController_Overlayを取得
            uIController_Overlay = rayCharacter.GetComponentInChildren<UIController_Overlay>();
            //check画像を表示
            uIController_Overlay.CheckVisible();

            //ベストショット
            gameUIManager.ShotTextAnimation(ShootResult.Best);
            bestShotNum++;
            shotNum++;
        }
        else
        {
            if (audioManager != null)
            {
                audioManager.PlaySE(SeType.NiceShot);
            }

            //ナイスショット
            gameUIManager.ShotTextAnimation(ShootResult.Nice);
            niceShotNum++;
            shotNum++;
        }

        CapturePhoto().Forget();
    }

    void CoolTimeAnimation() //クールタイムアニメーション
    {
        coolTimeImage?.DOKill();

        coolTimeImage.fillAmount = 1;

        coolTimeImage.DOFillAmount(0, shotCoolTime);
    }

    async UniTask ShotCoolTime() //シャッターを切るクールタイム
    {
        await UniTask.Delay(TimeSpan.FromSeconds(shotCoolTime));

        cantShutterImage.enabled = false;
        canShot = true;
    }

    void CameraTarget() //カメラフレームの範囲&中心に動物がいるかどうかを検知する
    {
        frameImage.color = Color.white;

        List<Character> visibleCharacters = FindPhotoCharacter();

        //1体でもフレーム範囲にいたら
        if (visibleCharacters.Count > 0)
        {
            frameImage.color = shotColor;
        }

        //両方のrayermaskを含む
        LayerMask combinedLayer = hitLayer | obstacleLayer;

        //前方に動物がいるかどうかを検知
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, currentRayDistance, combinedLayer))
        {
            //Debug.Log(hit.collider.gameObject.name + "にRayがヒット");

            if (hit.collider.GetComponentInParent<Character>() != null)
            {
                frameImage.color = bestShotColor;
            }
        }
    }

    List<Character> FindPhotoCharacter() //フレーム範囲内に映っているか
    {
        List<Character> charactersInPhoto = new List<Character>();

        //シーンにいるCharacterを全取得
        Character[] characters = FindObjectsByType<Character>(FindObjectsSortMode.None);

        foreach (Character character in characters)
        {
            Vector3 targetPos = GetCharacterCenter(character);

            float distance = Vector3.Distance(mainCamera.transform.position, targetPos);

            //撮影可能距離を超えていたら除外
            if (distance >= maxPhotoDistance) continue;

            //動物の位置を画面上の位置に変換
            Vector3 screenPos = mainCamera.WorldToScreenPoint(targetPos);

            //カメラの後ろにいるオブジェクトを除外
            if (screenPos.z <= 0) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(frameRect, screenPos, null))
            {
                if (IsVisible(targetPos))
                {
                    charactersInPhoto.Add(character);
                }
            }
        }

        return charactersInPhoto;
    }

    Vector3 GetCharacterCenter(Character character) //ターゲットのコライダーの中心点を返す
    {
        if (character.TryGetComponent<Collider>(out var col))
        {
            return col.bounds.center;
        }

        // 子要素にColliderがある場合も対応
        Collider childCol = character.GetComponentInChildren<Collider>();
        if (childCol != null)
        {
            return childCol.bounds.center;
        }

        // Colliderがない場合は足元から少し上の位置を指定
        return character.transform.position + Vector3.up * 2.0f;
    }

    async UniTask CapturePhoto()
    {
        //List<Character> visibleCharacters = FindPhotoCharacter();
        UIController_Overlay[] overlays = FindObjectsByType<UIController_Overlay>(FindObjectsSortMode.None);
        //撮影前のチェック画像の状態を保存
        //List<UIController_Overlay> overlays = new List<UIController_Overlay>();
        List<bool> checkStates = new List<bool>();

        foreach (UIController_Overlay character in overlays)
        {
            UIController_Overlay overlay = character.GetComponentInChildren<UIController_Overlay>();

            if (overlay != null)
            {
                //overlays.Add(overlay);
                checkStates.Add(overlay.IsCheckVisible());

                overlay.Visible(false, true); //チェック画像非表示
            }
        }

        mainCanvas.SetActive(false);

        //UIの変更を反映
        Canvas.ForceUpdateCanvases();

        //1フレーム待機
        await UniTask.WaitForEndOfFrame();

        Texture2D texture = CaptureScreen();

        //アルバム用の保存
        SaveTexture(texture);

        //Check画像を元の状態に戻す
        for (int i = 0; i < overlays.Length; i++)
        {
            overlays[i].Visible(checkStates[i], false);
        }

        mainCanvas.SetActive(true);

        //Texture2DをSpriteに変換
        Sprite sprite = CreateSprite(texture);

        //変換したSpriteをUIに表示する
        gameUIManager.ShowShotImage(sprite);
    }

    Texture2D CaptureScreen() //指定したサイズで切り取ったTexture2Dを取得
    {
        Texture2D texture = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);

        //撮影範囲
        int x = (Screen.width - captureWidth) / 2;
        int y = (Screen.height - captureHeight) / 2;

        Rect rect = new Rect(x, y, captureWidth, captureHeight);

        //rectで指定した範囲のピクセルをTexture2Dにコピーする
        texture.ReadPixels(rect, 0, 0);
        texture.Apply();

        return texture;
    }

    bool IsVisible(Vector3 targetPosition) //カメラからターゲットまでの間に障害物がないか判定
    {
        Vector3 origin = mainCamera.transform.position;
        Vector3 direction = targetPosition - origin;
        float distance = direction.magnitude;

        LayerMask combinedMask = hitLayer | obstacleLayer;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance, combinedMask))
        {
            //最初にrayが当たったオブジェクトがCharacterであれば(障害物がない)
            if (hit.collider.GetComponentInParent<Character>() != null)
            {
                return true;
            }
        }

        return false;
    }

    void SaveTexture(Texture2D texture) //Textrueをpngに変換
    {
        photoManager.SavePhoto(texture);

        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes(Application.dataPath + "/CameraShot.png", bytes);
    }

    Sprite CreateSprite(Texture2D texture) //TexturをSpriteに変換
    {
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }

    void ZoomInOut() //ズームイン・アウト(拡大・縮小)
    {
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            cinemachineCamera.Lens.FieldOfView -= scroll * zoomSpeed;
            cinemachineCamera.Lens.FieldOfView = Mathf.Clamp(cinemachineCamera.Lens.FieldOfView, zoomInFOV, zoomOutFOV);

            //ズーム率を計算
            float zoomRate = Mathf.InverseLerp(zoomOutFOV, zoomInFOV, cinemachineCamera.Lens.FieldOfView);

            //rayの距離を変更
            currentRayDistance = Mathf.Lerp(defaultRayDistance, maxRayDistance, zoomRate);

            //周りを少し暗く
            Color color = zoomInFrameImage.color;
            color.a = Mathf.Lerp(0, maxFrameFade, zoomRate);
            zoomInFrameImage.color = color;

            //SliderのHandleを動かす
            ZoomSlider.value = Mathf.Lerp(0, 1, zoomRate);
        }
    }

    void GameFinish() //カメラがSplineの終点についたら
    {
        Debug.Log("最終地点に到着しました");

        isEnd = true;

        audioManager.PlaySE(SeType.Goal);

        //マウスで視点を動かせないように
        inputController.enabled = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        gameFinish?.Invoke(niceShotNum, bestShotNum);
    }

    private void OnDrawGizmos() //EditorでRayを可視化
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(gameObject.transform.position, transform.forward * currentRayDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(gameObject.transform.position, transform.forward * maxPhotoDistance);
    }
}