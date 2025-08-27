using System;
using UnityEngine;
using UnityEngine.UI;

public class CannotBetting : MonoBehaviour
{
    [SerializeField] int _limit;
    private void Start()
    {
        NewGameManager.Instance.OnPressedDrawButton += SetLimit;
    }

    private void SetLimit()
    {
        if (PlayerData.Instance.currentMoney < _limit) GetComponent<Button>().interactable = false;
        else GetComponent<Button>().interactable = true;
    }
}
