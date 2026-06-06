using System;

namespace Lighting.Models
{
    /// <summary>
    /// Настольная лампа — одна лампочка, низкая вероятность поломки,
    /// питается от сети (наследует логику подключения).
    /// </summary>
    public sealed class DeskLamp : MainsLightingDevice
    {
        public DeskLamp(string name, double breakProbability, Random random)
            : base(name, breakProbability, random)
        {
        }

        public override string Kind => "Настольная лампа";
    }
}
