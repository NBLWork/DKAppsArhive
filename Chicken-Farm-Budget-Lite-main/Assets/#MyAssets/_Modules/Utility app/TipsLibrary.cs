using UnityEngine;

public class TipsLibrary : MonoBehaviour
{
    [SerializeField]
    LibraryTipPanel libraryTipPanelPrefab;

    void Start()
    {
        foreach (var tip in FarmTip.tips)
        {
            var tipPanel = Instantiate(libraryTipPanelPrefab, transform);
            tipPanel.SetTip(tip);
        }
    }
}
