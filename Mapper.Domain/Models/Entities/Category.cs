using System.ComponentModel.DataAnnotations;
using Mapper.Communication.Resources;

namespace Mapper.Domain.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }
        [Display(Name = "DISP_NAME", ResourceType = typeof(ClassResource))]
        public string Name { get; set; } = string.Empty;
    }
}
