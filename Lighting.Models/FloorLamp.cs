using System;

namespace Lighting.Models
{
    /// <summary>
    /// Торшер — питается от сети, повышенная вероятность поломки
    /// (по сравнению с фонарём и настольной лампой).
    /// </summary>
    public sealed class FloorLamp : MainsLightingDevice
    {
        public FloorLamp(string name, double breakProbability, Random random)
            : base(name, breakProbability, random)
        {
        }

        public override string Kind => "Торшер";
    }
}
