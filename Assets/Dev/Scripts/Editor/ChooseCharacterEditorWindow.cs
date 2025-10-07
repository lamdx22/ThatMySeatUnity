using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class ChooseCharacterEditorWindow : EditorWindow
{
    public static string characterType;
    FileInfo[] info;
    string path;
    public static SeatDesign seatDesign;
    string characterNameSelect;
    public static void Create()
    {
        ChooseCharacterEditorWindow wnd = GetWindow<ChooseCharacterEditorWindow>();
        wnd.titleContent = new GUIContent("Choose Character");
        wnd.minSize = new Vector2(900, 900);
        wnd.maxSize = new Vector2(900, 900);
    }
    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;
        path = $"/Dev/Art2D/Character/{characterType}";
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + path);
        info = dir.GetFiles("*.png");
        var scrollView = new ScrollView
        {
            style =
            {
                width = 900, // Chiều rộng của ScrollView
                height = 500, // Chiều cao của ScrollView
                borderTopWidth = 1,
                borderBottomWidth = 1,
                borderLeftWidth = 1,
                borderRightWidth = 1,
                overflow = Overflow.Hidden
            }
        };

        // Tạo container để chứa các button
        var container = new VisualElement
        {
            style =
            {
                flexDirection = FlexDirection.Column,
            }
        };

        int col = 8;
        for (int i = 0; i < info.Length; i++)
        {
            string nameFile = info[i].Name;
            nameFile = nameFile.Replace(".png", "");
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets{path}/{nameFile}.png");
            Button button = new Button();
            int size = 100;
            button.style.width = new Length(size, LengthUnit.Pixel);
            button.style.height = new Length(size, LengthUnit.Pixel);
            button.style.position = Position.Absolute;
            
            int cot = i % col;
            int hang = i / col;
            button.style.left = cot * (size + 5) + 30;
            button.style.top = hang * (size + 5) + 10;
            Image img = new Image
            {
                scaleMode = ScaleMode.ScaleToFit,
                style =
                {
                    marginTop = new StyleLength(StyleKeyword.Auto),
                    marginBottom = new StyleLength(StyleKeyword.Auto)
                }
            };
            img.sprite = s;
            string n = s.name;
            button.Add(img);
            button.clickable.clicked += () =>
            {
                characterNameSelect = n;
                OnOk();
            };
            // Thêm Button vào container
            container.Add(button);
        }
        // Đặt container vào ScrollView
        scrollView.Add(container);

        // Thêm ScrollView vào rootVisualElement nhưng không cho chiếm toàn bộ
        rootVisualElement.Add(scrollView);
        
        Button buttonClose = new Button();
        buttonClose.style.width = new Length(100, LengthUnit.Pixel);
        buttonClose.style.height = new Length(50, LengthUnit.Pixel);
        buttonClose.style.position = Position.Absolute;
        buttonClose.style.left = 400;
        buttonClose.style.top = 660;
        buttonClose.text = "Close";
        buttonClose.clickable.clicked += OnClose;
        rootVisualElement.Add(buttonClose);

    }
    private void OnOk()
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets{path}/{characterNameSelect}.png");
        seatDesign.Holder.sprite = s;
        if (seatDesign.isClue)
        {
            seatDesign.Holder.gameObject.SetActive(true);
            seatDesign.CharacterClueNameAvailable = characterNameSelect;
            seatDesign.Seat.isEmpty = false;
        }
        else
        {
            seatDesign.Holder.gameObject.SetActive(false);
            seatDesign.Character = characterNameSelect;
            seatDesign.Seat.isEmpty = true;
        }
        seatDesign.ChangeHolder();
    }
    public void OnClose()
    {
        this.Close();
    }
}
