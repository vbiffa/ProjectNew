using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RoomIndexVal : MonoBehaviour
{
    public List<int> RoomIndexValL = new List<int>();
}
public class LootIndexVal : MonoBehaviour
{
    public List<int> LootIndexValL = new List<int>();
}

public class Saves : MonoBehaviour
{
    // Start is called before the first frame update
    public int Level { get; set; }
    public int MapSizeX { get; set; }
    public int MapSizeZ { get; set; }
    public RoomIndexVal roomIndexVal { get; set; }
    public LootIndexVal lootIndexVal { get; set; } 
}
