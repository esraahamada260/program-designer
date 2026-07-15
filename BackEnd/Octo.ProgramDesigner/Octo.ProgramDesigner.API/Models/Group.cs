namespace Octo.ProgramDesigner
{
    public class Group : ProgramNode
    {
        public GroupRule Rule { get; set; }
        public int? RequiredCount { get; set; }
        public List<ProgramNode> Children { get; set; } = [];
    }
}
