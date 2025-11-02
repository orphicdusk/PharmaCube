using System.ComponentModel.DataAnnotations;

namespace PharmaCube.Web.Models.Domain
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100), Display(Name = "Contact Person")]
        public string? ContactPerson { get; set; }

        [Phone, StringLength(20)]
        public string? Phone { get; set; }

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        public List<Medicine> Medicines { get; set; } = new();
    }
}
