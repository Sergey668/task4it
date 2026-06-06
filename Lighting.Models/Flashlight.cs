using System;

namespace Lighting.Models
{
    /// <summary>
    /// Фонарь — одна лампочка, питается автономно (от сети не зависит),
    /// низкая вероятность поломки.
    /// </summary>
    public sealed class Flashlight : LightingDevice
    {
        public Flashlight(string name, double breakProbability, Random random)
            : base(name, breakProbability, random)
        {
        }

        public override string Kind => "Фонарь";

        public override void TurnOn()
        {
            if (IsBroken)
                return;

            IsOn = true;
        }

        public override void TurnOff()
        {
            IsOn = false;
        }
    }
}
