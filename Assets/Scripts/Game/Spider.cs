using UnityEngine;

public class Spider : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float limnitMax = 56;
    [SerializeField] float limnitMin = 52;
    [SerializeField] float minDistance = 3; //ç≈í·å¿ìÆÇ©Ç∑ãóó£

    [SerializeField] float timeDelayMax;
    [SerializeField] float timeDelayMin;

    Animator animator;
    bool isMoving = false;
    float targetY;

    void Start()
    {
        animator = GetComponent<Animator>();
        SetNextTarget();
    }


    void Update()
    {
        if(isMoving)
        {
            Vector3 targetPos = new Vector3(transform.position.x, targetY, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime); 

            if(Vector3.Distance(transform.position, targetPos) <= 0.01f)
            {
                float delayTime = Random.Range(timeDelayMin, timeDelayMax);
                isMoving = false;
                animator.SetBool("Walk", false);

                Invoke(nameof(SetNextTarget), delayTime);
            }
        }
    }

    void SetNextTarget()
    {
        float newTargetY;

        //åªç›ÇÃãóó£Ç©ÇÁÇÃà⁄ìÆãóó£Ç™3à»è„Ç…Ç»ÇÈÇ‹Ç≈ÉãÅ[Év
        do
        {
            newTargetY = Random.Range(limnitMin, limnitMax);
        }
        while (Mathf.Abs(newTargetY - transform.position.y) < minDistance);
       
        targetY = newTargetY;

        isMoving = true;
        animator.SetBool("Walk", true);
    }
}
