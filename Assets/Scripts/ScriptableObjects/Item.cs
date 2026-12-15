using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "MeleeWeapon", menuName = "Scriptable Objects/Items/Item")]
public class Item : ScriptableObject
{
    public Sprite Icon;
    public string Name;
    public string Description;
}
