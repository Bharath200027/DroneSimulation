using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System.Runtime.CompilerServices;
//using UnityEngine.UIElements;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.EventSystems;

public class ButtonHoverEnter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [SerializeField] GameObject[] HowerEnter;
   
    public void OnPointerEnter(PointerEventData eventData)
    {
        HowerEnter[1].SetActive(true);
        HowerEnter[0].SetActive(false);
    }
    public void OnPointerExit(PointerEventData eventData)
    {


        HowerEnter[0].SetActive(true);
        HowerEnter[1].SetActive(false);
    }
}
