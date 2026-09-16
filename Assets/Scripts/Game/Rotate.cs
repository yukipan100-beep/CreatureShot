using UnityEngine;

public class Rotate : MonoBehaviour
{

    [SerializeField] Transform[] obujects;
    [SerializeField] float rotateSpeed;
    [SerializeField] float radius;

    float rotationAngle;

    private void Start()
    {

    }

    void Update()
    {
        rotationAngle += rotateSpeed * Time.deltaTime;

        //オブジェクト1個当たりの間隔
        float angleStep = 360 / obujects.Length;

        for(int i = 0; i < obujects.Length; i++)
        {
            //均等配置の角度 + 全体の回転角度
            float angle = angleStep * i + rotationAngle;

            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Sin(rad) * radius;
            float y = Mathf.Cos(rad) * radius;

            obujects[i].position = transform.position + new Vector3(x, y, 0);
        }
    }
}
