using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hover : MonoBehaviour
{
    public RayInteractable ri;
    public GameObject hover_obj;
    public GameObject click_obj;
    // Start is called before the first frame update
    void Start()
    {
        ri.WhenPointerEventRaised += OnPointerEventRaised;
    }
    private void OnPointerEventRaised(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Hover)
        {
            hover_obj.SetActive(true);
            click_obj.SetActive(false);
        }
        else if (evt.Type == PointerEventType.Unhover)
        {
            hover_obj.SetActive(false);
            click_obj.SetActive(false);
        }

        if (evt.Type == PointerEventType.Select)
        {
            hover_obj.SetActive(false);
            click_obj.SetActive(true);
        }
        else if (evt.Type == PointerEventType.Unselect)
        {

            hover_obj.SetActive(false);
            click_obj.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
