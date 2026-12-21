using Microsoft.Data.SqlClient;
using פרויקט_סופי.Models;

namespace פרויקט_סופי
{
    public class BL
    {
        DAL d = new DAL();
        //public int newStatus;

        private readonly ad_MAN2Context adMAN;

        public BL()
        {

            adMAN = new ad_MAN2Context();
        }


        public List<AdView> GetAdView()
        {
            return d.GetAdView().ToList();

        }

        public List<OuterCollectionView> GetOuterCollectionView()
        {
            return d.GetOuterCollectionView().ToList();

        }

        public List<DetilesCollectionView> GetDetilesCollectionView(int customerId)
        {
            return d.GetDetilesCollectionView(customerId).ToList();
        }




        public string GetStatus()
        {
            return d.GetStatus();

        }


        public string ChangeStatus(int publicationDateId, int newStatus)
        {
            return d.ChangeStatus(publicationDateId, newStatus);
        }

        public string CancelTransaction(int publicationDateId, int newStatus)
        {
            return d.CancelTransaction(publicationDateId, newStatus);
        }


        public string AddCharge(Charges item)
        {
            return d.AddCharge(item);

        }


        public string AddPaymentMethud(int customerId, decimal debitAmount, int paymentMethod, string details, int userId)
        {

            try
            {

                int paymentId = d.AddPayment(customerId, debitAmount, paymentMethod, details, userId);

                int paymentStatus = 0;
                int chargeId = 0;
                int idPayment = 0;
                //לנסות להפוך ל linq
                foreach (var row in adMAN.CustomerChargesTbls)
                {
                    if (row.CustomerId == customerId)
                    {
                        if (debitAmount == row.BalancePayment&&row.PaymentStatusId!=2)
                        {
                            paymentStatus = 2;
                            chargeId = row.CustomerChargeId;
                            idPayment = paymentId;
                            
                            d.ContinueAddPayment(paymentStatus, row.BalancePayment, chargeId, idPayment);
                            break;
                        }
                        else if (debitAmount > row.BalancePayment && row.PaymentStatusId != 2)
                        {
                            paymentStatus = 2;
                            chargeId = row.CustomerChargeId;
                            idPayment = paymentId;
                            d.ContinueAddPayment(paymentStatus, row.BalancePayment, chargeId, idPayment);
                            debitAmount = debitAmount - row.BalancePayment;
                            continue;
                        }

                        else if (debitAmount < row.BalancePayment && row.PaymentStatusId != 2)
                        {
                            paymentStatus = 3;
                            chargeId = row.CustomerChargeId;
                            idPayment = paymentId;
                            d.ContinueAddPayment(paymentStatus, debitAmount, chargeId, idPayment);
                            break;
                        }
                    }
                }


                return "success_Add_Payment";
                // החזרת הודעת הצלחה אם הכל עבד בהצלחה

            }

            catch (SqlException ex)
            {
                // טיפול בשגיאות במסד הנתונים
                return $"faild_Add_Payment: {ex.Message}"; // החזרת הודעת כישלון במקרה של תקלה
            }
        }

        public string AddCustomer(NewCustomerDetiles customer)
        {
            return d.AddCustomer(customer);

        }


        public List<CustomersView> GetCustomersView()
        {
            return d.GetCustomersView().ToList();

        }

        public List<CustomerDetilesTabView> GetCustomerDetilesViewTab(int customerId)
        {
            return d.GetCustomerDetilesViewTab(customerId).ToList();

        }

        public List<CustomerChargesTabView> GetCustomerChargesViewTab(int customerId)
        {
            return d.GetCustomerChargesViewTab(customerId).ToList();

        }

        public List<CustomerPaymentsTabView> GetCustomerPaymentsViewTab(int customerId)
        {
            return d.GetCustomerPaymentsViewTab(customerId).ToList();

        }

        public string LoadCustomerCredit(CustomerCredit[] customer_Credit_Data)
        {
            return d.LoadCustomerCredit(customer_Credit_Data);

        }

        //public List<string> GetMeansCommu()
        //{
        //    return d.GetMeansCommu().ToList();

        //}

        public List<contentAndName> GetContent(int id)
        {
            return d.GetContent(id);
        }

        public List<EngagedTbl> GetAngegedContent(int id)
        {
            return d.GetAngegedContent(id);
        }

    }
}
