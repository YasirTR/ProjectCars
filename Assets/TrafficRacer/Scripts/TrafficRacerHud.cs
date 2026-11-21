using TMPro;
using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public sealed class TrafficRacerHud : MonoBehaviour
    {
        public TrafficRacerGame game;
        public Stats stats;
        public TMP_Text speedLabel, distanceLabel, finalDistanceLabelWin,finalDistanceLabellose;
        public GameObject gameOverPanel,gameWonpanel;
        public UnityEngine.UI.Button restartButton;
        public GameObject keyboardHint;
        public float maxspeed, torque;
        void Start()
        {
            if (keyboardHint != null) keyboardHint.SetActive(!Application.isMobilePlatform);
            maxspeed = stats.maxSpeed;
            torque = stats.torque;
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
            stats.torque = torque;
            stats.maxSpeed = maxspeed;
            gameOverPanel.SetActive(show);
            int minPot = Mathf.Min((int)Mathf.Round((float)game.Distance /1600f), 3);
            int minPot2 = Mathf.Min((int)Mathf.Round((float)game.Distance / 400f), 10);
          
            game.player.GetComponent<Stats>().AddPot("Speed", minPot);
            game.player.GetComponent<Stats>().AddPot("Torque", minPot2);
          
            if (show) finalDistanceLabellose.SetText("Mesafe: {0:0} m", (float)game.Distance);

            if (show) finalDistanceLabelWin.SetText("Mesafe: {0:0} m", (float)game.Distance);
            if (minPot >= 1) finalDistanceLabellose.text += "\nMaxSpeed +" +minPot;
            if (minPot2 >= 1) finalDistanceLabellose.text += "\nTorque +"+minPot2;
            stats.gameObject.GetComponent<Save>().SaveCar(stats);
        }
        
         public void ShowGameWon(bool show)
        {
            gameWonpanel.SetActive(show);
              int minPot = Mathf.Min((int)Mathf.Round((float)game.Distance / 1600f), 10);
            game.player.GetComponent<Stats>().AddPot("Torque", minPot);
            stats.gameObject.GetComponent<Save>().SaveCar(stats);
               Debug.Log("ğylğpığ");
            if (show) finalDistanceLabelWin.SetText("Mesafe: {0:0} m", (float)game.Distance);
            
        }
    }
}
