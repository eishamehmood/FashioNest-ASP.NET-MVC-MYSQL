using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    /*[Table("Category")] // Ensures the table name matches the desired SQL name
    public class Category
    {
        [Key]
        [Column("Id")] // Matches the column name in the table
        public string Id { get; set; }

        [Required]
        [Column("Type")] // Matches the column name in the table
        public string Type { get; set; }
    }*/

    public class Category
    {
        [Key]
        public string Id { get; set; }

        [Required]
        public string Type { get; set; }
    }
}
