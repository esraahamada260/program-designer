using System.Collections.Concurrent;

namespace Octo.ProgramDesigner
{
    public class InMemoryProgramRepository : IProgramRepository
    {
        private readonly ConcurrentDictionary<Guid, LearningProgram> _programs = new();

        //============================================================================

        public LearningProgram Add(LearningProgram program)
        {
            _programs[program.Id] = program;
            return program;
        }

        //============================================================================

        public LearningProgram? GetById(Guid id)
        {
            return _programs.GetValueOrDefault(id);
        }
    }
}
