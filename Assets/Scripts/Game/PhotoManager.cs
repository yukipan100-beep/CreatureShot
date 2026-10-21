using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class PhotoManager : MonoBehaviour
{
    public static PhotoManager photoInstance;

    [SerializeField] string photoFolderPath = "C:\\Users\\yukip\\AppData\\LocalLow\\DefaultCompany\\photoShot";
    int photoNumber = 0;

    const string saveLocation = "Photos"; //撮った写真の保存場所 

    private void Awake()
    {
        const string key = "PhotoInitialized";

        if (photoInstance == null)
        {
            photoInstance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        //初回起動時ならアルバムの写真をすべて削除（他の人が遊んだとき、自分が撮った写真が残らないように）
        if(!PlayerPrefs.HasKey(key))
        {
            DeletePhoto();

            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
        }
    }

    public void SavePhoto(Texture2D texture) //フォルダーに画像を保存
    {
        string folderPath = Path.Combine(Application.persistentDataPath, saveLocation);

        //フォルダーがなければ作成
        Directory.CreateDirectory(folderPath);

        photoNumber = 0;

        while (File.Exists(Path.Combine(folderPath, $"Photo{photoNumber}.png")))
        {
            photoNumber++;
        }

        string path = Path.Combine(folderPath, $"Photo{photoNumber}.png");

        byte[] bytes = texture.EncodeToPNG();

        File.WriteAllBytes(path, bytes);

        //Debug.Log("写真を保存しました");
        //Debug.Log("保存場所：" + path);
    }

    public List<Sprite> ReadTexture()　//PNG画像をSpriteに変換
    {
        List<Sprite> sprites = new List<Sprite>();

        string folderPath = Path.Combine(Application.persistentDataPath, saveLocation);

        //写真がない場合
        if (!Directory.Exists(folderPath))
        {
            Debug.Log("写真がありません");
            return sprites;
        }

        //フォルダー内のPNGをすべて取得
        string[] files = Directory.GetFiles(folderPath, "*.png");

        //1,2,3の順で並べる
        Array.Sort(files, (a, b) =>
        {
            int numberA = GetPhotoNumber(a);
            int numberB = GetPhotoNumber(b);

            return numberA.CompareTo(numberB);
        });

        //中身を反転
        Array.Reverse(files);

        foreach (string path in files)
        {
            //PNGファイルを読み込む
            byte[] bytes = File.ReadAllBytes(path);

            Texture2D texture = new Texture2D(2, 2);
            //PNGをTexture2Dに変換
            texture.LoadImage(bytes);

            //Texture2DをSpriteに変換
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));

            sprites.Add(sprite);
        }

        Debug.Log("読み込んだ写真" + sprites.Count);
        return sprites;
    }

    int GetPhotoNumber(string path) //保存した画像の番号取得
    {
        //指定した拡張子なしのパス文字列を代入
        string fileName = Path.GetFileNameWithoutExtension(path);

        //"Photo"を取り除く
        string numberText = fileName.Replace("Photo", "");

        return int.Parse(numberText);
    }

    void DeletePhoto() //アルバムの写真を削除
    {
        string folderPath = Path.Combine(Application.persistentDataPath, saveLocation);

        if(Directory.Exists(folderPath))
        { 
            Directory.Delete(folderPath, true);
        }
    }
}
