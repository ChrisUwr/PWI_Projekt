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
}
