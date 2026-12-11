using UnityEngine;
using System.IO;
using CarsTrainer.TrafficRacer;
public class Save : MonoBehaviour
{
    public string saveFilePath;
    [System.Serializable]
    public class CarStatsData
    {
        public float maxSpeed, torque, grip, turbo, Gas;
        public float[] health;
        public Part maxSpeedPot, torquePot, healthPot, gripPot, turboPot;
        public int Gold, isBought;


    }
    public Stats firstCarStats;

    public ContiuneScript contiune;

    void Awake()
    {
        UpdatePath();

    }  
    public void UpdatePath()
    {
         int slot = GameManager.Instance.car.carNumber;

        string savePath = $"car_save_slot_{slot}.json";
        saveFilePath = Path.Combine(Application.persistentDataPath, savePath);
    }
    public void SaveCar(Stats stat)
    {
        UpdatePath();
        CarStatsData save = new CarStatsData();
        save.Gas = stat.Gas;
        save.maxSpeed = stat.maxSpeed;
        save.torque = stat.torque;
        save.grip = stat.grip;
        save.turbo = stat.turbo;
        save.health = stat.health;
        save.isBought = GameManager.Instance.car.isBought;

        save.maxSpeedPot = stat.maxSpeedPot;
        save.torquePot = stat.torquePot;
        save.healthPot = stat.healthPot;
        save.gripPot = stat.gripPot;
        save.turboPot = stat.turboPot;
        save.Gold = GameManager.Instance.Gold;
        string json = JsonUtility.ToJson(save, true);
        contiune.SaveTime("Gas");
        if(stat. GetComponent<CarsMovement>().atGarage)
        {
            contiune.SaveTime("Repair");

        }

        File.WriteAllText(saveFilePath, json);
        Debug.Log("Veri kaydedildi: " + saveFilePath);
    }

    public Stats Loadcar(Stats stat)
    {
        UpdatePath();

        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            CarStatsData save = JsonUtility.FromJson<CarStatsData>(json);
            float g = contiune.PassedTime("Gas");

            float R = contiune.PassedTime("Repair");

            stat.Gas = save.Gas;
            stat.maxSpeed = save.maxSpeed;
            stat.torque = save.torque;
            stat.grip = save.grip;
            stat.turbo = save.turbo;
            stat.health = save.health;

            stat.maxSpeedPot = save.maxSpeedPot;
            stat.torquePot = save.torquePot;
            stat.healthPot = save.healthPot;
            stat.gripPot = save.gripPot;
            stat.turboPot = save.turboPot;

            stat.Gas += g / 2;
            stat.health[0] += R;
            stat.health[1] += R;
            stat.health[2] += R;
            stat.health[3] += R;
            stat.Gas = Mathf.Clamp(stat.Gas, 0, 50);
            stat.setStats();
            GameManager.Instance.Gold = save.Gold;
            GameManager.Instance.car.isBought = save.isBought;
            Debug.Log("Veriler başarıyla yüklendi!");
        }
        else
        {


            stat.Gas = firstCarStats.Gas;
            stat.maxSpeed = firstCarStats.maxSpeed;
            stat.torque = firstCarStats.torque;
            stat.grip = firstCarStats.grip;
            stat.turbo = firstCarStats.turbo;
            stat.health = firstCarStats.health;

            stat.maxSpeedPot = firstCarStats.maxSpeedPot;
            stat.torquePot = firstCarStats.torquePot;
            stat.healthPot = firstCarStats.healthPot;
            stat.gripPot = firstCarStats.gripPot;
            stat.turboPot = firstCarStats.turboPot;

            stat.Gas = 50;
            stat.health[0] = firstCarStats.healthPot.pot;
            stat.health[1] = firstCarStats.healthPot.pot;
            stat.health[2] = firstCarStats.healthPot.pot;
            stat.health[3] = firstCarStats.healthPot.pot;
            stat.setStats();
        }
        return stat;
    }
    public void saveBought()
    {
    }
}
