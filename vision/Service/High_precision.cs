using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace vision.Service
{
    internal class High_precision
    {
        //频率只读一次，避免多次 Stopwatch.Frequency 调用
        public static readonly double TickFrequency = 1_000_00.0 / Stopwatch.Frequency;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DelayUs(int us)
        {
            long target = Stopwatch.GetTimestamp() + (long)(us * 1000 * TickFrequency);
            while (Stopwatch.GetTimestamp() < target)
                Thread.SpinWait(1);          // 自旋，不交出时间片
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DelayMs(double ms)
        {
            long target = Stopwatch.GetTimestamp() + (long)(ms * 1000 * 1000 * TickFrequency);
            while (Stopwatch.GetTimestamp() < target)
                Thread.SpinWait(10);
        }

        /// <summary>
        /// 0.5 – 2 ms 级延时，先自旋 0.2 ms，再 Sleep 剩余
        /// </summary>
        public static void DelayMsHybrid(double ms)
        {
            if (ms <= 0) return;
            long totalTicks = (long)(ms * 1000 * TickFrequency);
            long spinTicks = (long)(0.2 * 1000 * TickFrequency); // 0.2 ms 自旋
            long target = Stopwatch.GetTimestamp() + totalTicks;

            // ① 先自旋 0.2 ms（精度）
            while (Stopwatch.GetTimestamp() < target - (totalTicks - spinTicks))
                Thread.SpinWait(4);

            // ② 剩余时间 Sleep（省电）
            int sleepMs = (int)((target - Stopwatch.GetTimestamp()) * TickFrequency / 1000);
            if (sleepMs > 0) Thread.Sleep(sleepMs);
        }
    }
}
