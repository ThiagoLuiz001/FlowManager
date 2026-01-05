using System.ComponentModel.DataAnnotations;
using Mapper.Communication.Resources;

namespace Mapper.Domain.Models.Entities
{
    public class BaseDb
    {
        public int Id { get; set; }

        [Display(Name = "DISP_CREATE", ResourceType = typeof(ClassResource))]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime Create_at { get; set; }

        [Display(Name = "DISP_UPDATE", ResourceType =typeof(ClassResource))]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime Update_at { get; set; }
    }
}
