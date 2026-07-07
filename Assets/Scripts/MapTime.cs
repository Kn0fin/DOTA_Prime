using UnityEngine;
using TMPro;

public class MapTime : MonoBehaviour
{
    [SerializeField] private float _mapSeconds;
    [SerializeField] private float _mapMinutes;

    private bool _bIsGameEnded;

    [SerializeField] private TextMeshProUGUI _timerText;

    private void Awake()
    { 
        _bIsGameEnded = false;
    }
    private void Update()
    {
        _mapSeconds += Time.deltaTime;
        if (_mapSeconds >= 60)
        {
            _mapMinutes++;
            _mapSeconds -= 60f;
        }
            _timerText.text = string.Format("{0:00}:{1:00}", _mapMinutes, _mapSeconds);               
    }
}
