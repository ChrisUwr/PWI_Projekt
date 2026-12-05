using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(AlwaysExpandedAttribute))]
public class AlwaysExpandedDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, true);
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        property.isExpanded = true;
        EditorGUI.PropertyField(position, property, label, true);
    }
}