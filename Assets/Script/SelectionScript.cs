using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectionScript : MonoBehaviour
{
    public Button[] buttons;
    //public Button[] volumeSettingButtons;
    private int Index = 0;
    private int canvasNum;//どのcanvasか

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
        if (buttons.Length > 0)
        {
            SelectButton(0, buttons);
        }
        canvasNum = 0;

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

        if (m_stickL[1] == 0)
        {
            m_stickFlag = false;
        }


        if (canvasNum == 0)
        {
            StartCanvas();
        }
        //if (canvasNum == 1)
        //{
        //    VolumeSetting();
        //}

    }
    public void SelectStart()
    {
        canvasNum = 0;
        SelectButton(0, buttons);
    }
    //public void SelectVolumeSetting()
    //{
    //    Index = 0;
    //    canvasNum = 1;
    //    SelectButton(0, volumeSettingButtons);
    //}
    private void StartCanvas()
    {
        //上キー操作
        if (Input.GetKeyDown(KeyCode.UpArrow) || (m_stickL[1] > 0.5 && !m_stickFlag))
        {
            Index--;
            if (Index < 0) Index = buttons.Length - 1;
            SelectButton(Index, buttons);

            m_stickFlag = true;
        }


        //下キー操作
        if (Input.GetKeyDown(KeyCode.DownArrow) || (m_stickL[1] < -0.5 && !m_stickFlag))
        {
            Index++;
            if (Index >= buttons.Length) Index = 0;
            SelectButton(Index, buttons);

            m_stickFlag = true;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)||m_pressedButtonR==Joycon.Button.DPAD_RIGHT)
        {
            buttons[Index].onClick.Invoke();
        }
    }
    //private void VolumeSetting()
    //{
    //    //上キー操作
    //    if (Input.GetKeyDown(KeyCode.UpArrow) || (m_stickL[1] > 0.5 && !m_stickFlag))
    //    {
    //        Index--;
    //        if (Index < 0) Index = volumeSettingButtons.Length - 1;
    //        SelectButton(Index, volumeSettingButtons);

    //        m_stickFlag = true;
    //    }


    //    //下キー操作
    //    if (Input.GetKeyDown(KeyCode.DownArrow) || (m_stickL[1] < -0.5 && !m_stickFlag))
    //    {
    //        Index++;
    //        if (Index >= volumeSettingButtons.Length) Index = 0;
    //        SelectButton(Index, volumeSettingButtons);

    //        m_stickFlag = true;
    //    }

    //    if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || m_pressedButtonR == Joycon.Button.DPAD_RIGHT)
    //    {
    //        volumeSettingButtons[Index].onClick.Invoke();
    //    }
    //}
   

    public void SelectButton(int index, Button[] selectButton)
    {
        EventSystem.current.SetSelectedGameObject(selectButton[index].gameObject);

        foreach (Button btn in selectButton)
        {
            btn.GetComponent<Image>().color = Color.white;
        }

        selectButton[index].GetComponent<Image>().color = Color.red;
    }
}
