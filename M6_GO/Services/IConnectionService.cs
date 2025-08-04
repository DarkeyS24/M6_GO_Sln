using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using M6_GO.MVVM.Models;

namespace M6_GO.Services
{
    public interface IConnectionService
    {
        Task InitializeAsync();
        Task<bool> IsLoginAsync(string email, string senha);
        Task<List<Atendimento>> GetAtendimentosAsync();
        Task<int> AddAtendimentosAsync(Atendimento atendimento);
        Task<List<Idoso>> GetIdosos();
    }
}
