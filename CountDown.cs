using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Diagnostics;
using System;

public class CountDown : MonoBehaviour
{
    Stopwatch m_timer;
    //alle objects die nodig zijn
    public TextMeshProUGUI m_timertext;
    public TextMeshProUGUI m_countdown;
    public float time;
    [SerializeField] private bool halfway;
    private List<TimeSpan> laptimes;
    [SerializeField] private int wantedlaps = 3;
    public GameObject nextlvl;
    private PlayerMovement movement;

    // Start is called before the first frame update
    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        movement.speed = 0f;
        laptimes = new List<TimeSpan>();
        //hier wordt de coroutine gestart
        m_timer = new Stopwatch();
        halfway = false;
        StartCoroutine(StartCountDown());
    }

    // Update is called once per frame
    void Update()
    {
        //dit zorgt ervoor dat de time en lap onder elkaar komt te staan
        string s = "";
        for (int i = 0; i < laptimes.Count; i++)
        {
            s = s + "lap "+ (i + 1) + ": " + string.Format($"{laptimes[i].Minutes}:{laptimes[i].Seconds:00}:{laptimes[i].Milliseconds:000}\n");
        }

        s = s + "lap " + (laptimes.Count + 1) + ": " + string.Format($"{m_timer.Elapsed.Minutes}:{m_timer.Elapsed.Seconds:00}:{m_timer.Elapsed.Milliseconds:000}");
        m_timertext.text = s;

    }

    IEnumerator StartCountDown()
    {
        //hier wordt de countdown gemaakt en de timer gestart
        m_countdown.text = string.Format("3");
        yield return new WaitForSeconds(1);
        m_countdown.text = string.Format("2");
        yield return new WaitForSeconds(1);
        m_countdown.text = string.Format("1");
        yield return new WaitForSeconds(1);
        m_countdown.text = string.Format("Go");
        StartTimer();
        movement.speed = 16f;
        yield return new WaitForSeconds(1);
        m_countdown.text = string.Format("");
    }

    void StartTimer()
    {
        m_timer.Start();
    }

    void NextLap()
    {
        //m_timer.Stop();
        laptimes.Add(m_timer.Elapsed);
        m_timer.Restart();
        CheckLapsComplete();     
    }

    public void CheckLapsComplete()
    {
        //brengt de player bij de gewilde laps naar een menu
        if (laptimes.Count >= wantedlaps)
        {
            
            nextlvl.SetActive(true);
            movement.speed = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Half"))
        {
            halfway = true;
        }

        if (other.CompareTag("Finish") && halfway == true)
        {
            halfway = false;
            NextLap();

        }
    }


}
