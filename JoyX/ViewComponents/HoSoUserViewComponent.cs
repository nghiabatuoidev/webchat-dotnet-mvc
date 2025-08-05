using Microsoft.AspNetCore.Mvc;

namespace JoyX.ViewComponents
{
    public class HoSoUserViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
