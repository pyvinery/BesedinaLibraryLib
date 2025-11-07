using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryLib
{
    public class LibraryFunctions
    {
        private Random random = new Random();

        // название
        private string libraryName = "Городская библиотека г. Чита";

        // главный библиотекарь
        private string chiefLibrarian = "Иванова Мария Петровна";

        // список сотрудников
        private List<string> staff = new List<string>
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };

        // ФИО главного библиотекаря
        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }

        // название библиотеки
        public string GetLibraryName()
        {
            return libraryName;
        }

        // изменение главного библиотекаря
        public void SetChiefLibrarian(string fullname)
        {
            if (staff.Contains(fullname))
            {
                chiefLibrarian = fullname;
            }
            else
            {
                throw new ArgumentException("ФИО отсутствует в списке сотрудников.");
            }
        }

        // генерирует код
        public string GenerateBookCode(string category)
        {
            int number = random.Next(100, 10000);
            return $"{category}_{number}";
        }

        // список сотрудников
        public List<string> GetStaff()
        {
            return new List<string>(staff);
        }

        // новый сотрудник
        public void AddStaff(string fullname)
        {
            if (!staff.Contains(fullname))
                staff.Add(fullname);
        }
    }
}
