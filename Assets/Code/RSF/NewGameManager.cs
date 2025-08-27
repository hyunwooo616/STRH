using Code.RSF;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameManager : MonoBehaviour
{
    public event Action OnPressedDrawButton;
    public event Action OnPressedBettingButton;
    public event Action OnPressedDealButton;
    public event Action OnPressedResetButton;
    public static NewGameManager Instance { get; private set; }

    public GameObject _gmaEnd;
    public Button _deal;
    public Button _draw;
    public HandRankings _rankings;

    public TextMeshProUGUI _result;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }
    private void Start()
    {
        _deal.interactable = false;
        OnPressedDealButton += GmaEndShow;
        OnPressedResetButton += CannotDraw;
    }


    public void OnPressDrawButton()
    {
        OnPressedDrawButton.Invoke();
    }
    public void OnPressBettingButton()
    {
        OnPressedBettingButton.Invoke();
        _deal.interactable = true;
        _rankings.UpdateHandRanking();
        HandRankingUpdate();
    }
    public void OnPressDealButtion()
    {
        OnPressedDealButton.Invoke();
        _deal.interactable = false;
    }
    public void OnPressResetButton()
    {
        OnPressedResetButton.Invoke();
        _result.text = null;
    }
    private void GmaEndShow()
    {
        _gmaEnd.SetActive(true);
    }

    public void HandRankingUpdate()
    {        
        _result.text = "Hand: " + _rankings.currentHandRanking;
    }

    void CannotDraw()
    {
        if(PlayerData.Instance.currentMoney==0) _draw.interactable = false;
    }

}
