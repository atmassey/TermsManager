using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermsManager.Global
{
    public static class Globals
    {
        public static string ERROR = "ERROR";
        public static string SUCCESS = "SUCCESS";
        public static string CANCEL = "Cancel";
        public static string OK = "OK";
        public static string PERFORMANCE = "performance";
        public static string OBJECTIVE = "objective";
        public static string IN_PROGRESS = "In Progress";
        public static string DROPPED = "Dropped";
        public static string COMPLETE = "Completed";
        public static string NOT_STARTED = "Not Started";

        public static int  RandomNumber()
        {
            Random randomInt = new Random();
            return randomInt.Next();
        }
    }
}
