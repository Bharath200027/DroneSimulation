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
public class ButtonHoverExit : MonoBehaviour, IPointerExitHandler
{
   
    [SerializeField] GameObject HowerExit;
    public void OnPointerExit(PointerEventData eventData)
    {


        HowerExit.SetActive(false) ;
    }
}
