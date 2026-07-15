namespace Octo.ProgramDesigner
{
    public class ProgramValidationServiceTests
    {
        private readonly ProgramValidationService _service = new();

        [Fact]
        public void Validate_WhenNodeDependsOnItself_ReturnsInvalid()
        {
            //Arrange
            var stepId = Guid.NewGuid();

            var step = new Step
            {
                Id = stepId,
                Name = "Test Step",
                stepType = "Course",
                PrerequisiteId = stepId
            };

            var program = new LearningProgram
            {
                Name = "Test Program",
                RootGroup = new Group
                {
                    Name = "Root",
                    Rule = GroupRule.InOrder,
                    Children = [step]
                }
            };

            //Act
            var result = _service.Validate(program);

            //Assert
            Assert.False(result.IsValid);

            Assert.Contains(
                  result.ImpossiblePrerequisites,
                  error => error.Contains("itself")
            );
        }

        //=============================================================

        [Fact]
        public void Validate_WhenThereIsDirectPrerequisiteCycle_ReturnsInvalid()
        {
            // Arrange
            var stepAId = Guid.NewGuid();
            var stepBId = Guid.NewGuid();

            var stepA = new Step
            {
                Id = stepAId,
                Name = "Step A",
                stepType = "Course",
                PrerequisiteId = stepBId
            };

            var stepB = new Step
            {
                Id = stepBId,
                Name = "Step B",
                stepType = "Course",
                PrerequisiteId = stepAId
            };

            var program = new LearningProgram
            {
                Name = "Test Program",
                RootGroup = new Group
                {
                    Name = "Root",
                    Rule = GroupRule.InOrder,
                    Children = [stepA, stepB]
                }
            };

            // Act
            var result = _service.Validate(program);

            // Assert
            Assert.False(result.IsValid);

            Assert.Contains(
                result.ImpossiblePrerequisites,
                error => error.Contains("cycle")
            );
        }

        //=============================================================

        [Fact]
        public void Validate_WhenPrerequisiteIsInsideOptionalChoicePath_ReturnsWarning()
        {
            // Arrange
            var aiCapstone = new Step
            {
                Name = "AI Capstone",
                stepType = "Project"
            };

            var aiGroup = new Group
            {
                Name = "AI",
                Rule = GroupRule.InOrder,
                Children = [aiCapstone]
            };

            var itGroup = new Group
            {
                Name = "IT",
                Rule = GroupRule.InOrder
            };

            var programmingGroup = new Group
            {
                Name = "Programming",
                Rule = GroupRule.InOrder
            };

            var major = new Group
            {
                Name = "Major",
                Rule = GroupRule.Choice,
                RequiredCount = 1,
                Children = [aiGroup, itGroup, programmingGroup]
            };

            var finalCapstone = new Step
            {
                Name = "Final Capstone",
                stepType = "Project",
                PrerequisiteId = aiCapstone.Id
            };

            var program = new LearningProgram
            {
                Name = "Computer Science",
                RootGroup = new Group
                {
                    Name = "Computer Science",
                    Rule = GroupRule.InOrder,
                    Children = [major, finalCapstone]
                }
            };

            // Act
            var result = _service.Validate(program);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.ImpossiblePrerequisites);
            Assert.NotEmpty(result.ReachabilityWarnings);

            Assert.Contains(
                result.ReachabilityWarnings,
                warning =>
                    warning.Contains("AI Capstone") &&
                    warning.Contains("Major")
            );
        }

        //=============================================================

        [Fact]
        public void Validate_FullComputerScienceScenario_ReturnsValidWithoutWarnings()
        {
            // Arrange
            var foundations = new Group
            {
                Name = "Foundations",
                Rule = GroupRule.InOrder,
                Children =
                [
                     new Step
                     {
                         Name = "Introduction to Computing",
                         stepType = "Course"
                     },
                     new Step
                     {
                         Name = "Mathematics for Computing",
                         stepType = "Course"
                     }
                ]
            };

            var electives = new Group
            {
                Name = "Electives",
                Rule = GroupRule.Choice,
                RequiredCount = 2,
                Children =
                [
                     new Step 
                     { 
                         Name = "Computer Vision", stepType = "Course" 
                     },
                     new Step 
                     { 
                         Name = "Natural Language Processing", stepType = "Course" 
                     },
                     new Step 
                     { 
                         Name = "Robotics", stepType = "Course" 
                     }
                ]
            };

            var ai = new Group
            {
                Name = "AI",
                Rule = GroupRule.InOrder,
                Children =
                [
                    new Step
                    {
                        Name = "Machine Learning Basics",
                        stepType = "Course"
                    },
                    electives,
                    new Step
                    {
                        Name = "AI Capstone",
                        stepType = "Project",
                        PrerequisiteId = electives.Id
                    }
                
                ]
            };

            var it = new Group
            {
                Name = "IT",
                Rule = GroupRule.InOrder,
                Children =
                [
                    new Step 
                    { 
                        Name = "Networks & Security", stepType = "Course" 
                    },
                    new Step 
                    {
                        Name = "Systems Administration", stepType = "Course" 
                    }
                ]
            };

            var programming = new Group
            {
                Name = "Programming",
                Rule = GroupRule.InOrder,
                Children =
                [
                    new Step
                    {
                        Name = "Algorithms & Data Structures",
                        stepType = "Course"
                    },
                    new Step
                    {
                        Name = "Software Engineering",
                        stepType = "Course"
                    }
                ]
            };

            var major = new Group
            {
                Name = "Major",
                Rule = GroupRule.Choice,
                RequiredCount = 1,
                PrerequisiteId = foundations.Id,
                Children = [ai, it, programming]
            };

            var finalCapstone = new Step
            {
                Name = "Final Capstone",
                stepType = "Project",
                PrerequisiteId = major.Id
            };

            var program = new LearningProgram
            {
                Name = "Computer Science",
                RootGroup = new Group
                {
                    Name = "Computer Science",
                    Rule = GroupRule.InOrder,
                    Children =
                    [
                        foundations,
                        major,
                        finalCapstone
                    ]
                }
            };

            // Act
            var result = _service.Validate(program);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.ImpossiblePrerequisites);
            Assert.Empty(result.ReachabilityWarnings);
        }

        //=============================================================

        [Fact]
        public void Validate_WhenPrerequisiteAndDependentAreInSameChoiceBranch_ReturnsNoWarning()
        {
            // Arrange
            var electives = new Group
            {
                Name = "Electives",
                Rule = GroupRule.Choice,
                RequiredCount = 2,
                Children =
                [
                    new Step 
                    { 
                        Name = "Computer Vision", 
                        stepType = "Course" 
                    },
                    new Step 
                    { 
                        Name = "NLP", 
                        stepType = "Course" 
                    },
                    new Step 
                    { 
                        Name = "Robotics", 
                        stepType = "Course" 
                    }
                ]
            };

            var aiCapstone = new Step
            {
                Name = "AI Capstone",
                stepType = "Project",
                PrerequisiteId = electives.Id
            };

            var ai = new Group
            {
                Name = "AI",
                Rule = GroupRule.InOrder,
                Children = [electives, aiCapstone]
            };

            var it = new Group
            {
                Name = "IT",
                Rule = GroupRule.InOrder
            };

            var major = new Group
            {
                Name = "Major",
                Rule = GroupRule.Choice,
                RequiredCount = 1,
                Children = [ai, it]
            };

            var program = new LearningProgram
            {
                Name = "Computer Science",
                RootGroup = new Group
                {
                    Name = "Computer Science",
                    Rule = GroupRule.InOrder,
                    Children = [major]
                }
            };

            // Act
            var result = _service.Validate(program);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.ImpossiblePrerequisites);
            Assert.Empty(result.ReachabilityWarnings);
        }



    }
}
