using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static ScreenPlay;

/// <summary>
/// https://github.com/Maraakis/ChristinaCreatesGames/blob/main/Show%20tooltip%20when%20clicking%20on%20text%20in%20a%20Text%20Mesh%20Pro%20textbox/LinkHandlerForTMPText.cs
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class LinkHandleForTMPText : MonoBehaviour, IPointerClickHandler
{
    private TextMeshProUGUI _tmpTextBox;
    private Canvas _canvasToCheck;
    [SerializeField] private Camera cameraToUse;

    public delegate void ClickOnLinkEvent(string keyword);
    public static event ClickOnLinkEvent OnClickedOnLinkEvent;

    private void Awake()
    {
        _tmpTextBox = GetComponent<TextMeshProUGUI>();
        _canvasToCheck = GetComponentInParent<Canvas>();

        if (_canvasToCheck.renderMode == RenderMode.ScreenSpaceOverlay)
            cameraToUse = null;
        else
            cameraToUse = _canvasToCheck.worldCamera;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        Vector3 mousePosition = new Vector3(eventData.position.x, eventData.position.y, 0);
        var linkTaggedText = TMP_TextUtilities.FindIntersectingLink(_tmpTextBox, mousePosition, cameraToUse);
        if (linkTaggedText != -1)
        {
            TMP_LinkInfo linkInfo = _tmpTextBox.textInfo.linkInfo[linkTaggedText];
            //linkInfo.GetLinkText(): get noi dung trong tag link
            //Debug.Log(linkInfo.GetLinkText());
            ScreenPlayInstance.SelectCharacterByNameText(linkInfo.GetLinkText());
            TutorialManager.Instance.Complete_Tutorial2();
            //OnClickedOnLinkEvent?.Invoke(linkInfo.GetLinkText());
        }
    }
}
