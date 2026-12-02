using System.Collections.Generic;

namespace ProtoGenerator
{
    public class Proto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; } = "";
        public string ChineseName { get; set; } = "";
        public string Description { get; set; } = "";
        public List<ProtoField> Fields { get; set; } = new List<ProtoField>();
    }
}
