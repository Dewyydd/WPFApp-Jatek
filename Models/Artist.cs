using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jatek.Models
{
    [Table("artists")]
    public class Artist
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        [Column("debut_year")]
        public int? DebutYear { get; set; }
        [Column("member_count")]
        public int? MemberCount { get; set; }
        public string? Genre { get; set; }
        public string? Country { get; set; }
        public string? Gender { get; set; }
        public int? Popularity { get; set; }
    }
}
