using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBeastList", menuName = "Beasts/CreateNewBeastList")]
public class BeastList : ScriptableObject
{
    [Header("Beast Lists")]
    [Header("All Beasts")]
    public List<BeastData> allBeastsList = new List<BeastData>();
    [Header("Common Beasts")]
    public List<BeastData> commonBeastList = new List<BeastData>();
    [Header("Rare Beasts")]
    public List<BeastData> rareBeastsList = new List<BeastData>();
    [Header("Legendary Beasts")]
    public List<BeastData> legendaryBeastsList = new List<BeastData>();
}
