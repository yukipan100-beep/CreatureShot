using UnityEngine;
using UnityEngine.UI;

public class UIController_Overlay : MonoBehaviour
{
    //動物PrefabのCheckImageにアタッチしている

    [SerializeField] Transform parentPos;
    [SerializeField] Vector2 offset;

    Image checkImage;
    Camera mainCamera;
    RectTransform checkRect;

    bool hasShot = false; //撮影したか
    bool isCapturing = false;

    PhotoCamera photoCamera;

    private void Start()
    {
        photoCamera = FindFirstObjectByType<PhotoCamera>();
        checkImage = GetComponent<Image>();
        checkRect = GetComponent<RectTransform>();

        mainCamera = Camera.main;

        checkImage.enabled = false;
    }

    void Update()
    {
        //まだ撮られていないなら処理をスキップ
        if (!hasShot) return;
        //キャプチャ時の一瞬処置を止める
        if (isCapturing) return;


        //親オブジェクトをワールド座標からスクリーン座標に変換
        Vector3 parentScreenPos = mainCamera.WorldToScreenPoint(parentPos.position + (Vector3)offset);

        //画像の位置をスクリーン座標に変換した親の位置に合わせる
        checkRect.position = parentScreenPos;

        //動物がカメラの画面内にいる場合だけチェック画像を表示
        checkImage.enabled = IsVisible() && VisibleDistance();

    }


    bool IsVisible()　//キャラが画面内にいるか判定
    {
        //カメラから見たviewport座標を取得
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(parentPos.position);

        //カメラ範囲内かチェック
        return viewportPos.z > 0 &&
               viewportPos.x >= 0 &&
               viewportPos.y >= 0 &&
               viewportPos.x <= 1 &&
               viewportPos.y <= 1;
    }


    bool VisibleDistance() //画像を表示する距離判定
    {
        float distance = Vector3.Distance(mainCamera.transform.position, parentPos.position);

        return distance < photoCamera.MaxPhotoDistance;
    }

    public void CheckVisible() //撮られたときにチェック画像を表示
    {
        hasShot = true;
        checkImage.enabled = true;
    }

    public void Visible(bool visible, bool isCapture) //キャプチャ時に一時的に表示、非表示を切り替える
    {
        checkImage.enabled = visible;
        isCapturing = isCapture;
    }

    public bool IsCheckVisible() //すでにキャプチャされたか判定を返す
    {
        return checkImage.enabled;
    }
}
