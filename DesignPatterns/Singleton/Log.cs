using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Singleton
{
    public class Log
    {
        private readonly static Log Instance = new Log();
        private string _path = "log.txt";

        public static Log GetInstance()
        {
            return Instance;
        }

        private Log()
        {
        }

        public void Write(string message)
        {
            using (var writer = new StreamWriter(_path))
            {
                writer.WriteLine($"{DateTime.Now}: {message} {Environment.NewLine}");
            }
        }
    }
}
