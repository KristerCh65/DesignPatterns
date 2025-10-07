using Microsoft.AspNetCore.Mvc;
using Tools.Earn;

namespace DesingPatternsAsp.Controllers
{
    public class ProductDetailController : Controller
    {
        private EarnFactory _earnFactory;
        private ForeignEarnFactory _foreignEarnFactory;

        public ProductDetailController(LocalEarnFactory earnFactory, ForeignEarnFactory foreignEarnFactory)
        {
            _earnFactory = earnFactory;
            _foreignEarnFactory = foreignEarnFactory;
        }

        public IActionResult Index(decimal total)
        {

            //product
            var product = _earnFactory.GetEarn();
            var product2 = _foreignEarnFactory.GetEarn();

            ViewBag.Total = total + product.Earn(total);
            ViewBag.Total2 = total + product2.Earn(total);

            return View();
        }
    }
}
