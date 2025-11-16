using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL.Models
{
    public class LoginSuccessEventArgs : EventArgs
    {
        public KhachHang LoggedInUser { get; set; }

        public LoginSuccessEventArgs(KhachHang user)
        {
            LoggedInUser = user;
        }
    }
}
