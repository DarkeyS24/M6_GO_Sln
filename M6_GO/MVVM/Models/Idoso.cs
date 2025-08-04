using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace M6_GO.MVVM.Models
{
    [Table("Idoso")]
    public class Idoso
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(150)]
        public string Nome { get; set; }

        public DateTime Nascimento { get; set; }

        [MaxLength(255)]
        public string Foto_Path { get; set; }
        public decimal Peso_Kg { get; set; }
        public string Observacoes { get; set; }
        public string Resumo { get; set; }
    }
}
