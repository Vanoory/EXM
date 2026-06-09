using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EXAM_EF.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string? Login { get; set; }
        [Required]
        [MaxLength(50)]
        public string? Password { get; set; }
        public override string ToString()
        {
            return $"{Login}";
        }
    }
}
