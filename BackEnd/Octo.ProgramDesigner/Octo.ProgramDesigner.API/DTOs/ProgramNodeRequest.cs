using System.Text.Json.Serialization;

namespace Octo.ProgramDesigner
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "nodeType")]
    [JsonDerivedType(typeof(StepRequest), typeDiscriminator: "step")]
    [JsonDerivedType(typeof(GroupRequest), typeDiscriminator: "group")]
    public abstract class ProgramNodeRequest
    {
        public Guid? Id { get; set; } 
        public required string Name { get; set; }
        public Guid? PrerequisiteId { get; set; }
    }
}
