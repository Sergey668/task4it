namespace Lighting.Models
{
    /// <summary>
    /// Контракт осветительного прибора. Именно по этому интерфейсу
    /// приложение-загрузчик (задача 4) будет находить классы через рефлексию.
    /// </summary>
    public interface ILightingDevice
    {
        string Name { get; }

        string Kind { get; }

        bool IsOn { get; }

        bool IsBroken { get; }

        void TurnOn();

        void TurnOff();

        string Describe(string prefix);
    }
}
