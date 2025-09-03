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
    public string move1;
    public string move2;
    public string move3;
    public string move4;

}
