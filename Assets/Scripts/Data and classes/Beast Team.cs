using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BeastTeam : MonoBehaviour
{
    public List<BeastInstance> TeamList = new List<BeastInstance>();

    public void AddBeast(BeastInstance beast)
    {
        TeamList.Add(beast);
    }
    public void RemoveBeast(BeastInstance beast)
    {
        TeamList.Remove(beast);
    }
}
