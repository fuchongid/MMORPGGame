using System.Collections.Generic;

namespace ProtoGenerator
{
    public class ProtoModule
    {
        public string Name { get; set; } = "新模块";
        public List<Proto> Protos { get; set; } = new List<Proto>();
    }
}
