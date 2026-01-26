using UnityEngine;

/// <summary>
/// Wheel sistemi için sabit deðerler
/// Magic number'larý önlemek için kullanýlýr
/// </summary>
public static class WheelConstants
{
    // Slice Configuration
    public const int SLICE_COUNT = 8;
    public const float ANGLE_PER_SLICE = 360f / SLICE_COUNT; // 45 degrees
    public const float SLICE_HALF_ANGLE = ANGLE_PER_SLICE / 2f; // 22.5 degrees

    // Rotation
    public const float FULL_ROTATION = 360f;
    public const int MIN_ROTATIONS = 3;
    public const int MAX_ROTATIONS = 7;

    // Timing
    public const float DEFAULT_SPIN_DURATION = 4f;
    public const float RESULT_DISPLAY_DURATION = 2f;

    /// <summary>
    /// Slice index'inden baþlangýç açýsýný hesaplar
    /// </summary>
    public static float GetSliceStartAngle(int sliceIndex)
    {
        return sliceIndex * ANGLE_PER_SLICE;
    }

    /// <summary>
    /// Slice index'inden bitiþ açýsýný hesaplar
    /// </summary>
    public static float GetSliceEndAngle(int sliceIndex)
    {
        return (sliceIndex + 1) * ANGLE_PER_SLICE;
    }

    /// <summary>
    /// Slice index'inden orta açýyý hesaplar
    /// </summary>
    public static float GetSliceMiddleAngle(int sliceIndex)
    {
        return GetSliceStartAngle(sliceIndex) + SLICE_HALF_ANGLE;
    }

    /// <summary>
    /// Açýdan hangi slice'a denk geldiðini hesaplar
    /// </summary>
    public static int GetSliceFromAngle(float angle)
    {
        // Açýyý 0-360 arasýna normalize et
        angle = NormalizeAngle(angle);

        // Slice index'i hesapla
        int sliceIndex = Mathf.FloorToInt(angle / ANGLE_PER_SLICE);

        // 0-7 arasýnda tut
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
