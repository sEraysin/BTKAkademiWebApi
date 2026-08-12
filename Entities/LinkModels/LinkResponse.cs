using Entity = System.Dynamic.ExpandoObject;

namespace Entities.LinkModels
{
    public class LinkResponse
    {
        public bool HasLinks { get; set; }

        public List<global::Entities.Models.Entity> ShapedEntities { get; set; } = new();

        public LinkCollectionWrapper<global::Entities.Models.Entity>? LinkedEntities { get; set; }

        public LinkResponse()
        {
            ShapedEntities = new();
            LinkedEntities= new();
        }
    }
}
