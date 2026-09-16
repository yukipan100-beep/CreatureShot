using UnityEngine;
using UnityEngine.Splines;
using DG.Tweening;

public enum AnimalType
{
    dog,
    bird,
    bird1,
    dollGirl,
    ghost,
    bat,
    spider,
}


public class AnimalEvent : MonoBehaviour
{
    [SerializeField] Animator animator;

    [SerializeField] AnimalType type;

    //鳥用
    [Header("鳥用")]
    [SerializeField] Transform targetLocation; //目標地点
    [SerializeField] float flyDuration;
    [SerializeField] GameObject wingParticle;
    [SerializeField] Vector3 wingParticleSpawnPos;
    Sequence flySeqence;

    [Header("犬,人形少女用,鳥,コウモリ,クモ用")]
    [SerializeField] SplineAnimate splineAnimate;

    [Header("お化け用")]
    [SerializeField] GameObject ghostObj;
    [SerializeField] float scaleDuration;
    [SerializeField] float scele;
    Sequence ghostSeq;

    [Header("鳥とお化け用(イベントSE)")]
    [SerializeField] AudioSource audioSource;

    bool hasEvent = false;

    void Start()
    {
        if (splineAnimate != null) splineAnimate.Completed += OnSplineCompleted;

        if (ghostObj != null) ghostObj.transform.localScale = Vector3.zero;
    }


    private void OnDestroy()
    {
        if (splineAnimate != null) splineAnimate.Completed -= OnSplineCompleted;
    }

    public void StartEvent()
    {
        if (hasEvent) return;

        switch (type)
        {
            case AnimalType.dog:
                animator.SetBool("isRun", true);

                splineAnimate.Play();
                break;

            case AnimalType.bird:
                hasEvent = true;

                if (wingParticle != null) Instantiate(wingParticle, transform.position + wingParticleSpawnPos, Quaternion.identity);

                flySeqence?.Kill();
                flySeqence = DOTween.Sequence();

                //効果音も鳴らす
                flySeqence.AppendCallback(() => { animator.SetTrigger("BeforeFlying"); });
                flySeqence.Append(gameObject.transform.DOMove(targetLocation.position, flyDuration)).SetLink(gameObject);
                flySeqence.OnComplete(() => { Destroy(gameObject); Debug.Log("鳥を削除"); });
                break;

            case AnimalType.bird1:
                //効果音鳴らす
                splineAnimate.Play();
                if(audioSource != null) audioSource.Play();
                if (wingParticle != null || targetLocation) Instantiate(wingParticle, transform.position + wingParticleSpawnPos, Quaternion.identity);
                animator.SetTrigger("BeforeFlying");
                break;

            case AnimalType.dollGirl:
                splineAnimate.Play();
                animator.SetBool("isWalk", true);
                break;

            case AnimalType.ghost:
                GhostScale();
                break;

            case AnimalType.bat:
                splineAnimate.Play();
                animator.SetTrigger("Fly");
                break;

            case AnimalType.spider:
                splineAnimate.Play();
                break;
        }
    }

    void OnSplineCompleted() //splineAnimateのアニメーションが完了した時に呼ばれる
    {
        switch (type)
        {
            case AnimalType.dog:
                animator.SetBool("isRun", false);
                break;

            case AnimalType.bird1:
                animator.SetBool("FlyFinish", true);
                break;

            case AnimalType.dollGirl:
                Destroy(splineAnimate.gameObject);
                break;

            case AnimalType.bat:
                Destroy(splineAnimate.gameObject);
                break;

            case AnimalType.spider:
                Destroy(splineAnimate.gameObject);
                break;
        }
    }

    void GhostScale()
    {
        if (ghostObj != null)
        {
            ghostSeq?.Kill();

            ghostSeq = DOTween.Sequence();

            ghostSeq.Append(ghostObj.transform.DOScale(scele, scaleDuration).SetEase(Ease.InBounce)).SetLink(ghostObj);
            ghostSeq.OnComplete(() => 
            { 
                animator.Play("Ghost_Scale");
                if (audioSource != null) audioSource.Play();
            });
        }
    }
}
