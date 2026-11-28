using System;

namespace RpgGame.Utils
{
    public static class MathUtil
    {
        public static int RoundHalfUp(double value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }
    }
}