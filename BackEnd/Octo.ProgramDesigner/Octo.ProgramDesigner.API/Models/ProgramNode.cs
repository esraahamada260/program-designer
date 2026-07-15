using System.Text.Json.Serialization;

namespace Octo.ProgramDesigner
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "nodeType")]
    [JsonDerivedType(typeof(Step), typeDiscriminator: "step")]
    [JsonDerivedType(typeof(Group), typeDiscriminator: "group")]
    public abstract class ProgramNode
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public Guid? PrerequisiteId { get; set; }
    }
}
