namespace Octo.ProgramDesigner
{
    public class ValidationResult
    {
        public bool IsValid => ImpossiblePrerequisites.Count == 0;
        public List<string> ImpossiblePrerequisites { get; set; } = [];
        public List<string> ReachabilityWarnings { get; set; } = [];

    }
}
