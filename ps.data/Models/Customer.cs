using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.Models
{
    /// <summary>
    /// Entity of customers
    /// </summary>
    public class Customer: BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        public int Age { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }
    }
}
