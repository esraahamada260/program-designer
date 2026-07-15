namespace Octo.ProgramDesigner
{
    public interface IProgramRepository
    {
        LearningProgram Add(LearningProgram learningProgram);
        LearningProgram? GetById(Guid id);
    }
}
