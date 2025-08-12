using BNG;
using UnityEngine;

public class GimbalMapping : MonoBehaviour
{
    float rightGimbal_horizontal, rightGimbal_vertical, leftGimbal_vertical, leftGimbal_horizontal;

    public Transform leftSprite, rightSprite;

    private void Start()
    {
        rightGimbal_horizontal = 0f;
        rightGimbal_vertical = 0f;
        leftGimbal_horizontal = 0f;
        leftGimbal_vertical = 0f;
    }
    void Update()
    {
        rightGimbal_horizontal = InputBridge.Instance.RightThumbstickAxis.x;
        rightGimbal_vertical = InputBridge.Instance.RightThumbstickAxis.y;

        leftGimbal_vertical = InputBridge.Instance.LeftThumbstickAxis.y;
        leftGimbal_horizontal = InputBridge.Instance.LeftThumbstickAxis.x;


        rightSprite.GetComponent<RectTransform>().localPosition = new Vector3(
            MapValue(rightGimbal_horizontal, -1, 1, -35, 35),
            MapValue(rightGimbal_vertical, -1, 1, -35, 35)
        );

        leftSprite.GetComponent<RectTransform>().localPosition = new Vector3(
            MapValue(leftGimbal_horizontal, -1, 1, -35, 35),
            MapValue(leftGimbal_vertical, -1, 1, -35, 35)
        );
    }

    private float MapValue(float value, float inMin, float inMax, float outMin, float outMax)
    {
        return Mathf.Lerp(outMin, outMax, Mathf.InverseLerp(inMin, inMax, value));
    }

}
