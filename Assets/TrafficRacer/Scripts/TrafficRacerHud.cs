using TMPro;
using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public sealed class TrafficRacerHud : MonoBehaviour
    {
        public TrafficRacerGame game;
        public TMP_Text speedLabel, distanceLabel, finalDistanceLabel;
        public GameObject gameOverPanel,gameWonpanel;
        public UnityEngine.UI.Button restartButton;
        public TouchDrivingControls touchControls;
        public GameObject keyboardHint;
        void Start()
        {
            if (keyboardHint != null) keyboardHint.SetActive(!Application.isMobilePlatform);
        }
        void OnEnable() => restartButton.onClick.AddListener(game.RestartRun);
        void OnDisable() => restartButton.onClick.RemoveListener(game.RestartRun);
        void Update()
        {
            speedLabel.SetText("{0:0} km/h", game.player.Speed * 3.6f);
            distanceLabel.SetText("{0:0} m", (float)game.Distance);
        }
        public void ShowGameOver(bool show)
        {
            gameOverPanel.SetActive(show);
            game.player.GetComponent<Stats>().AddPot("Speed", (int)Mathf.Round((float)game.Distance / 1000f));

            if (touchControls != null) touchControls.gameObject.SetActive(!show);
            if (show) finalDistanceLabel.SetText("Mesafe: {0:0} m", (float)game.Distance);

        }
        
         public void ShowGameWon(bool show)
        {
            gameWonpanel.SetActive(show);
            game.player.GetComponent<Stats>().AddPot("Grip", (int)Mathf.Round((float)game.Distance / 1000f));
           
            if (touchControls != null) touchControls.gameObject.SetActive(!show);
            if (show) finalDistanceLabel.SetText("Mesafe: {0:0} m", (float)game.Distance);
            
        }
    }
}
