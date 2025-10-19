using System.ComponentModel.DataAnnotations.Schema;

namespace Ciberinfrastructura_web.Models
{
    [Table("catpersonal", Schema = "initial")]
    public class CatPersonal
    {
        [Column("id")]
        public int id { get; set; }

        [Column("name")]
        public string name { get; set; }

        [Column("cargo")]
        public string cargo { get; set; }

    }
}
