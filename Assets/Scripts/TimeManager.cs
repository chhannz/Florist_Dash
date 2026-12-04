using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [SerializeField] private float realSecondsPerHour = 20f;

    [SerializeField] private int startHour = 8;
    [SerializeField] private int closeHour = 16;

    [SerializeField] private TextMeshProUGUI clockText;
    [SerializeField] private Image clockImage;
    [SerializeField] private Sprite[] clockSprites;
    [SerializeField] private Sprite closedClockSprite;
    [SerializeField] private GameObject dayEndPanel;
    [SerializeField] private TextMeshProUGUI statsText;

    private float timer = 0f;
    private int currentHour;
    private bool isDayEnded = false;
    public bool isClosingTime = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHour = startHour;
        dayEndPanel.SetActive(false);
        UpdateClockUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDayEnded || isClosingTime) return; 
        timer += Time.deltaTime;

        if (timer >= realSecondsPerHour)
        {
            timer = 0f;
            currentHour++;
            UpdateClockUI();
            if (currentHour >= closeHour && !isClosingTime)
            {
                isClosingTime = true;
                OrderManager.Instance.isStoreOpen = false;
                StartCoroutine(ChangeClockToGray(10f));
            }
        }
    }

    private void UpdateClockUI()
    {
        //if (clockText != null)
        //{
            //clockText.text = currentHour.ToString("00")+":00";
        //}
        if (clockImage != null && clockSprites.Length > 0)
        {
            int index = currentHour - startHour;
            if (index >= 0 && index < clockSprites.Length)
            {
                clockImage.sprite = clockSprites[index];
            }
        }
    }

    public void EndDay()
    {
        isDayEnded = true;
        OrderManager.Instance.isStoreOpen = false;
        if (closedClockSprite != null && clockImage != null)
        {
            clockImage.sprite = closedClockSprite;
        }
        int totalBenar = OrderManager.Instance.correctOrdersCount;
        int totalUang = MoneyManager.Instance.GetCurrentMoney();
        statsText.text = "Orders Completed : " + totalBenar + "\n" 
            + "Petals Earned : " + totalUang + "\n" 
            + "Score : ";
        dayEndPanel.SetActive(true);
    }

    private IEnumerator ChangeClockToGray(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (closedClockSprite != null && clockImage != null)
        {
            clockImage.sprite = closedClockSprite;
        }
    }
    
    public void ContinueGame()
    {
        // Sementara restart scene yang aktif dulu
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Nanti kalau sudah ada level selanjutnya, cukup hapus baris di atas 
        // dan aktifkan salah satu baris di bawah ini:
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        // SceneManager.LoadScene("NamaSceneLevel2");
    }
}
