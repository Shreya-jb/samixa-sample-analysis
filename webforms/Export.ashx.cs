using System.Web;

namespace SampleTasks.Web
{
    public class Export : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/csv";
            context.Response.Write("id,title\n");
        }

        public bool IsReusable => false;
    }
}
