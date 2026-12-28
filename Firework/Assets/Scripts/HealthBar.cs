using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image shield;
    [SerializeField] private GameObject[] hitpoints;

    public void SetName(string name)
    {
        nameText.text = name;
    }
    public void SetShield(bool shieldEnabled)
    {
        if(shieldEnabled)
        {
            shield.color = Color.white;
        }
        else
        {
            shield.color = Color.black;
        }
    }

    public void SetHitpoints(int hitpointsCount)
    {
        for (int i = 0; i < hitpoints.Length; i++)
        {
            if (i < hitpointsCount)
            {
                hitpoints[i].SetActive(true);
            }
            else
            {
                hitpoints[i].SetActive(false);
            }
        }
    }
}
