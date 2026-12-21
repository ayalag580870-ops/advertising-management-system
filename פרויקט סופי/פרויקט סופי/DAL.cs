using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Build.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.SqlClient;
using פרויקט_סופי.Models;


namespace פרויקט_סופי
{
    public class DAL
    {
        private readonly ad_MAN2Context adMAN;

        public DAL()
        {

            adMAN = new ad_MAN2Context();
        }

        //שליפת תוכן טבלת מודעות וסינון לפי תאריך פרסום מודעה
        public List<AdView> GetAdView()
        {
            return adMAN.AdViews.OrderBy(av => av.PublicationDate).ToList();

        }

        public List<OuterCollectionView> GetOuterCollectionView()
        {
            return adMAN.OuterCollectionViews.ToList();

        }

        public List<DetilesCollectionView> GetDetilesCollectionView(int customerId)
        {
            return adMAN.DetilesCollectionViews.Where(dc => dc.CustomerId == customerId).ToList();

        }



        public string ChangeStatus(int publicationDateId, int newStatus)
        {
            // כאן יש להכניס את מחרוזת החיבור למסד הנתונים, המכילה את פרטי החיבור
            string connectionString = "Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True"; ;

            // יצירת אובייקט חיבור SqlConnection
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // פתיחת החיבור
                    connection.Open();

                    // יצירת פקודה SqlCommand לקריאה לפרוצדורה המאוחסנת
                    SqlCommand cmd = new SqlCommand("aUpdateStatusFor_Awaiting_payment", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // הוספת פרמטרים לפקודה
                    cmd.Parameters.AddWithValue("@publicationDateId", publicationDateId);
                    cmd.Parameters.AddWithValue("@updatedStatus", newStatus);

                    // ביצוע הפקודה
                    cmd.ExecuteNonQuery();

                    return "success_Change_Status_TO_Awaiting_payment"; // החזרת הודעת הצלחה אם הכל עבד בהצלחה
                }
                catch (SqlException ex)
                {
                    // טיפול בשגיאות במסד הנתונים
                    return $"faild_Change_Status_To_Awaiting_payment: {ex.Message}"; // החזרת הודעת כישלון במקרה של תקלה
                }

                finally
                {
                    // סגירת החיבור למסד הנתונים בכל מקרה
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }
        //
        public string GetStatus()
        {
            try
            {
                var adStatus = adMAN.AdvertisingAdTbls
                                   .Where(a => a.AdvertisingAdId == 3)
                                   .Select(a => a.StatusAd)
                                   .FirstOrDefault();

                if (adStatus != null)
                {
                    return adStatus.ToString(); // או אם תרצה להחזיר את הערך כמחרוזת תוכל להשתמש ב־adStatus.ToString()
                }
                else
                {
                    return "Status not found for Ad ID 4"; // או כל ערך אחר שתרצה להחזיר אם לא נמצא ה-status
                }
            }
            catch (Exception ex)
            {
                // טיפול בשגיאה כאן
                return "Error occurred: " + ex.Message; // או כל ערך אחר שתרצה להחזיר במקרה של חריגה
            }
        }


        public string CancelTransaction(int publicationDateId, int newStatus)
        {
            // כאן יש להכניס את מחרוזת החיבור למסד הנתונים, המכילה את פרטי החיבור
            string connectionString = "Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True"; ;

            // יצירת אובייקט חיבור SqlConnection
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // פתיחת החיבור
                    connection.Open();

                    // יצירת פקודה SqlCommand לקריאה לפרוצדורה המאוחסנת
                    SqlCommand cmd = new SqlCommand("aUpdateStatusFor_cancelled", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // הוספת פרמטרים לפקודה
                    cmd.Parameters.AddWithValue("@publicationDateId", publicationDateId);
                    cmd.Parameters.AddWithValue("@updatedStatus", newStatus);

                    // ביצוע הפקודה
                    cmd.ExecuteNonQuery();

                    return "success_Update_Status_To_CancelTransaction"; // החזרת הודעת הצלחה אם הכל עבד בהצלחה
                }
                catch (SqlException ex)
                {
                    // טיפול בשגיאות במסד הנתונים
                    return $"faild_Update_Status_To_CancelTransaction: {ex.Message}"; // החזרת הודעת כישלון במקרה של תקלה
                }

                finally
                {
                    // סגירת החיבור למסד הנתונים בכל מקרה
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }


        public string AddCharge(Charges item)
        {
            // כאן יש להכניס את מחרוזת החיבור למסד הנתונים, המכילה את פרטי החיבור
            string connectionString = "Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True"; 

            // יצירת אובייקט חיבור SqlConnection
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // פתיחת החיבור
                    connection.Open();

                    // יצירת פקודה SqlCommand לקריאה לפרוצדורה המאוחסנת
                    SqlCommand cmd = new SqlCommand("aAddCharge", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // הוספת פרמטרים לפקודה
                    cmd.Parameters.AddWithValue("@publicationDateId", item.publicationDateId);
                    if (item.EditedPrice != null)
                    {
                        cmd.Parameters.AddWithValue("@price", item.EditedPrice);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@price", item.price);
                    }

                    // ביצוע הפקודה
                    cmd.ExecuteNonQuery();

                    return "success_Add_Charge"; // החזרת הודעת הצלחה אם הכל עבד בהצלחה
                }
                catch (SqlException ex)
                {
                    // טיפול בשגיאות במסד הנתונים
                    return $"faild_Add_Charge: {ex.Message}"; // החזרת הודעת כישלון במקרה של תקלה
                }

                finally
                {
                    // סגירת החיבור למסד הנתונים בכל מקרה
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }


        public int AddPayment(int customerId, decimal debitAmount, int paymentMethod, string details,int userId)
        {
            //try
            //{
           
            // הגדרת פרמטר OUTPUT עבור הפרוצדורה המאוחסנת, טיפוס הנתונים הוא INT
            var outParam = new SqlParameter("@paymentId", SqlDbType.Int);

            // הגדרת כיוון הפרמטר ל-OUTPUT כך שהפרוצדורה תוכל להחזיר ערך דרך פרמטר זה
            outParam.Direction = ParameterDirection.Output;

            // יצירת מערך של פרמטרים עבור הפקודה, כאן יש רק פרמטר אחד (outParam)
            var parameters = new[] { outParam };

            // בניית מחרוזת הפקודה להפעלת הפרוצדורה המאוחסנת עם הערכים של הפרמטרים
            FormattableString addPayment = $"execute [dbo].[aAddPayment] {customerId}, {debitAmount}, {paymentMethod}, {details},{userId}, {outParam} OUT";

            // ביצוע הפקודה עם הפרמטרים במערך, כולל פרמטר ה-OUTPUT
            var data = adMAN.Database.ExecuteSqlRaw(addPayment.ToString(), parameters);

            // החזרת הערך של פרמטר ה-OUTPUT, שהוא ה-ID של התשלום שהתווסף
            return (int)outParam.Value;


            //    return "success_Add_Payment"; 
            //    // החזרת הודעת הצלחה אם הכל עבד בהצלחה
            //}

            //catch (SqlException ex)
            //{
            //    // טיפול בשגיאות במסד הנתונים
            //    return $"faild_Add_Payment: {ex.Message}"; // החזרת הודעת כישלון במקרה של תקלה
            //}
        }

        public void ContinueAddPayment(int paymentStatus,decimal debitAmount, int chargeId,int idPayment)
        {
            FormattableString continueAddPayment = $"execute[dbo].[aContinueAddPayment]{paymentStatus},{debitAmount},{chargeId},{idPayment}";

            adMAN.Database.ExecuteSqlRaw(continueAddPayment.ToString());
        }


        public string AddCustomer(NewCustomerDetiles customer)
        {
            try
            {
               


                DataTable MeansCommunicationTable = new DataTable();
                MeansCommunicationTable.Columns.Add("selectMean", typeof(int));
                MeansCommunicationTable.Columns.Add("details", typeof(string));
                MeansCommunicationTable.Columns.Add("main", typeof(bool));

                foreach (var mc in customer.meansCommunication)
                {
                   
                    //int SelectMeanValue = mc.selectMean;
                    //switch ( mc.selectMean)
                    //{
                    //    case "מייל":
                    //        SelectMeanValue = 1;
                    //        break;
                    //    case "טלפון":
                    //        SelectMeanValue = 2;
                    //        break;
                    //    case "פקס":
                    //        SelectMeanValue = 3;
                    //        break;
                    //}

                    
                    MeansCommunicationTable.Rows.Add(mc.selectMean, mc.details, mc.main);
                }
                //FormattableString addCustomer = $"execute[dbo].[aAddCustomer]'{customer.CustomerName}','{customer.CustomerType}','{customer.Identification}','{customer.Street}','{customer.City}',{customer.HouseNumber},{MeansCommunicationTable},'{customer.NameForInvoice}','{customer.CityForInvoice}','{customer.StreetForInvoice}','{HouseNumberForInvoice}'";

                //adMAN.Database.ExecuteSqlRaw(addCustomer.ToString());


                //string connectionString = "Server=localhost;Database=ad_MAN2;Trusted_Connection=True;";
                string connectionString = "Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True";


                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("dbo.aAddCustomer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customerName", customer.customerName);
                        command.Parameters.AddWithValue("@customerType", customer.customerType);
                        command.Parameters.AddWithValue("@identification", customer.identification);
                        command.Parameters.AddWithValue("@street", customer.street);
                        command.Parameters.AddWithValue("@city", customer.city);
                        command.Parameters.AddWithValue("@houseNumber", customer.houseNumber);
                        command.Parameters.AddWithValue("@meansCommunication", MeansCommunicationTable);
                        command.Parameters.AddWithValue("@nameForInvoice", customer.nameForInvoice);
                        command.Parameters.AddWithValue("@cityForInvoice", customer.cityForInvoice);
                        command.Parameters.AddWithValue("@streetForInvoice", customer.streetForInvoice);
                        command.Parameters.AddWithValue("@houseNumberForInvoice", customer.houseNumberForInvoice);

                        command.ExecuteNonQuery();
                    }
                }


                return "success_Add_Customer";
            }

            catch (SqlException ex)
            {
              return  $"faild_Add_Customer: {ex.Message}";
            }
        }

        public List<CustomersView> GetCustomersView()
        {
            return adMAN.CustomersViews.ToList();

        }

        public List<CustomerDetilesTabView> GetCustomerDetilesViewTab(int customerId)
        {
            return adMAN.CustomerDetilesTabViews.Where(cd => cd.CustomerId == customerId).ToList();
        }

        public List<CustomerChargesTabView> GetCustomerChargesViewTab(int customerId)
        {
            return adMAN.CustomerChargesTabViews.Where(cc => cc.CustomerId == customerId).ToList();

        }

        public List<CustomerPaymentsTabView> GetCustomerPaymentsViewTab(int customerId)
        {
            return adMAN.CustomerPaymentsTabViews.Where(cc => cc.CustomerId == customerId).ToList();
        }


        public string LoadCustomerCredit(CustomerCredit[] customer_Credit_Data)
        {
            try
            {
                DataTable SubscriptionCustomersTable = new DataTable();
                SubscriptionCustomersTable.Columns.Add("CustomerId", typeof(int));
                SubscriptionCustomersTable.Columns.Add("SumCreditCard", typeof(decimal));

                foreach (var sc in customer_Credit_Data)
                {
                    SubscriptionCustomersTable.Rows.Add(sc.CustomerId, sc.SumCreditCard);
                }

                string connectionString = "Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True"; ;


                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("dbo.aLoadCustomerCredit", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        
                        command.Parameters.AddWithValue("@CreditCustomerData", SubscriptionCustomersTable);
                       

                        command.ExecuteNonQuery();
                    }
                }



                return "success_LoadCustomerCredit";
            }
             
            catch (SqlException ex)
            {
                return $"faild_LoadCustomerCredit: {ex.Message}";
            }
        }


        //public List<string> GetMeansCommu()
        //{
        //    return adMAN.MeansOfCommunicationTypesTbls.Select(mc => mc.Means_Of_Communication_Type_Description.ToString()).ToList();
        //}


        //public List<string?> GetMeansCommu()
        //{
        //    return adMAN.MeansOfCommunicationTypesTbls
        //                .Where(mc => mc.Means_Of_Communication_Type_Description != null)
        //                .Select(mc => mc.Means_Of_Communication_Type_Description!.ToString())
        //                .ToList();
        //}


        public List<contentAndName> GetContent(int id)
        {
            var ad = adMAN.AdvertisingAdTbls.Select(x => new contentAndName
            {
                content = x.Content,
                ad_name = x.AdName,
                adId = x.AdvertisingAdId,
                size = x.SizeId,
                location = x.LocationId,
                section = x.SectionId,
                bold = x.Bold,

            }).Where(x => x.adId == id).ToList();
            return ad;

        }

        public List<EngagedTbl> GetAngegedContent(int id)
        {
            var ad = adMAN.EngagedTbls.Where(x => x.AdId == id).ToList();
            return ad;
        }


    }
}




