using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(SeatDesign))]
public class SeatDesignEditor : Editor
{
    SeatDesign seatDesign;
    static string[] optionsCharacterType = new string[3] {"NorChar", "SpeChar", "StoryChar" };
    int CharacterType;
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        seatDesign = (SeatDesign)target;
        seatDesign.Seat.isEmpty = !EditorGUILayout.Toggle("Is Clue", !seatDesign.Seat.isEmpty);
        //
        this.CharacterType = EditorGUILayout.Popup("Character Type", CharacterType, optionsCharacterType);
        //
        GUI_RandomCharacter();
        GUI_ChooseCharacter();
        if (GUI.changed) 
        {
            // the value has changed
            seatDesign.isClue = !seatDesign.Seat.isEmpty;
            seatDesign.ChangeHolder();
            EditorUtility.SetDirty(seatDesign);
        }
    }
    public static Sprite RandomCharacter(int CharacterType)
    {
        string path = $"/Dev/Art2D/Character/{optionsCharacterType[CharacterType]}";
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + path);
        FileInfo[] info = dir.GetFiles("*.png");
        int rand = Random.Range(0, info.Length);
        string nameFile = info[rand].Name;
        nameFile = nameFile.Replace(".png", "");
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets{path}/{nameFile}.png");
        return s;
    }
    private void GUI_RandomCharacter()
    {
        if (GUILayout.Button("Random Character"))
        {
            
            Sprite s = RandomCharacter(CharacterType);
            string nameFile = s.name;
            seatDesign.Holder.sprite = s;
            if (seatDesign.isClue)
            {
                seatDesign.Holder.gameObject.SetActive(true);
                seatDesign.CharacterClueNameAvailable = nameFile;
                seatDesign.Seat.isEmpty = false;
            }
            else
            {
                seatDesign.Holder.gameObject.SetActive(false);
                seatDesign.Character = nameFile;
                seatDesign.Seat.isEmpty = true;
            }
        }
        seatDesign.ChangeHolder();
    }
    private void GUI_ChooseCharacter()
    {
        if (GUILayout.Button("Choose Character"))
        {
            ChooseCharacterEditorWindow.characterType = optionsCharacterType[CharacterType];
            ChooseCharacterEditorWindow.seatDesign = seatDesign;
            ChooseCharacterEditorWindow.Create();
        }
    }
}
