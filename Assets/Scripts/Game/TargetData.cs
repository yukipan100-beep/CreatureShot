using UnityEngine;

[CreateAssetMenu(fileName = "TargetData", menuName = "Data/TargetData")]
public class TargetData : ScriptableObject
{
    public string targetName;
    public int normalScore = 100;
    public int centerScore = 200;
}
