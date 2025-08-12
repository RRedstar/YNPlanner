using DBConnect.View.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBConnect.Controller
{
    class MainController
    {
        public static AccountPage accountPage;
        public static PlanningPage planningPage;
    }

    class Session
    {
        public static bool IsAdmin = true;
    }
}
