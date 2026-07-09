using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

///[I modified this to handle Null error - that may cause game to stop]
/// <summary>
/// This Script is from:
/// https://forum.unity.com/members/daterre.121542/ 
/// Then an updated version of it from:
/// https://forum.unity.com/members/aydin_khp.5126488/
/// Found on the forum here:
/// https://forum.unity.com/threads/button-keyboard-and-mouse-highlighting.294147/
/// It fixes the annoying highlight / selection issue with buttons when using both keyboard/gamepad and mouse to interact with UI
/// It must be placed on the button / selectable UI in order to function
/// </summary>

[RequireComponent(typeof(Selectable))]
public class HighlightFix : MonoBehaviour, IPointerEnterHandler, IDeselectHandler, IPointerExitHandler
{
    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current == null)
        {
            return;
        }

        if (!EventSystem.current.alreadySelecting)
        {
            EventSystem.current.SetSelectedGameObject(this.gameObject);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (EventSystem.current == null)
        {
            return;
        }

        if (EventSystem.current.currentSelectedGameObject == this.gameObject)
        {
            if (!EventSystem.current.alreadySelecting)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (selectable == null)
        {
            return;
        }

        selectable.OnPointerExit(null);
    }
}
