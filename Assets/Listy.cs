using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Listy : MonoBehaviour
{


    // Start is called before the first frame update
    void Start()
    {
        List<int> dane = new List<int> { 1, 2, 3, 2, 1, 2, 1, 2, 2 };
        List<int> jedynki = new List<int>();
        List<int> dwojki = new List<int>();
        List<int> trojki = new List<int>();


        List<int> tmpdane = new List<int>(dane);
        tmpdane.ForEach((i) =>
        {
            

            switch (i)
            {
                case 1:
                    dane.Remove(i);
                    jedynki.Add(i);
                    break;
                case 2:
                    dane.Remove(i);
                    dwojki.Add(i);
                    break;
                case 3:
                    dane.Remove(i);
                    trojki.Add(i);
                    break;
            }
        });
               
            Debug.Log("Test");
            Debug.Log(dane.Count);
        tmpdane.Clear();
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
