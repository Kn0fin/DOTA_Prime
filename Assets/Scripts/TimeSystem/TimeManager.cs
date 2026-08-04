using System;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour, ITimeProvider   
{
    [SerializeField] private int _cycleDuration = 60;

    [SerializeField] private float _offset = -10f;

    private static TimeManager _instance;

    public static TimeManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("TimeManager");
                _instance = go.AddComponent<TimeManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }



    public void GetCurrentTime(out int minutes, out int seconds)
    {
        float _totalSecondsFloat = Time.time + _offset;
        int _totalSeconds = Mathf.FloorToInt(_totalSecondsFloat);

        if (_totalSeconds < 0)
        {
            minutes = 0;
            seconds = _totalSeconds;
        }
        else 
        {
            minutes = _totalSeconds / 60;
            seconds = _totalSeconds % 60;
        }
    }
    public float Offset => _offset;
}
