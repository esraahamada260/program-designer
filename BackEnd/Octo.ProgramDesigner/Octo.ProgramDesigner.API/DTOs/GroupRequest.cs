namespace Octo.ProgramDesigner
{
    public class GroupRequest : ProgramNodeRequest
    {
        public GroupRule Rule { get; set; }
        public int? RequiredCount { get; set; }
        public List<ProgramNodeRequest> Children { get; set; } = [];
    }
}
