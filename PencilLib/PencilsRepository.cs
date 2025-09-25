using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PencilLib
{
    public class PencilsRepository
    {
        private List<Pencil> pencils = new List<Pencil>();
        private int nextId = 1;

        public PencilsRepository()
        {
            // Initialize with some sample data
            pencils.Add(new Pencil { Id = nextId++, Length = 7, Color = "Red" });
            pencils.Add(new Pencil { Id = nextId++, Length = 8, Color = "Blue" });
            pencils.Add(new Pencil { Id = nextId++, Length = 6, Color = "Green" });
        }

        public Pencil Add(Pencil pencil)
        {
            pencil.ValidateLength();
            pencil.Id = nextId++;
            pencils.Add(pencil);
            return pencil;
        }
        public List<Pencil> GetAll()
        {
            return new List<Pencil>(pencils);
        }

        public Pencil? GetById(int id)
        {
            return pencils.FirstOrDefault(p => p.Id == id);
        }

        public Pencil? Update(int id, Pencil data)
        {
            data.ValidateLength();
            var pencil = GetById(id);
            if (pencil == null)
            {
                return null;
            }
            pencil.Length = data.Length;
            pencil.Color = data.Color;
            return pencil;
        }

        public Pencil? Delete(int id)
        {
            var pencil = GetById(id);
            if (pencil == null)
            {
                return null;
            }
            pencils.Remove(pencil);
            return pencil;
        }
    }
}
