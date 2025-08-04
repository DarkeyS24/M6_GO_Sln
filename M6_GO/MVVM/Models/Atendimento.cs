using SQLite;

namespace M6_GO.MVVM.Models
{
    [Table("Atendimento")]
    public class Atendimento
    {

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int Elder_Id { get; set; }
        public int User_Id { get; set; }
        public DateTime Data_Hora { get; set; }

        [MaxLength(150)]
        public string Procedimento { get; set; }
        public string Observacoes { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        [Ignore]
        public virtual Idoso? Idoso { get; set; }

        [Ignore]
        public virtual Cuidador? Usuario { get; set; }
    }
}
