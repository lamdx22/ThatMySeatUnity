using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI.Extensions;
using static ScreenPlay;

public class UIStoryText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private HashSet<string> characters = new HashSet<string>();
    private HashSet<string> characterClues = new HashSet<string>();
    public HashSet<string> Characters => characters;
    private string clueCode;
    private StringBuilder stringBuilder;
    public int characterDoneCount => characterDones.Count;
    private HashSet<string> characterDones = new HashSet<string>();

    public void SetData(string clue)
    {
        //Debug.Log(clue);
        clueCode = clue;
        //clueCode = Localization.Get("<style=Clickable><name=Sara></style> sits by the window and <style=Clickable><name=Jeti></style>, <style=Clickable><name=John></style>.<nameAn=Jeti,John,Sara>");
        stringBuilder = new StringBuilder(clueCode);
        CheckNameAn();
        CheckNamePuzzle();
        CheckNameClue();
        text.text = stringBuilder.ToString();
        ScreenPlayInstance.InitCharacter(characters);
        string log = "";
        foreach (var c in characters)
        {
            log+= c;
        }
        Debug.Log("Clue: " + log);
    }
    public bool ClueFinish()
    {
        return characterDoneCount == characters.Count;
    }
    public void SetCharacterDone(string character)
    {
        if (characterDones.Contains(character) == false)
        {
            characterDones.Add(character);
        }
    }
    public void CheckNameAn()
    {
        List<string> l = new List<string>();
        var pattern = @"(?<=\<nameAn=)(.*?)(?=\>)";
        var regex = new Regex(pattern);
        var matches = regex.Matches(clueCode);
        text.text = "";
        foreach (Match match in matches)
        {
            string r = match.Groups[0].Captures[0].Value;
            //Debug.Log(r);
            l.Add(r);
        }
        if (l.Count == 0) return;
        stringBuilder.Replace($"<nameAn={l[0]}>", "");
        l = l[0].Split(",").ToList();
        characters.AddRange(l);
    }
    public void CheckNamePuzzle()
    {
        List<string> l = new List<string>();
        var pattern = @"(?<=\<name=)(.*?)(?=\>)";
        var regex = new Regex(pattern);
        var matches = regex.Matches(clueCode);
        text.text = "";
        foreach (Match match in matches)
        {
            string r = match.Groups[0].Captures[0].Value;
            //Debug.Log(r);
            l.Add(r);
        }
        if(l.Count == 0) return;
        foreach (var c in l)
        {
            stringBuilder.Replace($"<name={c}>", c);
        }
        characters.AddRange(l);
    }
    public void CheckNameClue()
    {
        List<string> l = new List<string>();
        var pattern = @"(?<=\<nameClue=)(.*?)(?=\>)";
        var regex = new Regex(pattern);
        var matches = regex.Matches(clueCode);
        text.text = "";
        foreach (Match match in matches)
        {
            string r = match.Groups[0].Captures[0].Value;
            //Debug.Log(r);
            l.Add(r);
        }
        if (l.Count == 0) return;
        foreach (var c in l)
        {
            stringBuilder.Replace($"<nameClue={c}>", c);
        }
        characterClues.AddRange(l);
    }
}
