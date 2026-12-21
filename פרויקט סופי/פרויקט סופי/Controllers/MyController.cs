using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using פרויקט_סופי.Models;

namespace פרויקט_סופי.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MyController : ControllerBase
    {

        BL b = new BL();


        [HttpGet]
        [Route("GetAdView")]
        public IActionResult GetAdView()
        {
            return Ok(b.GetAdView());
        }

        [HttpGet]
        [Route("GetOuterCollectionView")]
        public IActionResult GetOuterCollectionView()
        {
            return Ok(b.GetOuterCollectionView());
        }

        [HttpGet]
        [Route("GetDetilesCollectionView")]
        public IActionResult GetDetilesCollectionView(int customerId)
        {
            return Ok(b.GetDetilesCollectionView(customerId));
        }

        


        [HttpGet]
        [Route("GetStatus")]
        public IActionResult GetStatus()
        {
            return Ok(b.GetStatus());
        }


        [HttpPut]
        [Route("ChangeStatusfor_Awaiting_payment/{publicationDateId}")]
        public IActionResult ChangeStatus(int publicationDateId, [FromBody] StatusUpdateRequest updatedStatus)
        {
            var result = b.ChangeStatus(publicationDateId, updatedStatus.newStatus);
            if (result == "success_Change_Status_TO_Awaiting_payment")
            {
                return Ok(new { message = "StatusAd updated successfully" });
            }
            return StatusCode(500, new { message = "Failed to update status" });
        }
        // מחלקה לקבלת אוביקט עבור עדכון לסטטוס ממתין לתשלום-8 וכן לעדכון עבור ביטול עיסקה סטטוס בוטל-9 
        public class StatusUpdateRequest
        {
            public int newStatus { get; set; }
        }

        [HttpPut]
        [Route("UpdateStatusFor_cancelled/{publicationDateId}")]

        public IActionResult CancelTransaction(int publicationDateId, [FromBody] StatusUpdateRequest updatedStatus)
        {
            var result = b.CancelTransaction(publicationDateId, updatedStatus.newStatus);
            if (result == "success_Update_Status_To_CancelTransaction")
            {
                return Ok(new { message = "status update successfully" });
            }
            return StatusCode(500, new { message = "Failed to update status" });

        }


       


        [HttpPost]
        [Route("AddCharge")]
        public IActionResult AddCharge([FromBody] Charges item)
        {

            var result =(b.AddCharge(item));
            if (result == "success_Add_Charge")
            {
                return Ok(new { message = "charge add successfully" });
            }
            return StatusCode(500, new { message = "Failed to add charge" });
       
        }

        [HttpPost("AddPaymentMethud{customerId}/{debitAmount}/{paymentMethod}/{details}/{userId}")]
        public IActionResult AddPaymentMethud(int customerId,decimal debitAmount, int paymentMethod,string details, int userId)
        {

            var result = (b.AddPaymentMethud(customerId, debitAmount, paymentMethod, details, userId)); ;
            if (result == "success_Add_Payment")
            {
                return Ok(new { message = "payment add successfully" });
            }
            return BadRequest (new { message = "Failed to add payment" });

        }


        [HttpPost]
        [Route("AddCustomer")]
        public IActionResult AddCustomer(NewCustomerDetiles customer)
        {
            //MeansCommunication m=new MeansCommunication();
            //m.SelectMean = 1;
            //customer.MeansCommunication = m;

            var result = (b.AddCustomer(customer));
            if (result == "success_Add_Customer")
            {
                return Ok(new { message = "customer add successfully" });
            }
            return StatusCode(500, new { message = "Failed to add customer" });

        }


        [HttpGet]
        [Route("CustomersView")]
        public IActionResult GetCustomersView()
        {
            return Ok(b.GetCustomersView());
        }

        [HttpGet]
        [Route("CustomerDetilesViewTab")]
        public IActionResult GetCustomerDetilesViewTab(int customerId)
        {
            return Ok(b.GetCustomerDetilesViewTab(customerId));
        }

        [HttpGet]
        [Route("CustomerChargesViewTab")]
        public IActionResult GetCustomerChargesViewTab(int customerId)
        {
            return Ok(b.GetCustomerChargesViewTab(customerId));
        }

        [HttpGet]
        [Route("CustomerPaymentsViewTab")]
        public IActionResult GetCustomerPaymentsViewTab(int customerId)
        {
            return Ok(b.GetCustomerPaymentsViewTab(customerId));
        }


        [HttpPost]
        [Route("LoadCustomerCredit")]
        public IActionResult LoadCustomerCredit([FromBody] CustomerCredit[] customer_Credit_Data)
        {

            var result = (b.LoadCustomerCredit(customer_Credit_Data));
            if (result == "success_LoadCustomerCredit")
            {
                return Ok(new { message = "LoadCustomerCredit finish successfully" });
            }
            return StatusCode(500, new { message = "Failed to LoadCustomerCredit" });

        }


        //[HttpGet]
        //[Route("GetMeansCommu")]
        //public IActionResult GetMeansCommu()
        //{
        //    return Ok(b.GetMeansCommu());
        //}

        [HttpGet("GetContent/{id}")]
        public IActionResult GetContent(int id)
        {
            return Ok(b.GetContent(id));
        }

        [HttpGet("GetAngegedContent/{id}")]
        public IActionResult GetAngegedContent(int id)
        {
            return Ok(b.GetAngegedContent(id));
        }



    }
}

   
