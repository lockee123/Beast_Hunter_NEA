using UnityEngine;

[CreateAssetMenu(fileName = "MoveData", menuName = "Scriptable Objects/MoveData")]
public class MoveData : ScriptableObject
{
    public string moveName;
    public string type;
    public float damage;
    public string specialEffect;
    public float effectValue;

}
