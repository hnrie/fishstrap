using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloxstrap.Exceptions
{
    internal class AssertionException : Exception
    {
        public AssertionException(string message)
            : base($"{message}\n\nHãy báo lỗi rồi mở lại {App.ProjectName}.")
        { 
        }
    }
}
