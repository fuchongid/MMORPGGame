namespace ProtoGenerator
{
    public class ProtoField
    {
        public string Type { get; set; } = "int";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public bool Repeated { get; set; }
        public string LoopCount { get; set; } = "";
        public string Condition { get; set; } = "";
        public bool IsResult { get; set; }
        public string Parent { get; set; } = "";
    }
}
