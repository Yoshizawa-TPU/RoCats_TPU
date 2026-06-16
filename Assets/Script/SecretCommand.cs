using UnityEngine;
using TMPro;

public class SecretCommand : MonoBehaviour
{
    [SerializeField] private KeyCode targetKey = KeyCode.K; // 対象のキー
    [SerializeField] private int requiredCount = 5;         // 必要回数
    [SerializeField] private float timeLimit = 3.0f;        // 入力受付時間
    [SerializeField] private TextMeshProUGUI m_TextMeshPro;

    private int currentCount = 0;      // 現在の押した回数
    private float timer = 0f;          // タイマー
    private int[] times = { 300, 600, 180 };
    private int index = 0;

    void Update()
    {
        // タイマー更新
        if (currentCount > 0)
        {
            timer += Time.deltaTime;
            if (timer > timeLimit)
            {
                // 時間切れ → リセット
                ResetCommand();
            }
        }

        // キーが押されたらカウント
        if (Input.GetKeyDown(targetKey))
        {
            currentCount++;
            timer = 0f; // 入力があったのでタイマーリセット

            // 指定回数に達したら発動
            if (currentCount >= requiredCount)
            {
                ActivateSecret();
                ResetCommand();
            }
        }
        m_TextMeshPro.text=times[index].ToString();

    }

    void ActivateSecret()
    {
        Debug.Log("隠しコマンド発動！");
        // ★ここに実際の処理を書いてください
        index++;
        if (index >= times.Length) index = 0; // ループ

        GameSettings.PlayTime = times[index];
        Debug.Log(GameSettings.PlayTime);

        
    }

    void ResetCommand()
    {
        currentCount = 0;
        timer = 0f;
    }
}

public static class GameSettings
{
    public static float PlayTime = 300f;  // デフォルト3分
}
