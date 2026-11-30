using System;
using System.Web.UI;

namespace SampleTasks.Web
{
    public partial class SaleBanner : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BuyButton_Click(object sender, EventArgs e)
        {
            SaleLabel.Text = "Thanks for buying!";
        }
    }
}
