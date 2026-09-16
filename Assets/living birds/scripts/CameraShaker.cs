using Unity.Cinemachine;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    [SerializeField] CinemachineImpulseSource impulseListener;

    private void OnTriggerEnter(Collider other)
    {
        if (impulseListener != null)
        {
            impulseListener.GenerateImpulse();
        }
    }
}
