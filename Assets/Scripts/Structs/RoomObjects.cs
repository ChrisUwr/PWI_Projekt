using UnityEngine;

public class RoomObjects
{
    [System.Serializable]
    public class Room
    {
        public float width;
        public float height;
        public Door[] doors;
    }

    [System.Serializable]
    public class Door
    {
        public Vector2 position;
        public Vector2 direction;
    }

    [System.Serializable]
    public class RoomGenerationInputData
    {
        public Room[] rooms;
    }

    [System.Serializable]
    public class RoomGenerationOutputData
    {
        public Vector2[] centers;
        public int[] roomTypes;
    }
}
