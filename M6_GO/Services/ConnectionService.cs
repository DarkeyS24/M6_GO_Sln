using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using M6_GO.MVVM.Models;
using SQLite;

namespace M6_GO.Services
{
    public class ConnectionService : IConnectionService
    {
        private SQLiteAsyncConnection conn;

        public async Task InitializeAsync()
        {
            await SetUpDB();
        }

        private async Task SetUpDB()
        {
            if (conn == null)
            {
                var fullPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "M3DB.db3");
                conn = new SQLiteAsyncConnection(fullPath);
                await conn.CreateTablesAsync(CreateFlags.None,typeof(Cuidador), typeof(Idoso), typeof(Atendimento));
            }
        }

        public async Task<int> AddAtendimentosAsync(Atendimento atendimento)
        {
            return await conn.InsertAsync(atendimento);
        }

        public async Task<List<Atendimento>> GetAtendimentosAsync()
        {
            var id = Preferences.Default.Get("userId", 0);
            return await conn.Table<Atendimento>().Where(a => a.User_Id == id).ToListAsync();
        }

        public async Task<bool> IsLoginAsync(string email, string senha)
        {
            var usuario = await conn.Table<Cuidador>().FirstOrDefaultAsync(a => a.Email == email && a.Senha_Hash == senha);
            if (usuario != null) 
            {
            Preferences.Default.Set("userId", usuario.Id);
            }
            return usuario != null;
        }

        public async Task<List<Idoso>> GetIdosos()
        {
            var id = Preferences.Default.Get("userId", 0);
            var response = await conn.Table<Atendimento>().Where(a => a.User_Id == id).ToListAsync();
            var idosos = response.Select(i => i.Elder_Id).Distinct();
            List<Idoso> ids = new List<Idoso>();
            foreach (var item in idosos)
            {
                var idoso = await conn.Table<Idoso>().FirstOrDefaultAsync(i => i.Id == item);
                if (idoso != null)
                {
                    ids.Add(idoso);
                }
            } 
            return ids;
        }
    }
}
