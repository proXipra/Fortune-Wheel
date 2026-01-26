using UnityEngine;


public static class WheelConstants
{
    public const int SLICE_COUNT = 8;
    public const float ANGLE_PER_SLICE = 360f / SLICE_COUNT;
    public const float SLICE_HALF_ANGLE = ANGLE_PER_SLICE / 2f; 

    public const float FULL_ROTATION = 360f;
    public const int MIN_ROTATIONS = 3;
    public const int MAX_ROTATIONS = 7;

    public const float DEFAULT_SPIN_DURATION = 4f;
    public const float RESULT_DISPLAY_DURATION = 2f;

    public static float GetSliceStartAngle(int sliceIndex)
    {
        return sliceIndex * ANGLE_PER_SLICE;
    }

    public static float GetSliceEndAngle(int sliceIndex)
    {
        return (sliceIndex + 1) * ANGLE_PER_SLICE;
    }

    public static float GetSliceMiddleAngle(int sliceIndex)
    {
        return GetSliceStartAngle(sliceIndex) + SLICE_HALF_ANGLE;
    }

    public static int GetSliceFromAngle(float angle)
    {
        angle = NormalizeAngle(angle);

        int sliceIndex = Mathf.FloorToInt(angle / ANGLE_PER_SLICE);

        return Mathf.Clamp(sliceIndex, 0, SLICE_COUNT - 1);
    }

    /// <summary>
    /// Açýyý 0-360 arasýna normalize eder
    /// </summary>
    public static float NormalizeAngle(float angle)
    {
        angle = angle % FULL_ROTATION;
        if (angle < 0)
            angle += FULL_ROTATION;
        return angle;
    }
}
