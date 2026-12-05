using ERPSolutions.DAL;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ERPSolutions.Controllers
{
    public class OnlinePaymentController : BaseController
    {
        private string PAYU_KEY = "H8MVuC";         // Test Key
        private string PAYU_SALT = "mBFLHexbnwj7IIUOqsnXYgrMnQzs8Wrh";
        private string PAYU_URL = "https://secure.payu.in/_payment";
        OnlinePayment_DAL OP = new OnlinePayment_DAL();

        public async Task<IActionResult> PayNow(string InvoiceId)
        {
            DataTable dt = new DataTable();
            try
            {


                dt = await Task.Run(() => OP.GetFeeDetails(InvoiceId, "LoadFeeAmount"));

                var Amount = dt.Rows[0]["Amount"].ToString();
                TempData["Amount"] = Amount;

                return RedirectToAction("StartPayment");
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }
        }
        public ActionResult StartPayment()
        {
            string txnid = Guid.NewGuid().ToString("N").Substring(0, 20);

            string amount = TempData["Amount"].ToString();  // Static amount
            string productinfo = "TestProduct";
            string firstname = "TestUser";

            string email = "test@test.com";

            // Hash sequence
            string hashString = PAYU_KEY + "|" + txnid + "|" + amount + "|" +
                                productinfo + "|" + firstname + "|" + email +
                                "|||||||||||" + PAYU_SALT;

            string hash = GenerateHash512(hashString);

            ViewBag.action = PAYU_URL;
            ViewBag.key = PAYU_KEY;
            ViewBag.txnid = txnid;
            ViewBag.amount = amount;
            ViewBag.productinfo = productinfo;
            ViewBag.firstname = firstname;
            ViewBag.email = email;
            ViewBag.phone = "9999999999";
            ViewBag.hash = hash;

            return View("SubmitToPayU");
        }

        public ActionResult PayUSuccess()
        {
            return Content("Payment Successful");
        }

        public ActionResult PayUFailure()
        {
            return Content("Payment Failed");
        }

        private string GenerateHash512(string text)
        {
            SHA512Managed sha512 = new SHA512Managed();
            byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(text));
            StringBuilder hash = new StringBuilder();

            foreach (byte b in hashBytes)
                hash.AppendFormat("{0:x2}", b);

            return hash.ToString();
        }
    }
}
