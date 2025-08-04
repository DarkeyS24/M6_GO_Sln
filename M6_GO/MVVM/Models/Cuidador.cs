
using SQLite;

namespace M6_GO.MVVM.Models
{
    [Table("Cuidador")]
    public class Cuidador
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(150)]
        public string Nome { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(255)]
        public string Senha_Hash { get; set; }

        [MaxLength(20)]
        public string Telefone { get; set; }

        [MaxLength(255)]
        public string Foto_Path { get; set; }
    }
}
