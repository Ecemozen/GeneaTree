using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;


namespace GeneaTree.Models
{
    public class Person
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string? PhotoPath { get; set; }

        public string? Notes { get; set; }

        public int? MotherId { get; set; }

        [ForeignKey(nameof(MotherId))]
        public Person? Mother { get; set; }

        public int? FatherId { get; set; }

        [ForeignKey(nameof(FatherId))]
        public Person? Father { get; set; }

        public int? SpouseId { get; set; }

        [ForeignKey(nameof(SpouseId))]
        public Person? Spouse { get; set; }

        [InverseProperty(nameof(Mother))]
        public ICollection<Person> ChildrenFromMother { get; set; } = new List<Person>();

        [InverseProperty(nameof(Father))]
        public ICollection<Person> ChildrenFromFather { get; set; } = new List<Person>();

        [NotMapped]
        public IFormFile? PhotoFile { get; set; }
    }
}