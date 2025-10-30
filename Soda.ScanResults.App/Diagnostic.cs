using System.Collections.Generic;

namespace Soda.ScanResults.App
{
    public class Diagnostic
    {
        public IList<Block> Blocks { get; set; }
        public int Value { get; set; }
        public IDictionary<string, double> Fail { get; set; }
    }

    public class Block
    {
        public string Type { get; set; }
        public string Text { get; set; }
        public string Title { get; set; }
    }
}
