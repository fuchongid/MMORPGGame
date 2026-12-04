using System.Collections.Generic;

namespace ProtoGenerator
{
    public class Proto
    {
        public int Id { get; set; }
        public string EnName { get; set; } = "";
        public string CnName { get; set; } = "";
        public string Description { get; set; } = "";
        public List<ProtoField> Fields { get; set; } = new List<ProtoField>();
    }
}
