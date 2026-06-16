using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class SoundSetting : MonoBehaviour
{
    //Audioミキサーを入れるとこです
    [SerializeField] AudioMixer audioMixer;

    //それぞれのスライダーを入れるとこです。
    //多い場合は配列にしてもいいですね。
    [SerializeField] Slider MasterSlider;
    [SerializeField] Slider BGMSlider;
    [SerializeField] Slider SESlider;

    private Slider[] sliders;
    private string[] mixerParams = { "Master", "BGM", "SE" };
    private int currentIndex = 0;

    public static bool InSoundSetting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sliders = new Slider[] { MasterSlider, BGMSlider, SESlider };
        float v;

        if (audioMixer.GetFloat("Master", out v))
            MasterSlider.value = dBToSlider(v);

        if (audioMixer.GetFloat("BGM", out v))
            BGMSlider.value = dBToSlider(v);

        if (audioMixer.GetFloat("SE", out v))
            SESlider.value = dBToSlider(v);

        //HighlightCurrentSlider();

        ////Master
        //audioMixer.GetFloat("Master", out float MasterVolume);
        //MasterSlider.value = MasterVolume;
        ////BGM
        //audioMixer.GetFloat("BGM", out float bgmVolume);
        //BGMSlider.value = bgmVolume;
        ////SE
        //audioMixer.GetFloat("SE", out float seVolume);
        //SESlider.value = seVolume;
    }

    public void SetMaster(float sliderValue)
    {
        audioMixer.SetFloat("Master", sliderToDB(sliderValue));
    }

    public void SetBGM(float sliderValue)
    {
        audioMixer.SetFloat("BGM", sliderToDB(sliderValue));
    }

    public void SetSE(float sliderValue)
    {
        audioMixer.SetFloat("SE", sliderToDB(sliderValue));
    }

    float sliderToDB(float slider)
    {
        if (slider <= 0f)
            return -80f; // 無音

        float linear = slider / 10f;   // 0〜1 に変換
        return Mathf.Log10(linear) * 20f;
    }

    // dB → スライダー(0〜10)
    float dBToSlider(float dB)
    {
        if (dB <= -80f)
            return 0;

        float linear = Mathf.Pow(10f, dB / 20f); // 0〜1
        return linear * 10f;
    }
    //スライダーで使う部分です。
    //public void SetMaster(float volume)
    //{
    //    audioMixer.SetFloat("Master", volume);
    //}
    //public void SetBGM(float volume)
    //{
    //    audioMixer.SetFloat("BGM", volume);
    //}

    //public void SetSE(float volume)
    //{
    //    audioMixer.SetFloat("SE", volume);
    //    //ここで確認用の音を鳴らしても良さそう。
    //}

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = sliders.Length - 1;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex++;
            if (currentIndex >= sliders.Length) currentIndex = 0;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            //MasterSlider.value += 1;
            sliders[currentIndex].value++;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            //MasterSlider.value -= 1;
            sliders[currentIndex].value--;
        }
        //Debug.Log(currentIndex);
    }
}