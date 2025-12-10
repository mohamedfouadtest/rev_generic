using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_Rev
{
    class  Employe
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public int salary {  get; set; }
        //public static bool operator == (Employe left, Employe right)
        //{
        //    return(left.ID==right.ID)&&(left.Name==right.Name)&&(left.salary==right.salary);
        //}
        //public static bool operator !=(Employe left, Employe right)
        //{
        //    return (left.ID != right.ID) || (left.Name != right.Name) || (left.salary != right.salary);
        //}
        public override bool Equals(object? obj)
        {
            Employe employe = (Employe) obj;//unsave casting
            return(this.ID== employe.ID)&&(this.Name== employe.Name)&&(this.salary == employe.salary);
        }
    }
}
