using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class RoomIndexVal
{
    public List<int> RoomIndexValL = new List<int>();
}
[System.Serializable]
public class LootIndexVal
{
    public List<int> LootIndexValL = new List<int>();
}
[System.Serializable]
public class Saves
{
    // Start is called before the first frame update
    public int Level { get; set; }
    public int MapSizeX { get; set; }
    public int MapSizeZ { get; set; }
    public RoomIndexVal roomIndexVal { get; set; }
    public LootIndexVal lootIndexVal { get; set; } 
}
