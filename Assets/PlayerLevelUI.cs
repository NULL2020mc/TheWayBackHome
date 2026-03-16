using System;
using TMPro;
using UnityEngine;

public class UpdateTextFromDataProvider : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI textMesh;
    private String lastMessage = GlobalDataManager.currentLevel.ToString();

    private void Awake()
    {
        textMesh.text = lastMessage;
    }

    private void Update()
    {
        
        lastMessage = GlobalDataManager.currentLevel.ToString();
        textMesh.text = lastMessage;
    }
}