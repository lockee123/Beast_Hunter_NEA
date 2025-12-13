using UnityEngine;

[CreateAssetMenu(fileName = "NewBeast", menuName = "Beasts/CreateNewBeast")]
public class BeastData : ScriptableObject
{
    public string beastName;
    public Sprite beastSprite;
    public RuntimeAnimatorController beastIdleAnimation;
    public AudioClip SoundAffect;
    public int health;
    public int level;
    public MoveData move1;
    public MoveData move2;
    public MoveData move3;
    public MoveData move4;

}
