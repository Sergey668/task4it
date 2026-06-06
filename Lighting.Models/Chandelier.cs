using System;

namespace Lighting.Models
{
    /// <summary>
    /// Люстра — повышенная вероятность поломки и три режима работы:
    /// 0 — выключено, 1 — первая группа ламп, 2 — вторая группа, 3 — обе группы.
    /// Включение переводит в следующий режим, выключение — в обратную сторону,
    /// пока прибор не погаснет совсем.
    /// </summary>
    public sealed class Chandelier : LightingDevice
    {
        public const int MaxMode = 3;

        public Chandelier(string name, double breakProbability, Random random)
            : base(name, breakProbability, random)
        {
            Mode = 0;
        }

        /// <summary>Текущий режим (0..3).</summary>
        public int Mode { get; private set; }

        public override string Kind => "Люстра";

        public override void TurnOn()
        {
            if (IsBroken)
                return;

            if (Mode < MaxMode)
                Mode++;

            IsOn = Mode > 0;
        }

        public override void TurnOff()
        {
            if (Mode > 0)
                Mode--;

            IsOn = Mode > 0;
        }

        /// <summary>При поломке люстра гасит все режимы.</summary>
        protected override void Break(string reason)
        {
            Mode = 0;
            base.Break(reason);
        }
    }
}
