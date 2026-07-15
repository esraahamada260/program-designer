namespace Octo.ProgramDesigner
{
    public class LearningProgram
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public required Group RootGroup { get; set; }
    }
}
