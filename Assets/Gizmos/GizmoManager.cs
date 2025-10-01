using UnityEngine;

public class GizmoManager : MonoBehaviour
{
    public GameObject[] wayPoints;

    private void OnDrawGizmos()
    {
        for (int i = 0; i < wayPoints.Length - 1; i++)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(wayPoints[i].transform.position, wayPoints[i + 1].transform.position);
        }
    }
}
