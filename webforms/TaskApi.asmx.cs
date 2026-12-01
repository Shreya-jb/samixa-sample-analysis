using System.Web.Services;

namespace SampleTasks.Web
{
    [WebService(Namespace = "http://sample.tasks/")]
    public class TaskApi : WebService
    {
        [WebMethod]
        public int GetOpenCount()
        {
            return 3;
        }

        [WebMethod]
        public string AddQuick(string title)
        {
            return title;
        }
    }
}
