using System.Collections.Generic;

namespace Soda.ScanResults.App
{
    public class Check
    {
        public string Identity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Definition { get; set; }
        public IList<string> ResourceAttributes { get; set; }
        public Location Location { get; set; }
        public string DataSource { get; set; }
        public string Table { get; set; }
        public string Filter { get; set; }
        public string Column { get; set; }
        public IList<string> Metrics { get; set; }
        public string Outcome { get; set; }
        public IList<string> OutcomeReasons { get; set; }
        public string Archetype { get; set; }
        public Diagnostic Diagnostics { get; set; }
    }
}
