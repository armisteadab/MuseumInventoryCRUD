using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuseumInventoryCRUD.Models
{
    [Table("ListSetup")]
    public class ListSetup
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string? ListType { get; set; }

        [StringLength(50)]
        public string? ListValue { get; set; }

        public int? ListOrder { get; set; }
    }
}
