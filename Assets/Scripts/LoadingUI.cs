using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingUI : MonoBehaviour
{
    [SerializeField]
    private Image progessValue;

    [SerializeField]
    private TextMeshProUGUI progessText;

    [SerializeField]
    private GameObject progessBar;

    [SerializeField]
    private TextMeshProUGUI progressDesc;

    private float m_Max;

    public void InitProgress(float max, string desc)
    {
        m_Max = max;
        progessBar.SetActive(true);
        progressDesc.gameObject.SetActive(true);
        progressDesc.text = desc;
        progessValue.fillAmount = max > 0 ? 0 : 100;
        progessText.gameObject.SetActive(max > 0);
    }

    public void UpdateProgress(float progress)
    {
        progessValue.fillAmount = progress / m_Max;
        progessText.text = string.Format("{0:0}%", progessValue.fillAmount * 100);
    }
}
