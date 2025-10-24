using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuseumInventoryCRUD.Models
{
    [Table("InventoryItems")]
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "UPC")]
        public string InvUPC { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Item Name")]
        public string? InvName { get; set; }

        [StringLength(10)]
        [Display(Name = "Item Type")]
        public string? InvType { get; set; }

        [StringLength(10)]
        [Display(Name = "Vendor")]
        public string? Vendor { get; set; }

        [StringLength(10)]
        [Display(Name = "Department")]
        public string? Department { get; set; }

        [Column(TypeName = "money")]
        [Display(Name = "Price")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal? InvPrice { get; set; }

        [Column(TypeName = "money")]
        [Display(Name = "Cost")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal? InvCost { get; set; }

        [Display(Name = "Quantity On Hand")]
        public int? OnHandQuantity { get; set; }

        [StringLength(50)]
        [Display(Name = "Notes")]
        public string? InvNotes { get; set; }
    }
}
