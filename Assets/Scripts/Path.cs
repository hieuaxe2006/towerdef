using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class Path : MonoBehaviour
{
    public GameObject[] wayPoints;

    //func get position current waypoint
    public Vector3 GetPosition(int index)
    {
        if (index < wayPoints.Length)
            return wayPoints[index].transform.position;//get position of waypoint by index
        else
            return Vector3.zero;
    }
    //func draw virtual line
    public void OnDrawGizmos()
    {
        if ( wayPoints.Length > 0)
            for(int i = 0; i < wayPoints.Length; i++)
            {
#if UNITY_EDITOR
                GUIStyle style = new GUIStyle();//new GUIStyle
                style.normal.textColor = Color.white;
                style.alignment = TextAnchor.MiddleCenter;
                //add label to waypoint to show name, space top = 0.7 with style created above
                Handles.Label(wayPoints[i].transform.position + Vector3.up * 0.7f, wayPoints[i].name, style);
#endif
                if (i < wayPoints.Length - 1)
                {
                    Gizmos.color = Color.blue;
                    Gizmos.DrawLine(wayPoints[i].transform.position, wayPoints[i+1].transform.position);
                }
            }
    }
}
