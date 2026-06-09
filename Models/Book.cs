using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EXAM_EF.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Name { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Author { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Publisher { get; set; }
        public int Pages { get; set; }
        [MaxLength(50)]
        public string? Genre { get; set; }
        public int Year { get; set; }
        [Column(TypeName = "decimal")]
        public decimal CostPrice { get; set; }
        [Column(TypeName = "decimal")]
        public decimal Price { get; set; }
        public bool IsSequel { get; set; }
        public int Count { get; set; }
        public string? ReservedFor { get; set; }
        public override string ToString()
        {
            return $"{Name} - {Author} - {Price}";
        }
    }
}
