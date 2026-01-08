using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;

public enum GameSpeed { slow, normal, fast }
public enum TimeZone { Morning, Day, Evening, Night }

public class GameClock : MonoBehaviour
{
    public static GameClock Instance;

    [Header("Time")]
    public int minutes;
    public int hours;
    public int days;
    public int totalMinutes;

    [Header("UI")]
    [SerializeField] private Button reduceButton;
    [SerializeField] private TextMeshProUGUI gameSpeedText;
    [SerializeField] private Button increaseButton;

    [Header("Extra")]
    [SerializeField] private GameObject directionalLight;
    [SerializeField] private GameSpeed speed;
    public int simulationMultiplier { get; private set; }
    public TimeZone currentTimeZone;
    public TimeZone previousTimeZone;

    [Header("Events")]
    public UnityEvent<string> TimeZoneChanged;
    public UnityEvent ClockTick;
    public UnityEvent<int> ClockHour;

    private void Awake()
    {
        #region Instance
        if (Instance == null)
        {
            Instance = this;
        }
        #endregion
    }

    void Start()
    {
        minutes = 0;
        hours = 0;
        days = 0;
        speed = GameSpeed.normal;
        currentTimeZone = TimeZone.Night;
        previousTimeZone = TimeZone.Night;
        StartCoroutine(ClockCycle());
    }
    void Update()
    {
        switch (speed)
        {
            case GameSpeed.slow:
                simulationMultiplier = 1;
                break;

            case GameSpeed.fast:
                simulationMultiplier = 4;
                break;

            case GameSpeed.normal:
            default:
                simulationMultiplier = 2;
                break;
        }
        totalMinutes = hours * 60 + minutes;
        RotateSunlight();
        SetTimeZone();
    }

    private void LateUpdate()
    {
        if (previousTimeZone != currentTimeZone)
        {
            TimeZoneChanged.Invoke(currentTimeZone.ToString());
            previousTimeZone = currentTimeZone;
        }
    }

    IEnumerator ClockCycle()
    {
        while (true)
        {
            minutes += simulationMultiplier;

            if (minutes >= 60)
            {
                int temp = minutes / 60;
                hours += temp;
                minutes -= temp * 60;
            }
            if (hours >= 24)
            {
                int temp = hours / 24;
                days += temp;
                hours -= temp * 24;
            }

            ClockTick.Invoke();
            ClockHourEvent();
            yield return new WaitForSeconds(1f);
        }
    }

    void ClockHourEvent()
    {
        for (int i = 0; i < simulationMultiplier - 1; i++)
            if (minutes == i)
                ClockHour.Invoke(hours);
    }

    void SetTimeZone()
    {
        if (totalMinutes < 300 || totalMinutes >= 1380)
            currentTimeZone = TimeZone.Night;
        if (totalMinutes >= 300 && totalMinutes < 660)
            currentTimeZone = TimeZone.Morning;
        if (totalMinutes >= 660 && totalMinutes < 1020)
            currentTimeZone = TimeZone.Day;
        if (totalMinutes >= 1020 && totalMinutes < 1380)
            currentTimeZone = TimeZone.Evening;

    }

    void RotateSunlight()
    {
        directionalLight.transform.rotation = Quaternion.Euler(new Vector3Int(Mathf.FloorToInt(totalMinutes * 0.25f - 90), 0, 0));
    }

    #region GameSpeed
    public void ReduceSpeed()
    {
        if (speed == GameSpeed.fast)
        {
            speed = GameSpeed.normal;
            GameSpeedUI("Normal");
            increaseButton.gameObject.SetActive(true);
        }
        else
        {
            speed = GameSpeed.slow;
            GameSpeedUI("Slow");
            reduceButton.gameObject.SetActive(false);
        }
    }

    void GameSpeedUI(string speed)
    {
        gameSpeedText.text = speed;
    }

    public void IncreaseSpeed()
    {
        if (speed == GameSpeed.slow)
        {
            speed = GameSpeed.normal;
            GameSpeedUI("Normal");
            reduceButton.gameObject.SetActive(true);
        }
        else
        {
            speed = GameSpeed.fast;
            GameSpeedUI("Fast");
            increaseButton.gameObject.SetActive(false);
        }
    }
    #endregion
}
