using System;

namespace Soda.ScanResults.App
{
    public class Log
    {
        public Level Level { get; set; }
        public string Message { get; set; }
        public DateTime TimeStamp { get; set; }
        public int Index { get; set; }
        public string Doc { get; set; }
        public string Location { get; set; }
    }
}
