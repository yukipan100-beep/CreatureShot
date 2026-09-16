using UnityEngine;

[RequireComponent(typeof(Character))]
public class Character : MonoBehaviour
{
    [SerializeField] TargetData data;

    int normalScore;
    public int NormalScore => normalScore;

    int centerScore;
    public int CenterScore => centerScore;

    int bestScore;

    void Start()
    {
        normalScore = data.normalScore;
        centerScore = data.centerScore;
    }

    public int GetBestScore(int score)
    {
        if(score > bestScore)
        {
            int addScore = score - bestScore;

            bestScore = score;

            return addScore;
        }

            return 0;
    }
}
