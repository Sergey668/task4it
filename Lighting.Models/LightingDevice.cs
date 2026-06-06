using System;

namespace Lighting.Models
{
    /// <summary>
    /// Базовый класс иерархии — осветительный прибор.
    /// Содержит абстрактные методы включения/выключения, признак «включено»
    /// и механизм поломки (событие + защищённый метод его вызова).
    /// </summary>
    public abstract class LightingDevice : ILightingDevice
    {
        private readonly Random _random;

        protected LightingDevice(string name, double breakProbability, Random random)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя прибора не задано.", nameof(name));
            if (breakProbability < 0 || breakProbability > 1)
                throw new ArgumentOutOfRangeException(nameof(breakProbability),
                    "Вероятность должна быть в диапазоне 0..1.");

            Name = name;
            BreakProbability = breakProbability;
            _random = random ?? throw new ArgumentNullException(nameof(random));

            // Настройка начального состояния (без «жёстких» доменных значений).
            IsOn = false;
            IsBroken = false;
        }

        public string Name { get; }

        /// <summary>Вероятность выхода из строя за один такт работы (0..1).</summary>
        public double BreakProbability { get; }

        /// <summary>Признак «включено или нет».</summary>
        public bool IsOn { get; protected set; }

        /// <summary>Признак неисправности.</summary>
        public bool IsBroken { get; protected set; }

        /// <summary>Тип прибора (абстрактное свойство, перекрывается наследниками).</summary>
        public abstract string Kind { get; }

        /// <summary>Включить прибор (абстрактный метод).</summary>
        public abstract void TurnOn();

        /// <summary>Выключить прибор (абстрактный метод).</summary>
        public abstract void TurnOff();

        /// <summary>Событие, возникающее при поломке прибора.</summary>
        public event EventHandler<DeviceEventArgs> Broken;

        /// <summary>
        /// Имитация работы за один такт. Включённый исправный прибор
        /// с заданной вероятностью может выйти из строя.
        /// </summary>
        public void Operate()
        {
            if (!IsOn || IsBroken)
                return;

            if (_random.NextDouble() < BreakProbability)
                Break("перегорела лампочка");
        }

        /// <summary>Починить прибор (сброс признака неисправности).</summary>
        public void Repair()
        {
            IsBroken = false;
        }

        /// <summary>
        /// Сформировать текстовое описание прибора.
        /// Метод с параметром — удобен для демонстрации ввода аргументов
        /// в приложении-загрузчике (задача 4).
        /// </summary>
        public string Describe(string prefix)
        {
            return string.Format("{0}{1} «{2}»: {3}",
                prefix,
                Kind,
                Name,
                IsBroken ? "сломан" : (IsOn ? "включён" : "выключен"));
        }

        /// <summary>
        /// Защищённый метод: помечает прибор сломанным, выключает его
        /// и уведомляет подписчиков через событие <see cref="Broken"/>.
        /// Виртуальный — наследники могут дополнить поведение.
        /// </summary>
        protected virtual void Break(string reason)
        {
            IsOn = false;
            IsBroken = true;
            Broken?.Invoke(this, new DeviceEventArgs(Name, reason));
        }
    }
}
