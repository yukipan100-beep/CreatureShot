using UnityEngine;

public class Franken : MonoBehaviour
{
    [SerializeField] Renderer targetRenderer;

    Material material;

    void Start()
    {
        material = targetRenderer.material;
    }

    
    public void SetEmission(int num)
    {
        if(num == 0)
        {
            //Debug.Log("Emission”ñ•\Ž¦");
            //”ñ•\Ž¦
            material.DisableKeyword("_EMISSION");
        }
        else
        {
            //Debug.Log("Emission•\Ž¦");

            material.EnableKeyword("_EMISSION");
        }
    }
}
