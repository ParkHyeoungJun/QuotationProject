using Microsoft.AspNetCore.Mvc;

namespace QuotationProject.ViewCompoents
{
    public class CopyrightViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
           return View();
        }
    }
}
