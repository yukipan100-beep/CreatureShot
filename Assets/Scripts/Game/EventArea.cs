using UnityEngine;

public class EventArea : MonoBehaviour
{
    [SerializeField] AnimalEvent animalEvent;
    void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("MainCamera"))
        {
            animalEvent.StartEvent();
            Debug.Log("カメラが範囲に入りました。 イベントを開始します");
        }
    }
}
