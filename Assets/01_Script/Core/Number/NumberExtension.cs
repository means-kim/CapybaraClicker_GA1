using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 줄여 적는 double 확장 메서드 모음
public static class NumberExtension
{
    private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };
    private static readonly string[] DecimalFormats = { "F0", "F1", "F2" };

    private const double UnitSize = 1000d;

    public static string ToFormattedString(this double value)
    {
        // 숫자가 아니거나 무한대면 그대로 적는다
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // 부호는 떼어 두고 크기만 계산한다
        string sign = value < 0 ? "-" : string.Empty;
        double scaled = Math.Abs(value);

        // 1,000 미만은 소수 없이 그대로 적는다
        if (scaled < UnitSize)
        {
            return sign + Math.Floor(scaled).ToString("F0", CultureInfo.InvariantCulture);
        }

        // 1,000 미만이 될 때까지 단위를 올린다
        int unitIndex = 0;
        while (scaled >= UnitSize && unitIndex < Suffixes.Length - 1)
        {
            scaled /= UnitSize;
            unitIndex++;
        }

        // 크기에 맞는 소수 자리로 반올림한다
        int digits = GetDigits(scaled);
        double rounded = Math.Round(scaled, digits, MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= UnitSize && unitIndex < Suffixes.Length - 1)
        {
            rounded /= UnitSize;
            unitIndex++;
        }

        // 반올림 뒤의 크기에 맞춰 소수 자리를 다시 정해 적는다
        digits = GetDigits(rounded);
        return sign + rounded.ToString(DecimalFormats[digits], CultureInfo.InvariantCulture) + Suffixes[unitIndex];
    }

    private static int GetDigits(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리
        if (scaled >= 100d)
        {
            return 0;
        }

        return scaled >= 10d ? 1 : 2;
    }
}
