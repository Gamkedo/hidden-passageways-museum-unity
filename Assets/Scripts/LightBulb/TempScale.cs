using System;
using TMPro;
using UnityEngine;

public class TempScale : MonoBehaviour
{
    private float currentTemp = 0;
    private int maxTemp = 10;
    [SerializeField] private float speed = 1;
    [SerializeField] private Bulb bulb;
    [SerializeField] private TextMeshPro tempScaleText;


    private void Update()
    {
        if(bulb.IsBulbOn())
        {
        currentTemp += speed * Time.deltaTime;
        }
        else
            currentTemp -= speed * Time.deltaTime;

        currentTemp =  Mathf.Clamp(currentTemp, 0, maxTemp);
        tempScaleText . text = "Temp Scale " + Convert.ToInt16( currentTemp) .ToString() + "/10";
    }
}
