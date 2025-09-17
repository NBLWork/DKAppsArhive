using UnityEngine;
using TMPro;

public class FarmTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tmp_text;

    public static string[] tips = new string[]
    {
        "Feed your chickens early to increase egg production.",
        "Clean the coop regularly to keep hens healthy.",
        "Track feed costs to optimize your budget.",
        "Collect eggs daily to prevent breakage.",
        "Check for signs of illness in your flock.",
        "Provide fresh water at all times.",
        "Use natural light to improve laying rates.",
        "Keep predators away with secure fencing.",
        "Buy feed in bulk to reduce expenses.",
        "Sell eggs directly to increase profit margins.",
        "Separate sick hens from the flock immediately.",
        "Record all farm expenses and income daily.",
        "Use straw bedding to keep the coop warm.",
        "Monitor chicken weight to track health.",
        "Stay consistent with feeding schedules."
    };

    void Start()
    {
        if (tmp_text != null && tips.Length > 0)
        {
            int randomIndex = Random.Range(0, tips.Length);
            tmp_text.text = "Tip: " + tips[randomIndex];
        }
        else
        {
            Debug.LogWarning("TMP Text or tips list not set.");
        }
    }
}