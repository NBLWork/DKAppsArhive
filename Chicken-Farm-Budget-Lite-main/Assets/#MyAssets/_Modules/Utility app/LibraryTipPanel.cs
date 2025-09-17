using TMPro;
using UnityEngine;

public class LibraryTipPanel : MonoBehaviour
{
    public void SetTip(string tipText)
    {
        GetComponentInChildren<TMP_Text>().text = tipText;
    }
}
