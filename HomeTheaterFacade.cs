namespace HomeTheater.Facade
{
    public class HomeTheaterFacade
    {
        private TV _tv;
        private AudioSystem _audio;
        private DVDPlayer _dvd;
        private GameConsole _console;

        public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
        {
            _tv = tv;
            _audio = audio;
            _dvd = dvd;
            _console = console;
        }

        public void WatchMovie()
        {
            Console.WriteLine("--- Подготовка к просмотру фильма ---");
            _tv.On();
            _audio.On();
            _audio.SetVolume(15);
            _dvd.Play();
        }

        public void EndMovie()
        {
            Console.WriteLine("--- Выключение системы ---");
            _dvd.Stop();
            _audio.Off();
            _tv.Off();
        }

        public void PlayGame(string gameTitle)
        {
            Console.WriteLine("--- Запуск игрового режима ---");
            _tv.On();
            _console.On();
            _console.StartGame(gameTitle);
        }
    }
}