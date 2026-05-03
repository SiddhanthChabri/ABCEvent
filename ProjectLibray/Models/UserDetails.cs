using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectLibray.Models
{
    public class UserDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, StringLength(35)]
        public string FirstName { get; set; }
        [Required, StringLength(35)]
        public string LastName { get; set; }
        [Required, StringLength(50)]
        public string EmailId { get; set; }
        [Required, StringLength(15)]
        public string Password { get; set; }
        [Required]
        public bool IsActive { get; set; } = true;


    }
}
