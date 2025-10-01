using UnityEngine;
using System.Collections;

public class Gizmo : MonoBehaviour
{
    public GizmoType gizmoType;
    Vector3 yOffset;
    public Transform[] wayPoints;

    private void OnDrawGizmos()
    {
        switch (gizmoType)
        {
            case GizmoType.Enemy:
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, 1f);
                break;
            case GizmoType.SpawnPoint:
                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(transform.position, 1);
                break;
            case GizmoType.WayPoint:
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(transform.position, 1);

                break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        yOffset = new Vector3(0, 2f, 0);
        switch (gizmoType)
        {
            case GizmoType.Enemy:
                Gizmos.DrawIcon(transform.position + yOffset, "EnemyIco", true, Color.red);
                break;
            case GizmoType.SpawnPoint:
                Gizmos.DrawIcon(transform.position + yOffset, "SpawnIco", true, Color.blue);
                break;
            case GizmoType.WayPoint:
                Gizmos.DrawIcon(transform.position + yOffset, "WaypointIco", true, Color.green);
                break;
        }
    }
}

public enum GizmoType
{
    Enemy,
    SpawnPoint,
    WayPoint
}

