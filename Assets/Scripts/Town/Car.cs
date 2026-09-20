using UnityEngine;

public class Car : MonoBehaviour
{
    [Header("Ôİ’è")]
    [SerializeField] float speed;

    [SerializeField] float rotateSpeed = 8;
    [SerializeField] float moveLimit = 5;

    Transform[] tires;

    void Start()
    {
        tires = GetComponentsInChildren<Transform>();
    }

    void Update()
    {
        if(transform.position.x > moveLimit)
        {
            Destroy(gameObject);
        }

        CarMove();
        TireRotation();
    }

    private void CarMove() //ˆÚ“®ˆ—
    {
        transform.Translate(speed * Time.deltaTime, 0, 0, Space.World);
    }

    void TireRotation() //ƒ^ƒCƒ„‰ñ“]
    {
        foreach(Transform tire in tires)
        {
            Vector3 rotation = new Vector3(rotateSpeed * Time.deltaTime, 0, 0);

            if(tire != transform)
            {
                tire.transform.Rotate(rotation);
            }
        }
    }
}
