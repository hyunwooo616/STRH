using UnityEngine;

namespace Code.RSF
{
    public class ShowBetting : MonoBehaviour
    {
        public GameCicle _gameCicle;
        public GameObject _pan;
        private void Start()
        {
            _gameCicle.DrawCards += Show;
            _gameCicle.ShowEveryCard += Hide;
        }


        private void Show()
        {
            _pan.SetActive(true);
        }
        private void Hide()
        {
            _pan.SetActive(false);
        }
    }

}
