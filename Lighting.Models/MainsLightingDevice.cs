using System;

namespace Lighting.Models
{
    /// <summary>
    /// Прибор, питающийся от сети. Вводит общую логику подключения,
    /// чтобы не дублировать её в настольной лампе и торшере (принцип DRY).
    /// Без подключения к сети прибор не включается.
    /// </summary>
    public abstract class MainsLightingDevice : LightingDevice
    {
        protected MainsLightingDevice(string name, double breakProbability, Random random)
            : base(name, breakProbability, random)
        {
            IsPluggedIn = false;
        }

        /// <summary>Признак подключения к сети.</summary>
        public bool IsPluggedIn { get; private set; }

        /// <summary>Подключить прибор к сети.</summary>
        public void ConnectToMains()
        {
            IsPluggedIn = true;
        }

        /// <summary>Отключить прибор от сети (при этом он гаснет).</summary>
        public void DisconnectFromMains()
        {
            IsPluggedIn = false;
            TurnOff();
        }

        public override void TurnOn()
        {
            if (IsBroken)
                return;
            if (!IsPluggedIn)
                return; // без подключения к сети включение невозможно

            IsOn = true;
        }

        public override void TurnOff()
        {
            IsOn = false;
        }
    }
}
