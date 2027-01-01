using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloxstrap.Exceptions
{
    internal class HttpResponseException : Exception
    {
        public HttpResponseMessage ResponseMessage { get; }

        public HttpResponseException(HttpResponseMessage responseMessage)
            : base($"Không thể kết nối với {responseMessage.RequestMessage!.RequestUri} (mã HTTP {(int)responseMessage.StatusCode})")
        {
            ResponseMessage = responseMessage;
        }
    }
}