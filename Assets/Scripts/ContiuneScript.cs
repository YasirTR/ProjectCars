using System;
using UnityEngine;
using UnityEngine.Assertions.Comparers;

namespace CarsTrainer.TrafficRacer
{
    public class ContiuneScript : MonoBehaviour
    {
        public DateTime a;
        void Start()
        {
           
        }

        // Update is called once per frame
        public float PassedTime(string name)
        {
            DateTime oldTime = LoadTime(name);
            DateTime now = DateTime.Now;

           TimeSpan difference = now - oldTime;
            return (float)difference.TotalMinutes;
        }
        public void SaveTime(string name)
        {
            a = DateTime.Now;
            long Date = a.ToBinary();
            PlayerPrefs.SetString(name, Date.ToString());
            PlayerPrefs.Save();


        }

        public DateTime LoadTime(string name)
        {

            if (!PlayerPrefs.HasKey(name))
                return DateTime.Now;

            string savedStr = PlayerPrefs.GetString(name);
            if (long.TryParse(savedStr, out long binaryData))
            {
                return DateTime.FromBinary(binaryData);
            }

            return DateTime.Now;

        }
    }
}
