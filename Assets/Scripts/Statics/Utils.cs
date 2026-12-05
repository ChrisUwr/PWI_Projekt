using UnityEngine;
using System.Linq;

public class Utils : MonoBehaviour
{
    public static GameObject[] FindGameObjectsWithTags(params string[] tags)
    {
        GameObject[] combined = new GameObject[0];
        foreach(string tag in tags)
        {
            GameObject[] temp = GameObject.FindGameObjectsWithTag(tag);
            combined = combined.Concat(temp).ToArray();
        }
        return combined;
    }

    public static bool CompareTags(GameObject obj, params string[] tags)
    {
        foreach(string tag in tags)
        {
            if(obj.CompareTag(tag))
            {
                return true;
            }
        }

        return false;
    }

    public static float Remap(float value, float inMin, float inMax, float outMin, float outMax)
    {
        value = Mathf.Clamp(value, inMin, inMax);
        return outMin + (value - inMin) * (outMax - outMin) / (inMax - inMin);
    }

    public static int RemapInt(int value, int inMin, int inMax, int outMin, int outMax)
    {
        value = Mathf.Clamp(value, inMin, inMax);
        float mappedValue = outMin + ((value - inMin) * (outMax - outMin) / (float)(inMax - inMin));
        return Mathf.CeilToInt(mappedValue);
    }
}
