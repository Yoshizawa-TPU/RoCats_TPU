using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VolumeSelection : MonoBehaviour
{
    //[SerializeField] private Button backButton;
    [SerializeField] private Image[] v_Handles;
    [SerializeField] private Slider[] v_Sliders;
    private int Index = 0;

    //ジョイコン操作追加
    private static readonly Joycon.Button[] m_buttons =
        Enum.GetValues(typeof(Joycon.Button)) as Joycon.Button[];

    private List<Joycon> m_joycons;
    private Joycon m_joyconL;
    private Joycon m_joyconR;
    private Joycon.Button? m_pressedButtonL;
    private Joycon.Button? m_pressedButtonR;
    float[] m_stickL;
    float[] m_stickR;

    bool m_stickFlag = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FadeManager.Instance.FadeIn(2f);
        if (v_Handles.Length > 0)
        {
            SelectButton(0, v_Handles);
        }

        m_joycons = JoyconManager.Instance.j;

        if (m_joycons == null || m_joycons.Count <= 0) return;

        m_joyconL = m_joycons.Find(c => c.isLeft);
        m_joyconR = m_joycons.Find(c => !c.isLeft);
    }

    // Update is called once per frame
    void Update()
    {
        m_pressedButtonL = null;
        m_pressedButtonR = null;

        if (m_joycons == null || m_joycons.Count <= 0) return;

        foreach (var button in m_buttons)
        {
            if (m_joyconL.GetButton(button))
            {
                m_pressedButtonL = button;
            }
            if (m_joyconR.GetButton(button))
            {
                m_pressedButtonR = button;
            }
        }
        m_stickL = m_joyconL.GetStick();//左右：m_stickL[0],上下：m_stickL[1]
        m_stickR = m_joyconR.GetStick();//左右：m_stickR[0],上下：m_stickR[1]

        if (m_stickL[1] == 0 && m_stickL[0]==0)
        {
            m_stickFlag = false;
        }
        //上キー操作
        if (Input.GetKeyDown(KeyCode.UpArrow) || (m_stickL[1] > 0.5 && !m_stickFlag))
        {
            Index--;
            if (Index < 0) Index = v_Handles.Length - 1;
            SelectButton(Index, v_Handles);

            m_stickFlag = true;
        }


        //下キー操作
        if (Input.GetKeyDown(KeyCode.DownArrow) || (m_stickL[1] < -0.5 && !m_stickFlag))
        {
            Index++;
            if (Index >= v_Handles.Length) Index = 0;
            SelectButton(Index, v_Handles);

            m_stickFlag = true;
        }

        if ((m_stickL[0] > 0.5 && !m_stickFlag))
        {
            v_Sliders[Index].value += 1;
            m_stickFlag = true;
        }
        if ((m_stickL[0] < -0.5 && !m_stickFlag))
        {
            v_Sliders[Index].value -= 1;
            m_stickFlag = true;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || m_pressedButtonR == Joycon.Button.DPAD_DOWN)
        {
            //BackStartScenes();
            //SceneLoader.Instance.LoadScene("StartScenes");
            LoadingUI.Instance.LoadSceneBth("StartScenes");
        }
    }
    public void SelectButton(int index, Image[] selectHandle)
    {
        
        EventSystem.current.SetSelectedGameObject(selectHandle[index].gameObject);

        foreach (Image btn in selectHandle)
        {
            //Debug.Log("Child name: " + btn.name);
            btn.GetComponent<Image>().color = Color.white;
        }

        selectHandle[index].GetComponent<Image>().color = Color.red;
    }
    public void BackStartScenes()
    {
        StartCoroutine(OnVolumeButtonFade());
    }
    private IEnumerator OnVolumeButtonFade()
    {
        FadeManager.Instance.FadeOut(0.3f);
        yield return new WaitForSeconds(0.5f);
        SceneLoader.Instance.LoadScene("StartScenes");
    }
}
