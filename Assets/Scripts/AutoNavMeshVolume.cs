using UnityEngine;
using Unity.AI.Navigation;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(NavMeshModifierVolume))]
public class AutoNavMeshVolume : MonoBehaviour
{
    private void Reset()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        NavMeshModifierVolume volume =
            GetComponent<NavMeshModifierVolume>();

        volume.size = new Vector3(
            box.size.x,
            box.size.y,
            2f
        );
        volume.center = new Vector3(
            box.offset.x,
            box.offset.y,
            0f
        );

        volume.area = 1;
    }
}