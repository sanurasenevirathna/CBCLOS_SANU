using Authentication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.UserContext
{
    public interface IUserContextService
    {
        UserDetailsModal CurrentUser { get; }
    }
}
