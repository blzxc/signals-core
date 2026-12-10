using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    internal static class AssertSignal
    {
        static public void Equal(float[] expected, float[] actual, float tolerance = 1e-5f)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                bool is_equal = Math.Abs(expected[i] - actual[i]) <= tolerance;
                Assert.True(is_equal, "Индекс " + i + ": ожидалось " + expected[i] + ", получено " + actual[i]);
            }
        }
    }
}