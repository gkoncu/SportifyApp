using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Shared.Constants
{
    public enum AttendanceStatus : byte
    {
        Unknown = 0,
        Present = 1,
        Absent = 2,
        Excused = 3,
        Late = 4
    }
}
