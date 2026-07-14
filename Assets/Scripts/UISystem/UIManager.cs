using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timeText;
    private void Update()
    {
        if (_timeText == null) return;
        TimeManager.Instance.GetCurrentTime(out int min, out int sec);
        _timeText.text = $"{min:00}:{sec:00}";
    }

}
