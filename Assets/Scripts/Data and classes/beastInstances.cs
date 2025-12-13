using UnityEngine;

[System.Serializable]
public class BeastInstance
{
    public BeastData beastData;
    public string instanceID;
    public string Name;
    public int health;
    public int level;
    
    public Sprite beastSprite;
    public RuntimeAnimatorController beastIdleAnimation;
    public AudioClip SoundAffect;

    public MoveData move1;
    public MoveData move2;
    public MoveData move3;
    public MoveData move4;
    public BeastInstance(BeastData data)
    {
        beastData = data;
        instanceID = System.Guid.NewGuid().ToString();
        
        Name = data.beastName;
        health = data.health;
        level = data.level;

        beastSprite = data.beastSprite;
        beastIdleAnimation = data.beastIdleAnimation;
        SoundAffect = data.SoundAffect;

        move1 = data.move1;
        move2 = data.move2;
        move3 = data.move3;
        move4 = data.move4;
    }
}
