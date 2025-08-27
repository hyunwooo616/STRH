using System;
using UnityEngine;
using UnityEngine.UI;

public class CannotSlide : MonoBehaviour
{
    private void Start()
    {
        NewGameManager.Instance.OnPressedDrawButton += SlideReset;
    }

    private void SlideReset()
    {
        GetComponent<Slider>().value = 0;
    }
}
