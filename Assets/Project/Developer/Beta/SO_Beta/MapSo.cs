using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MapSo", menuName = "Map/MapSo")]
public class MapSo : ScriptableObject
{
    public List<Floor> Floors = new List<Floor>();
}

[System.Serializable]
public class Floor
{
    public List<Option> Options = new List<Option>();
}

[System.Serializable]
public class Option
{
    public List<Event> Events = new List<Event>();
}

[System.Serializable]
public class Event
{
    public EventSo EventData;
}
