using System.ComponentModel.DataAnnotations;
using Mapper.Domain.Models.Enums;
using Mapper.Communication.Resources;


namespace Mapper.Domain.Models.Entities
{
    public class Equipament : BaseDb
    {
  
        [Display(Name = "DISP_EQUIP", ResourceType = typeof(ClassResource))]
        public string EquipName { get; set; } = string.Empty;
        public int CategoryId { get; set; }

        [Display(Name = "DISP_INTERNAL", ResourceType = typeof(ClassResource))]
        public string InternalCode { get; set; } = string.Empty;

        [Display(Name = "DISP_SERIAL", ResourceType = typeof(ClassResource))]
        public Guid SerialCode { get; set; }
        public StatusEquipament Status { get; set; }
        public Category Category { get; set; } = new();
    }
}
