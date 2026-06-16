using System.Collections;
using UnityEngine;

public class NyanHallScript : MonoBehaviour
{
    public enum StretchDirection
    {
        UpY,
        DownY,
        RightX,
        LeftX
    }

    [Header("設定値")]
    public float targetLength = 5f;     // 最終長さ(n)
    public float waitTopTime = 1f;      // 頂点で m秒待つ
    public float waitLoopTime = 1f;     // ループ間 L秒待つ
    public float stretchSpeed = 1f;     // 伸びるスピード
    public float shrinkSpeed = 1f;      // 縮むスピード
    public float initialWaitTime = 0f;  // 初期待機時間

    [Header("方向設定")]
    public StretchDirection direction = StretchDirection.UpY;

    [Header("伸ばす対象")]
    public Transform stretchTarget;
    public Transform moveTarget;

    private Vector3 originalScale;
    private Vector3 originalLocalPos;
    private int axisIndex;
    private float directionSign;

    void Start()
    {
        if (stretchTarget == null) stretchTarget = transform;

        SetupDirection();

        stretchTarget.localRotation = Quaternion.identity;

        originalScale = stretchTarget.localScale;
        originalLocalPos = stretchTarget.localPosition;

        StartCoroutine(StretchLoop());
    }

    void SetupDirection()
    {
        switch (direction)
        {
            case StretchDirection.UpY: axisIndex = 1; directionSign = +1f; break;
            case StretchDirection.DownY: axisIndex = 1; directionSign = -1f; break;
            case StretchDirection.RightX: axisIndex = 0; directionSign = +1f; break;
            case StretchDirection.LeftX: axisIndex = 0; directionSign = -1f; break;
        }
    }

    IEnumerator StretchLoop()
    {
        yield return new WaitForSeconds(initialWaitTime);

        while (true)
        {
            while (stretchTarget.localScale[axisIndex] < targetLength)
            {
                float move = stretchSpeed * Time.deltaTime;
                AddLocalScaleAndMove(move);
                yield return null;
            }

            FixToTargetLength();
            yield return new WaitForSeconds(waitTopTime);

            while (stretchTarget.localScale[axisIndex] > originalScale[axisIndex])
            {
                float move = shrinkSpeed * Time.deltaTime;
                AddLocalScaleAndMove(-move);
                yield return null;
            }

            ResetToOriginal();
            yield return new WaitForSeconds(waitLoopTime);
        }
    }

    void AddLocalScaleAndMove(float move)
    {
        Vector3 scale = stretchTarget.localScale;
        scale[axisIndex] += move;
        stretchTarget.localScale = scale;

        Vector3 pos = stretchTarget.localPosition;
        pos[axisIndex] += (move / 2f) * directionSign;
        stretchTarget.localPosition = pos;

        if (moveTarget != null)
        {
            Vector3 pos2 = moveTarget.localPosition;
            pos2[axisIndex] += move * directionSign;
            moveTarget.localPosition = pos2;
        }
    }

    void FixToTargetLength()
    {
        float diff = targetLength - stretchTarget.localScale[axisIndex];

        Vector3 scale = stretchTarget.localScale;
        scale[axisIndex] = targetLength;
        stretchTarget.localScale = scale;

        Vector3 pos = stretchTarget.localPosition;
        pos[axisIndex] += (diff / 2f) * directionSign;
        stretchTarget.localPosition = pos;

        if (moveTarget != null)
        {
            Vector3 pos2 = moveTarget.localPosition;
            pos2[axisIndex] += diff * directionSign;
            moveTarget.localPosition = pos2;
        }
    }

    void ResetToOriginal()
    {
        stretchTarget.localScale = originalScale;
        stretchTarget.localPosition = originalLocalPos;
        if (moveTarget != null)
            moveTarget.localPosition = originalLocalPos+new Vector3(0,1,0);
    }
}
