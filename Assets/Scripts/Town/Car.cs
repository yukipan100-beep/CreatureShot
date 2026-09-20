using UnityEngine;

public class Car : MonoBehaviour
{
    [Header("ŽÔÝ’è")]
    [SerializeField] float speed;

    [SerializeField] float moveLimit = 5;

    void Start()
    {
        
    }

    void Update()
    {
        if(transform.position.x > moveLimit)
        {
            Destroy(gameObject);
        }

        CarMove();
    }

    private void CarMove()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0, Space.World);
    }
}
