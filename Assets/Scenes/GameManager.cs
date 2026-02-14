using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private RectTransform RT;
    public GameObject[] PaintingPanel;
    //0: Painting A
    //1: Painting B
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PaintingBtn(int i) // if you click on a specific painting, activate the panel that allows you to restore it 
    {
        RT = PaintingPanel[i].GetComponent<RectTransform>();
        PaintingPanel[i].gameObject.SetActive(true);
    }
    public void ExitRestore(int i) // If a file is open rn, and i press the x button, i close this current panel 
    { 
        PaintingPanel[i].gameObject.SetActive(false);
    }
}
