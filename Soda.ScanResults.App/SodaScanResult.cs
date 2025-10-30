using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soda.ScanResults.App
{
    public class SodaScanResult
    {
        public string DefinitionName { get; set; }
        public string DefaultDataSource { get; set; }
        public DateTime DataTimestamp { get; set; }
        public DateTime ScanStartTimestamp { get; set; }
        public DateTime ScanEndTimestamp { get; set; }
        public bool HasErrors { get; set; }
        public bool HasWarnings { get; set; }
        public bool HasFailures { get; set; }

        //public IList<Metric> Metrics { get; set; }
        public IList<Check> Checks { get; set; }
        public IList<Log> Logs { get; set; }
    }
}
