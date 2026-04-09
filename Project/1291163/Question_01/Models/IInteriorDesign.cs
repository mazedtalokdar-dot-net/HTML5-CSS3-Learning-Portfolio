using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_01.Models
{
    public interface IInteriorDesign
    {
        void AddInteriorDesign(params string[] design);
        string GetInteriorDesign();
    }
}
