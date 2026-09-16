using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]

public class Ghost : MonoBehaviour
{
    [SerializeField] CapsuleCollider capsuleCollider;

    [Header("フェード設定")]
    [SerializeField] float fadeDuration = 1.5f;
    [SerializeField] float interval = 2;
    Sequence fadeSeq;

    Material[] runtimeMaterials;

    void Start()
    {
        //自分と子にあるRendererをすべて取得
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        int materialCount = 0;

        foreach (Renderer renderer in renderers)
        {
            materialCount += renderer.materials.Length;
        }

        //マテリアルを複製
        runtimeMaterials = new Material[materialCount];

        int index = 0;

        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.materials;

            for(int i = 0; i < materials.Length; i++)
            {
                runtimeMaterials[index] = new Material(materials[i]);

                materials[i] = runtimeMaterials[index];

                index++;
            }
            renderer.materials = materials;
        }


        fadeSeq = DOTween.Sequence();

        //フェードアウト

        Sequence fadeOutSeq = DOTween.Sequence();

        foreach (Material material in runtimeMaterials)
        {
            //非表示
            fadeOutSeq.Join(material.DOFade(0, fadeDuration)).OnUpdate(() =>
            {
                //Debug.LogWarning(gameObject.name + "の透明度"+ material.color.a);
            });
        }

        fadeSeq.Append(fadeOutSeq);
        fadeSeq.AppendCallback(() => { capsuleCollider.enabled = false;});
        fadeSeq.AppendInterval(interval);

        //フェードイン
        Sequence fadeInSeq = DOTween.Sequence();

        foreach (Material material in runtimeMaterials)
        {
            //表示
            fadeInSeq.Join(material.DOFade(1f, fadeDuration)).OnUpdate(() =>
            {
                //Debug.LogWarning(gameObject.name + "の透明度" + material.color.a);
            }); ;
        }

        fadeSeq.Append(fadeInSeq);
        fadeSeq.AppendCallback(() => { capsuleCollider.enabled = true;});
        fadeSeq.AppendInterval(interval);

        fadeSeq.SetLink(gameObject);
        fadeOutSeq.SetLink(gameObject);
        fadeInSeq.SetLink(gameObject);

        //ループ
        fadeSeq.SetLoops(-1, LoopType.Restart);
    }

    private void OnDestroy()
    {
        if(runtimeMaterials != null)
        {
            foreach(Material material in runtimeMaterials)
            {
                Destroy(material);
            }
        }
    }
}
