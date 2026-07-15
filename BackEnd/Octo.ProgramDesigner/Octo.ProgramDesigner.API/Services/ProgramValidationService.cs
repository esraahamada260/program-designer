namespace Octo.ProgramDesigner
{
    public class ProgramValidationService : IProgramValidationService
    {
        public ValidationResult Validate(LearningProgram program)
        {
            var result = new ValidationResult();
            var allNodes = FlattenTree(program.RootGroup);
            ValidateSelfPrerequisites(allNodes, result);
            ValidateDescendantPrerequisites(allNodes, result);
            ValidatePrerequisitesDoNotAppearLater(allNodes, result);
            ValidateCycles(allNodes, result);

            ValidateReachabilityWarnings(
                program.RootGroup,
                allNodes,
                result
            );
            return result;
        }

        //========================================================================

        private static List<ProgramNode> FlattenTree(Group rootGroup)
        {
            var nodes = new List<ProgramNode>();
            AddNodeAndChildren(rootGroup, nodes);

            return nodes;
        }

        //========================================================================

        private static void AddNodeAndChildren(ProgramNode node, List<ProgramNode> nodes)
        {
            nodes.Add(node);

            if (node is Group group)
            {
                foreach (var child in group.Children)
                {
                    AddNodeAndChildren(child, nodes);
                }
            }
        }

        //========================================================================

        private static void ValidateSelfPrerequisites(List<ProgramNode> nodes, ValidationResult result)
        {
            foreach (var node in nodes)
            {
                if (node.PrerequisiteId == node.Id)
                {
                    result.ImpossiblePrerequisites.Add(
                         $"'{node.Name}' cannot have itself as a prerequisite."
                    );
                }
            }
        }

        //========================================================================

        private static void ValidateDescendantPrerequisites(List<ProgramNode> nodes, ValidationResult result)
        {
            foreach (var node in nodes)
            {
                if (node.PrerequisiteId is null)
                {
                    continue;
                }

                if (node is Group group && ContainsNode(group, node.PrerequisiteId.Value))
                {
                    result.ImpossiblePrerequisites.Add(
                       $"'{node.Name}' cannot depend on a node inside itself."
                    );
                }
            }
        }

        //========================================================================

        private static bool ContainsNode(Group group, Guid targetId)
        {
            foreach (var child in group.Children)
            {
                if (child.Id == targetId)
                {
                    return true;
                }

                if (child is Group childGroup && ContainsNode(childGroup, targetId))
                {
                    return true;
                }

            }
            return false;
        }

        //========================================================================

        private static void ValidatePrerequisitesDoNotAppearLater(List<ProgramNode> nodes, ValidationResult result)
        {
            var positions = nodes
                .Select((node, index) => new { node.Id, Index = index })
                .ToDictionary(x => x.Id, x => x.Index);

            foreach (var node in nodes)
            {
                if (node.PrerequisiteId is null)
                {
                    continue;
                }

                if (!positions.TryGetValue(node.PrerequisiteId.Value, out var prerequisitePosition))
                {
                    continue;
                }

                var nodePsition = positions[node.Id];

                if (prerequisitePosition > nodePsition)
                {
                    result.ImpossiblePrerequisites.Add($"'{node.Name}' cannot depend on a node that appears later.");
                }
            }
        }

        //========================================================================

        private static void ValidateCycles(List<ProgramNode> nodes, ValidationResult result)
        {
            var nodesById = nodes.ToDictionary(node => node.Id);

            var fullyVisited = new HashSet<Guid>();
            var currentPath = new HashSet<Guid>();

            foreach (var node in nodes)
            {
                DetectCycle(
                    node,
                    nodesById,
                    fullyVisited,
                    currentPath,
                    result
                );
            }
        }

        //========================================================================

        private static bool DetectCycle(ProgramNode node,
                                        Dictionary<Guid, ProgramNode> nodesById,
                                        HashSet<Guid> fullyVisited,
                                        HashSet<Guid> currentPath,
                                        ValidationResult result)
        {
            if (currentPath.Contains(node.Id))
            {
                result.ImpossiblePrerequisites.Add(
                    $"A prerequisite cycle was detected involving '{node.Name}'."
                );

                return true;
            }

            if (fullyVisited.Contains(node.Id))
            {
                return false;
            }

            currentPath.Add(node.Id);

            if (node.PrerequisiteId == node.Id)
            {
                currentPath.Remove(node.Id);
                fullyVisited.Add(node.Id);

                return false;
            }


            if (node.PrerequisiteId is Guid prerequisiteId && nodesById.TryGetValue(prerequisiteId, out var prerequisite))
            {
                if (DetectCycle(
                      prerequisite,
                      nodesById,
                      fullyVisited,
                      currentPath,
                      result))
                {
                    currentPath.Remove(node.Id);
                    fullyVisited.Add(node.Id);
                    return true;
                }
            }

            currentPath.Remove(node.Id);
            fullyVisited.Add(node.Id);

            return false;
        }

        //========================================================================

        private static void ValidateReachabilityWarnings(Group rootGroup, List<ProgramNode> nodes, ValidationResult result)
        {
            foreach (var node in nodes)
            {
                if (node.PrerequisiteId is not Guid prerequisiteId)
                {
                    continue;
                }

                var prerequisite = nodes
                    .FirstOrDefault(n => n.Id == prerequisiteId);

                if (prerequisite is null)
                {
                    continue;
                }

                var choiceGroup = FindOptionalChoiceAncestor(rootGroup, prerequisite.Id);

                if (choiceGroup is null)
                {
                    continue;
                }

                var prerequisiteBranch = FindDirectChildContaining(
                                         choiceGroup,
                                         prerequisite.Id
                );

                var dependentBranch = FindDirectChildContaining(
                                      choiceGroup,
                                      node.Id
                );

                if (prerequisiteBranch is not null &&
                    dependentBranch is not null &&
                    prerequisiteBranch.Id == dependentBranch.Id)
                {
                    continue;
                }

                result.ReachabilityWarnings.Add(
                    $"'{node.Name}' depends on '{prerequisite.Name}', " +
                    $"which may not be completed because it is inside " +
                    $"the choice group '{choiceGroup.Name}'."
                );

            }
        }

        //========================================================================

        private static Group? FindOptionalChoiceAncestor(Group currentGroup, Guid targetId)
        {
            foreach (var child in currentGroup.Children)
            {
                if (!ContainsNodeOrSelf(child, targetId))
                {
                    continue;
                }

                if (currentGroup.Rule == GroupRule.Choice && currentGroup.RequiredCount < currentGroup.Children.Count)
                {
                    return currentGroup;
                }

                if (child is Group childGroup)
                {
                    return FindOptionalChoiceAncestor(childGroup, targetId);
                }
            }

            return null;
        }

        //========================================================================

        private static bool ContainsNodeOrSelf(ProgramNode node, Guid targetId)
        {
            if (node.Id == targetId)
                return true;

            if (node is Group group)
            {
                return group.Children.Any(
                    child => ContainsNodeOrSelf(child, targetId)
                );
            }

            return false;
        }

        //========================================================================

        private static ProgramNode? FindDirectChildContaining(Group group, Guid targetId)
        {
            foreach (var child in group.Children)
            {
                if (ContainsNodeOrSelf(child, targetId))
                {
                    return child;
                }
            }

            return null;
        }
    }
}
