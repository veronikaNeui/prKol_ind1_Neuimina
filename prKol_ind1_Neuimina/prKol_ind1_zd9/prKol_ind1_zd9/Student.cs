using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind1_zd9
{
    internal class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Group { get; set; }
        public int Grade1 { get; set; }
        public int Grade2 { get; set; }
        public int Grade3 { get; set; }

        // Проверка успешной сдачи сессии (все оценки >= 3)
        public bool IsSessionPassed()
        {
            return Grade1 >= 3 && Grade2 >= 3 && Grade3 >= 3;
        }
        public override string ToString()
        {
            return $"{LastName} {FirstName} {Patronymic} | Группа: {Group} | Оценки: {Grade1}, {Grade2}, {Grade3} | {(IsSessionPassed() ? "Успевает" : "Не успевает")}";
        }

    }
}
