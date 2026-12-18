using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.IO;
public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    LootGenerator lootGenerator;
    [SerializeField] GameObject[] rooms;
    [SerializeField] GameObject player;
    [SerializeField] GameObject sellerPref;
    UIcontroller uIcontroller;
    Seller seller;
    int roomSize = 10;
    Transform[] AllLootPos;
    [SerializeField] int mapSizeX = 2;
    [SerializeField] int mapSizeZ = 2;
    [SerializeField] int level = 1;
    void Start()
    {
        GameObject sellerInst = Instantiate(sellerPref, new Vector3(2, 0, 2), Quaternion.identity);
        GameObject playerInst = Instantiate(player, new Vector3(0, 2, 0), Quaternion.identity);
        GenerateMap();
    }
    private void GenerateMap()
    {
        Vector3 currentPos = new Vector3(0,0,0);
        Vector3 moveX = new Vector3(roomSize,0,0);
        Vector3 moveZ = new Vector3(0,0,roomSize);
        lootGenerator = GetComponent<LootGenerator>();
        for(int j=0; j<mapSizeZ; j++)
        {
            for(int i=0; i<mapSizeX; i++)
            {
                int randomIndex = Random.Range(0,rooms.Length);
                GameObject room = Instantiate(rooms[randomIndex], currentPos, Quaternion.identity);
                currentPos += moveX;
                AllLootPos = room.GetComponent<RoomData>().LootXYZ;
                lootGenerator.GenerateLoot(AllLootPos);
            }
            currentPos += moveZ;
            currentPos -= moveX * mapSizeX;
        }
        uIcontroller = FindObjectOfType<UIcontroller>();
    }
    private void LoadSave(string saveString)
    {
        
    }
    private void GenerateMapFromSave(int mapSizeZS, int mapSizeXS, List<int> roomIndexVal, List<int> lootIndexVal)
    {
        Vector3 currentPos = new Vector3(0,0,0);
        Vector3 moveX = new Vector3(roomSize,0,0);
        Vector3 moveZ = new Vector3(0,0,roomSize);
        lootGenerator = GetComponent<LootGenerator>();
        for(int j=0; j<mapSizeZS; j++)
        {
            for(int i=0; i<mapSizeXS; i++)
            {
                int randomIndex = roomIndexVal[j*mapSizeXS + i];
                GameObject room = Instantiate(rooms[randomIndex], currentPos, Quaternion.identity);
                currentPos += moveX;
                AllLootPos = room.GetComponent<RoomData>().LootXYZ;
                lootGenerator.GenerateLootFromSave(AllLootPos, lootIndexVal);
            }
            currentPos += moveZ;
            currentPos -= moveX * mapSizeX;
        }
        uIcontroller = FindObjectOfType<UIcontroller>();
    }
    void Update()
    {
        
    }
    private void DeleteMap()
    {
        GameObject[] allObjects = Object.FindObjectsOfType<GameObject>(); 
        foreach (GameObject obj in allObjects)
        {
            if(obj.tag == "Loot" || obj.tag == "Room")
            {
                Destroy(obj);
            }
        }
    }
    public void NextLevel()
    {
        DeleteMap();
        level+=1;
        if (level % 2 == 0)
        {
            mapSizeX +=1;
        }
        else
        {
            mapSizeZ +=1;
        }
        GenerateMap();
        uIcontroller.ToggleNextLevel(false);
    }
    private void Save(int level, int mapSizeX, int mapSizeZ, List<int> roomIndexValS, List<int> lootIndexValS)
    {
        Saves save = new()
        {
            Level = level,
            MapSizeX = mapSizeX,
            MapSizeZ = mapSizeZ,
            roomIndexVal = new()
            {
                RoomIndexValL = roomIndexValS
            }
            ,
            lootIndexVal = new()
            {
                LootIndexValL = lootIndexValS
            }
        };
        string json = JsonConvert.SerializeObject(save);
        string key = "Save.json";
        string path = Path.Combine(Application.persistentDataPath, key);
        using (StreamWriter writer = new(path))
        {
            writer.Write(json);
        }
    }
    private void Load()
    {
        // Название файла
        string key = "Save.json";

        // Путь к файлу
        string path = Path.Combine(Application.persistentDataPath, key);

        using (StreamReader reader = new(path))
        {
            string json = reader.ReadToEnd();

            // Десериализация с указанием конкретного типа
            Saves save = JsonConvert.DeserializeObject<Saves>(json);
            GenerateMapFromSave(save.MapSizeZ, save.MapSizeX, save.roomIndexVal.RoomIndexValL, save.lootIndexVal.LootIndexValL);
        }
    }
}

