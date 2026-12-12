using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Electrical_Store
{
    public static class Session
    {
        public static int CurrentUserRoleId { get; set; } = 0;
        public static int CurrentUserId { get; set; } = 0;
    }
}
