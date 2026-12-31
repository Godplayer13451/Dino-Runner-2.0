using UnityEngine;

[CreateAssetMenu(menuName = "Dino Runner/Dinosaur Appearance")]
public class DinoAppearance : ScriptableObject
{
    [SerializeField] private Sprite[] runFrames;
    [SerializeField] private Sprite jump;
    [SerializeField] private Sprite defeat;

    public Sprite Jump => jump;
    public Sprite Defeat => defeat;
    public int RunFrameCount => runFrames.Length;

    public Sprite RunFrame(int index) => runFrames[index];
}
