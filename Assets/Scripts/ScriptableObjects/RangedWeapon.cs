using UnityEngine;

[CreateAssetMenu(fileName = "RangedWeapon", menuName = "Scriptable Objects/Items/Weapons/RangedWeapon")]
public class RangedWeapon : Weapon
{
    public int AmmoCapacity;
    public Item AmmoItem;
}
