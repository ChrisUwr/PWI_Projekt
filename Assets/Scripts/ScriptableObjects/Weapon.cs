using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
    public int Damage;
    public int Durability;
    public float AttackOffset;
    public GameObject Projectile;
}
