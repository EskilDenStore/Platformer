using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    TextMeshProUGUI text;
    float time;
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        TimeSpan convertTime = TimeSpan.FromSeconds(time);
        text.text = "";
        if (convertTime.Minutes >= 1)
        {
            text.text += convertTime.Minutes + ":";
        }
        text.text += convertTime.Seconds.ToString() + ".";
        text.text += convertTime.Milliseconds.ToString();
    }
}
