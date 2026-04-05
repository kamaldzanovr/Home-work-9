using System;

namespace HomeTheater.Facade
{
    public class TV {
        public void On() => Console.WriteLine("Телевизор включен.");
        public void Off() => Console.WriteLine("Телевизор выключен.");
        public void SetChannel(int channel) => Console.WriteLine($"Канал ТВ установлен на: {channel}");
    }

    public class AudioSystem {
        public void On() => Console.WriteLine("Аудиосистема включена.");
        public void Off() => Console.WriteLine("Аудиосистема выключена.");
        public void SetVolume(int level) => Console.WriteLine($"Громкость аудио: {level}");
    }

    public class DVDPlayer {
        public void Play() => Console.WriteLine("Воспроизведение DVD начато.");
        public void Pause() => Console.WriteLine("DVD на паузе.");
        public void Stop() => Console.WriteLine("Воспроизведение DVD остановлено.");
    }

    public class GameConsole {
        public void On() => Console.WriteLine("Игровая консоль включена.");
        public void StartGame(string gameTitle) => Console.WriteLine($"Запуск игры: {gameTitle}");
    }
}