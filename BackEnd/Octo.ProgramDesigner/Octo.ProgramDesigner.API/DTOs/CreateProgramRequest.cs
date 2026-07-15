namespace Octo.ProgramDesigner
{
    public class CreateProgramRequest
    {
        public required string Name { get; set; }

        public required GroupRequest RootGroup { get; set; }
    }
}
