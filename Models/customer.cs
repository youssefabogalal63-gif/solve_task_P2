using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace solve_task_P2.Models
{
    internal class customer
    {
        public int CustomerId { get; set; }

        [MaxLength(100)]           
        public string Name { get; set; }

        [MaxLength(80)]
        [Column(TypeName = "varchar(80)")]      
        public string Email { get; set; }

        public string CreditCardNumber { get; set; }

        public List<sale> Sales { get; set; }

    }
}
