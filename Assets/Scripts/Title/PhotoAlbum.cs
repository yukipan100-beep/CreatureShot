using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Contentにアタッチ
/// </summary>
public class PhotoAlbum : MonoBehaviour
{
    [SerializeField] GameObject albumPhotoImagePrefab;

    Image[] albumImages;

    PhotoManager photoManager;

    void Start()
    {
        photoManager = PhotoManager.photoInstance;

        //ゲームシーンで撮ったSprite画像をリストに代入
        List<Sprite> photos = photoManager.ReadTexture();

        if (photos == null)
        {
            Debug.Log("アルバムの画像がまだ何もないです");
            return;
        }

        for (int i = 0; i < photos.Count; i++)
        {
            //100枚以上は生成しない
            if (i >= 100) break;

            GameObject photoImage = Instantiate(albumPhotoImagePrefab, transform.position, Quaternion.identity, transform);

            Image albumImage = photoImage.GetComponent<Image>();

            albumImage.sprite = photos[i];
        }
    }
}
