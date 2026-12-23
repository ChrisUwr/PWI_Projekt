using UnityEngine;

public class RoomObjects
{
    [System.Serializable]
    public class Room
    {
        float width;
        float height;
        Door[] doors;
    }

    [System.Serializable]
    public class Door
    {
        Vector2 position;
        Vector2 direction;
    }

    [System.Serializable]
    public class RoomGenerationInputData
    {
        public Room[] rooms;
    }

    [System.Serializable]
    public class RoomGenerationOutputData
    {
        Vector2[] centers;
        int[] roomTypes;
    }
}
