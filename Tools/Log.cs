namespace Tools
{
    public sealed class Log
    {
        private static Log _instance = null;
        private string _path;
        private static readonly object _lock = new object();

        public static Log GetInstance(string path)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Log(path);
                }
            }

            return _instance;
        }

        private Log( string path)
        {
            _path = path;
        }

        public void Write(string message)
        {
            File.AppendAllText(_path, $"{DateTime.Now}: {message} {Environment.NewLine}");
        }
    }
}
