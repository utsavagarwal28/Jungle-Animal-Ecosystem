using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EventDebuggers : MonoBehaviour
{
    public static EventDebuggers Instance;

    [SerializeField] private TextMeshProUGUI EventTextPrefab;
    [SerializeField] private int messageDelayDuration = 10;


    private void Awake()
    {
        #region Instance
        if (Instance == null)
        {
            Instance = this;
        }
        #endregion
        RemoveAllChildren(this.transform);
    }
    private void Start()
    {
        GameClock.Instance.TimeZoneChanged.AddListener(StartMessageCoroutine);
    }
    void RemoveAllChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }


    #region Add Event Text Message
    public void StartMessageCoroutine(string message)
    {
        StartCoroutine(AddMessage(message));
        Debug.Log(message);
    }
    IEnumerator AddMessage(string message)
    {
        TextMeshProUGUI eventText = Instantiate(EventTextPrefab, this.transform, false);
        eventText.text = message;
        LayoutRebuilder.ForceRebuildLayoutImmediate(eventText.GetComponentInParent<RectTransform>());

        yield return new WaitForSeconds(messageDelayDuration);

        Destroy(eventText.gameObject);

    }
    #endregion
}
