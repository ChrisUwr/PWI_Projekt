using UnityEngine;

[CreateAssetMenu(fileName = "Potion", menuName = "Scriptable Objects/Items/Potion")]
public class Potion : Item
{
    public Sprite SecondaryIcon;
    public EntityStatusEffects.StatusEffectType EffectType;
    public EntityStatusEffects.StatusEffect Effect;
    public float Duration;
    public float Strength;
    public Color Color;
    public int Tier = 1;
    public int Floor = 1;
}
