namespace Octo.ProgramDesigner
{
    public static class ProgramMapper
    {
        public static LearningProgram ToModel(CreateProgramRequest request)
        {
            return new LearningProgram
            {
                Name = request.Name,
                RootGroup = MapGroup(request.RootGroup)
            };
        }

        //===============================================================================

        private static ProgramNode MapNode(ProgramNodeRequest request)
        {
            return request switch
            {
                StepRequest step => MapStep(step),
                GroupRequest group => MapGroup(group),
                _ => throw new ArgumentException(
                     $"Unsupported node type: {request.GetType().Name}"
                )
            };
        }

        //===============================================================================
        
        private static Step MapStep(StepRequest request)
        {
            return new Step
            {
                Id = request.Id ?? Guid.NewGuid(),
                Name = request.Name,
                PrerequisiteId = request.PrerequisiteId,
                stepType = request.StepType
            };
        }

        //===============================================================================
        
        private static Group MapGroup(GroupRequest request)
        {
            return new Group
            {
                Id = request.Id ?? Guid.NewGuid(),
                Name = request.Name,
                PrerequisiteId = request.PrerequisiteId,
                Rule = request.Rule,
                RequiredCount = request.RequiredCount,
                Children = request.Children
                           .Select(MapNode)
                           .ToList()
            };
        }
    }
}
