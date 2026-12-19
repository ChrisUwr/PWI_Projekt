using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;

public class Utils : MonoBehaviour
{
    public static float Recip(float value)
    {
        return 1f / value;
    }

    public static float GetModifiedStatValue(EntityStatusEffects statusEffects, EntityStatusEffects.StatusEffect effect, float rawValue)
    {
        return statusEffects != null 
            ? statusEffects.GetStatValue(effect, rawValue)
            : rawValue;
    }

    public static Vector3 GetCurrentMousePosition()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 screenPos3 = new Vector3(screenPos.x, screenPos.y, Camera.main.transform.position.z);
        return Camera.main.ScreenToWorldPoint(screenPos3);
    }

    public static float GetAngleTowards(Vector3 vect1, Vector3 vect2)
    {
        Vector3 dirVect = vect2 - vect1;
        float angleRad = Mathf.Atan2(dirVect.y, dirVect.x);
        float angle = angleRad * Mathf.Rad2Deg;
        return angle;
    }

    public static Rect GetScreenRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        Vector2 min = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

        return new Rect(min, max - min);
    }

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
