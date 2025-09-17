using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class PrivacyPolicyButton : MonoBehaviour
{
    [SerializeField]
    string privacyPolicyLink;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => 
        { 
            Application.OpenURL(privacyPolicyLink); 
        });
    }
}
