using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saves : MonoBehaviour
{
    // Start is called before the first frame update
    public int Level { get; set; }
    public int MapSizeX { get; set; }
    public int MapSizeZ { get; set; }
    public List<int> RoomIndexVal { get; set; }
    public List<int> LootIndexVal { get; set; } 
}
