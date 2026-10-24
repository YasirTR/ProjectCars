using UnityEngine;
using System.IO;
public class Save : MonoBehaviour
{
    string saveFilePath;
    [System.Serializable]
    public class CarStatsData
    {
        public float maxSpeed, torque, grip, turbo, health1, health2, health3, health4, Gas;
        public Part maxSpeedPot, torquePot, healthPot, gripPot, turboPot;
        public int Gold, carNumber;


    }

    public class carCount
    {
        public int Count;
    }
    public int GetCarCount()
    {
        string path = $"car_count.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            carCount count = JsonUtility.FromJson<carCount>(json);
            
            return count.Count; // 
        }

        return 0;
    }
    void Awake()
    {
        
        //int slot = GameManager.Instance.car.carNumber;
       
        string savePath = $"car_save_slot_{0}.json";
        saveFilePath = Path.Combine(Application.persistentDataPath, savePath);


    }  
    public void SaveCar(Stats stat)
    {
        CarStatsData save = new CarStatsData();
        save.Gas = stat.Gas;
        save.maxSpeed = stat.maxSpeed;
        save.torque = stat.torque;
        save.grip = stat.grip;
        save.turbo = stat.turbo;
        save.health1 = stat.health1;
        save.health2 = stat.health2;
        save.health3 = stat.health3;
        save.health4 = stat.health4;

        save.maxSpeedPot = stat.maxSpeedPot;
        save.torquePot = stat.torquePot;
        save.healthPot = stat.healthPot;
        save.gripPot = stat.gripPot;
        save.turboPot = stat.turboPot;
        save.Gold = GameManager.Instance.Gold;
        string json = JsonUtility.ToJson(save, true);

        File.WriteAllText(saveFilePath, json);
        Debug.Log("Veri kaydedildi: " + saveFilePath);
    }
    
    public Stats Loadcar(Stats stat)
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            CarStatsData save = JsonUtility.FromJson<CarStatsData>(json);

            // Geri yükleme atamaları:
            stat.Gas = save.Gas;
            stat.maxSpeed = save.maxSpeed;
            stat.torque = save.torque;
            stat.grip = save.grip;
            stat.turbo = save.turbo;
            stat.health1 = save.health1;
            stat.health2 = save.health2;
            stat.health3 = save.health3;
            stat.health4 = save.health4;

            stat.maxSpeedPot = save.maxSpeedPot;
            stat.torquePot = save.torquePot;
            stat.healthPot = save.healthPot;
            stat.gripPot = save.gripPot;
            stat.turboPot = save.turboPot;
            GameManager.Instance.Gold = save.Gold;
            Debug.Log("Veriler başarıyla yüklendi!");
        }
        else
        {
            Debug.LogWarning("Kayıt dosyası bulunamadı.");
        }
        return stat;
    }
}
