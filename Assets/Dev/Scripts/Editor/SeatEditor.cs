using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Seat))]
public class SeatEditor : Editor
{
    Seat seat;
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        seat = (Seat)target;
        //EditorGUILayout.LabelField("Character", seat.Character);
        //EditorGUILayout.LabelField("Empty", seat.isEmpty.ToString());
        if (seat.canDesign)
        {
            if (GUILayout.Button("Design"))
            {
                seat.canDesign = false;
                if (seat.gameObject.GetComponent<SeatDesign>() == null)
                {
                    var ds = seat.gameObject.AddComponent<SeatDesign>();
                    ds.Awake();
                }
            }
        }
        else
        {
            if (GUILayout.Button("Finish Design"))
            {
                seat.canDesign = true;
                var ds = seat.gameObject.GetComponent<SeatDesign>();
                if (ds != null)
                {
                    DestroyImmediate(ds);
                }
            }
        }
        if (GUI.changed)
        {
            // the value has changed
            EditorUtility.SetDirty(seat);
        }
    }
}
