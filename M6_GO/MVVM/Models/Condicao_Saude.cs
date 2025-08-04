using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M6_GO.MVVM.Models
{
    public class Condicao_Saude
    {
        public int Id { get; set; }
        public int Elder_Id { get; set; }
        public string Descricao { get; set; }

        public Idoso idoso { get; set; }
    }
}
