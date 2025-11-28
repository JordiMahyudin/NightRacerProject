using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject m_menu;
    [SerializeField] private GameObject m_options;
    [SerializeField] private GameObject Credits;

    // Start is called before the first frame update
    private void Awake()
    {
        m_options.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void Options()
    {
        m_menu.SetActive(false);
        m_options.SetActive(true);
        Credits.SetActive(true);
    }

    public void Back()
    {
        m_menu.SetActive(true);
        m_options.SetActive(false);
        Credits.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }

}
