using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelControl))]
public class LevelControlEditor : Editor
{
    private LevelControl levelControl;
    private Vector2 scrollPosition; // Lưu vị trí cuộn
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        levelControl = (LevelControl)target;
        EditorGUILayout.LabelField("Clue JSON");
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));
        // Tạo TextArea
        levelControl.ClueJSON = EditorGUILayout.TextArea(levelControl.ClueJSON, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
        if (GUILayout.Button("Random ALL"))
        {
            Seat[] seat = levelControl.GetComponentsInChildren<Seat>();
            for (int i = 0; i < seat.Length; i++)
            {
                if (seat[i].gameObject.GetComponent<SeatDesign>() == null)
                {
                    var ds = seat[i].gameObject.AddComponent<SeatDesign>();
                    ds.Awake();
                }
            }

            SeatDesign[] seatDesigns = levelControl.GetComponentsInChildren<SeatDesign>();
            for (int i = 0; i < seatDesigns.Length; i++)
            {
                
                Sprite s = SeatDesignEditor.RandomCharacter(0);
                string nameFile = s.name;
                seatDesigns[i].Holder.sprite = s;
                if (seatDesigns[i].isClue)
                {
                    seatDesigns[i].Holder.gameObject.SetActive(true);
                    seatDesigns[i].CharacterClueNameAvailable = nameFile;
                    seatDesigns[i].Seat.isEmpty = false;
                }
                else
                {
                    seatDesigns[i].Holder.gameObject.SetActive(false);
                    seatDesigns[i].Character = nameFile;
                    seatDesigns[i].Seat.isEmpty = true;
                }
                seatDesigns[i].ChangeHolder();
            }
            for (int i = 0; i < seatDesigns.Length; i++)
            {
                DestroyImmediate(seatDesigns[i]);
            }
        }
        if (GUILayout.Button("DongBoSeat"))
        {
            DongBoSeat();
        }
        if (GUI.changed)
        {
            EditorUtility.SetDirty(levelControl);
        }     
    }
    private void DongBoSeat()
    {
        Seat[] seats = this.levelControl.GetComponentsInChildren<Seat>();
        for (int i = 0; i < seats.Length; i++)
        {
            seats[i].DongBoCharacter(); 
        }
    }
}
