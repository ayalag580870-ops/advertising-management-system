using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace פרויקט_סופי.Models
{
    public partial class ad_MAN2Context : DbContext
    {
        public ad_MAN2Context()
        {
        }

        public ad_MAN2Context(DbContextOptions<ad_MAN2Context> options)
            : base(options)
        {
        }

        public virtual DbSet<AdTypesTbl> AdTypesTbls { get; set; } = null!;
        public virtual DbSet<AdView> AdViews { get; set; } = null!;
        public virtual DbSet<AdvertisingAdTbl> AdvertisingAdTbls { get; set; } = null!;
        public virtual DbSet<ApprovalsAdTbl> ApprovalsAdTbls { get; set; } = null!;
        public virtual DbSet<ApprovalsTbl> ApprovalsTbls { get; set; } = null!;
        public virtual DbSet<ChargesByPaymentsTbl> ChargesByPaymentsTbls { get; set; } = null!;
        public virtual DbSet<CustomerChargesTabView> CustomerChargesTabViews { get; set; } = null!;
        public virtual DbSet<CustomerChargesTbl> CustomerChargesTbls { get; set; } = null!;
        public virtual DbSet<CustomerDetilesTabView> CustomerDetilesTabViews { get; set; } = null!;
        public virtual DbSet<CustomerPaymentsTabView> CustomerPaymentsTabViews { get; set; } = null!;
        public virtual DbSet<CustomersMeansOfCommunicationTbl> CustomersMeansOfCommunicationTbls { get; set; } = null!;
        public virtual DbSet<CustomersTbl> CustomersTbls { get; set; } = null!;
        public virtual DbSet<CustomersTypesTbl> CustomersTypesTbls { get; set; } = null!;
        public virtual DbSet<CustomersView> CustomersViews { get; set; } = null!;
        public virtual DbSet<DescSizesTbl> DescSizesTbls { get; set; } = null!;
        public virtual DbSet<DetilesCollectionView> DetilesCollectionViews { get; set; } = null!;
        public virtual DbSet<EngagedTbl> EngagedTbls { get; set; } = null!;
        public virtual DbSet<InnerViewAwaitingPublicationAdCount> InnerViewAwaitingPublicationAdCounts { get; set; } = null!;
        public virtual DbSet<InnerViewDebtForCustomer> InnerViewDebtForCustomers { get; set; } = null!;
        public virtual DbSet<InnerViewGeneralAdCount> InnerViewGeneralAdCounts { get; set; } = null!;
        public virtual DbSet<LocationTbl> LocationTbls { get; set; } = null!;
        public virtual DbSet<MeansOfCommunicationTypesTbl> MeansOfCommunicationTypesTbls { get; set; } = null!;
        public virtual DbSet<MwGetAdsDetailsView> MwGetAdsDetailsViews { get; set; } = null!;
        public virtual DbSet<MwGetUserDetailsView> MwGetUserDetailsViews { get; set; } = null!;
        public virtual DbSet<MwyomanAd> MwyomanAds { get; set; } = null!;
        public virtual DbSet<MwyomanAdview> MwyomanAdviews { get; set; } = null!;
        public virtual DbSet<NechamiViewAd> NechamiViewAds { get; set; } = null!;
        public virtual DbSet<OuterCollectionView> OuterCollectionViews { get; set; } = null!;
        public virtual DbSet<PaymentMethodsTbl> PaymentMethodsTbls { get; set; } = null!;
        public virtual DbSet<PaymentStatusesTbl> PaymentStatusesTbls { get; set; } = null!;
        public virtual DbSet<PaymentsTbl> PaymentsTbls { get; set; } = null!;
        public virtual DbSet<PriceListTbl> PriceListTbls { get; set; } = null!;
        public virtual DbSet<PublicatioDatesTbl> PublicatioDatesTbls { get; set; } = null!;
        public virtual DbSet<RolesTbl> RolesTbls { get; set; } = null!;
        public virtual DbSet<SectionsTbl> SectionsTbls { get; set; } = null!;
        public virtual DbSet<SizesTbl> SizesTbls { get; set; } = null!;
        public virtual DbSet<StatusAdTbl> StatusAdTbls { get; set; } = null!;
        public virtual DbSet<StatusApprovalTbl> StatusApprovalTbls { get; set; } = null!;
        public virtual DbSet<UsersMeansOfCommunicationTbl> UsersMeansOfCommunicationTbls { get; set; } = null!;
        public virtual DbSet<UsersTbl> UsersTbls { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=ad_MAN2;Integrated Security=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdTypesTbl>(entity =>
            {
                entity.HasKey(e => e.AdTypeId)
                    .HasName("PK__Ad_Types__8FFBCEF13C3DEDA5");

                entity.ToTable("Ad_Types_tbl");

                entity.Property(e => e.AdTypeId).HasColumnName("Ad_type_ID");

                entity.Property(e => e.AdTypeDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Ad_type_Description");
            });

            modelBuilder.Entity<AdView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("adView");

                entity.Property(e => e.AdId).HasColumnName("adId");

                entity.Property(e => e.ContactDetails)
                    .IsUnicode(false)
                    .HasColumnName("contactDetails");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("customerName");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("price");

                entity.Property(e => e.PublicationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("publicationDate");

                entity.Property(e => e.PublicationDateId).HasColumnName("publicationDateId");

                entity.Property(e => e.SizeAndLocation)
                    .HasMaxLength(138)
                    .IsUnicode(false)
                    .HasColumnName("sizeAndLocation");
            });

            modelBuilder.Entity<AdvertisingAdTbl>(entity =>
            {
                entity.HasKey(e => e.AdvertisingAdId)
                    .HasName("PK__Advertis__5475BC468732DD0C");

                entity.ToTable("Advertising_ad_tbl");

                entity.Property(e => e.AdvertisingAdId).HasColumnName("Advertising_ad_ID");

                entity.Property(e => e.AdName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Ad_Name");

                entity.Property(e => e.AdTypeId).HasColumnName("Ad_type_ID");

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.LocationId).HasColumnName("Location_ID");

                entity.Property(e => e.Note).IsUnicode(false);

                entity.Property(e => e.OrderDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Order_date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.SectionId).HasColumnName("Section_ID");

                entity.Property(e => e.SizeId).HasColumnName("Size_ID");

                entity.Property(e => e.StatusAd).HasColumnName("Status_Ad");

                entity.HasOne(d => d.AdType)
                    .WithMany(p => p.AdvertisingAdTbls)
                    .HasForeignKey(d => d.AdTypeId)
                    .HasConstraintName("FK__Advertisi__Ad_ty__02FC7413");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.AdvertisingAdTbls)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Advertisi__Custo__03F0984C");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.AdvertisingAdTbls)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK__Advertisi__Locat__04E4BC85");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.AdvertisingAdTbls)
                    .HasForeignKey(d => d.SectionId)
                    .HasConstraintName("FK__Advertisi__Secti__05D8E0BE");

                entity.HasOne(d => d.StatusAdNavigation)
                    .WithMany(p => p.AdvertisingAdTbls)
                    .HasForeignKey(d => d.StatusAd)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Advertisi__Statu__07C12930");
            });

            modelBuilder.Entity<ApprovalsAdTbl>(entity =>
            {
                entity.HasKey(e => e.ApprovalId1)
                    .HasName("PK__Approval__0C0849A42D3AF384");

                entity.ToTable("Approvals_ad_tbl");

                entity.Property(e => e.ApprovalId1).HasColumnName("approvalId");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.ApprovalId).HasColumnName("Approval_id");

                entity.Property(e => e.DateCompletion)
                    .HasColumnType("datetime")
                    .HasColumnName("Date_completion");

                entity.Property(e => e.DatePublicatioId).HasColumnName("Date_Publicatio_ID");

                entity.Property(e => e.StatusApprovalId).HasColumnName("Status_approval_id");

                entity.Property(e => e.UserId).HasColumnName("User_Id");

                entity.HasOne(d => d.Ad)
                    .WithMany(p => p.ApprovalsAdTbls)
                    .HasForeignKey(d => d.AdId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Ad_ID__0B91BA14");

                entity.HasOne(d => d.Approval)
                    .WithMany(p => p.ApprovalsAdTbls)
                    .HasForeignKey(d => d.ApprovalId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Appro__0C85DE4D");

                entity.HasOne(d => d.DatePublicatio)
                    .WithMany(p => p.ApprovalsAdTbls)
                    .HasForeignKey(d => d.DatePublicatioId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Date___0D7A0286");

                entity.HasOne(d => d.StatusApproval)
                    .WithMany(p => p.ApprovalsAdTbls)
                    .HasForeignKey(d => d.StatusApprovalId)
                    .HasConstraintName("FK__Approvals__Statu__607251E5");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ApprovalsAdTbls)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Approvals__User___0E6E26BF");
            });

            modelBuilder.Entity<ApprovalsTbl>(entity =>
            {
                entity.HasKey(e => e.ApprovalId)
                    .HasName("PK__Approval__B0CE4C609A9B9B25");

                entity.ToTable("Approvals_tbl");

                entity.Property(e => e.ApprovalId).HasColumnName("Approval_id");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.DescriptionApproval)
                    .IsUnicode(false)
                    .HasColumnName("Description_approval");

                entity.Property(e => e.DescriptionRejection)
                    .IsUnicode(false)
                    .HasColumnName("Description_rejection");

                entity.Property(e => e.DescriptionWaiting).HasColumnName("Description_waiting");

                entity.Property(e => e.IfCertainDate).HasColumnName("If_certain_date");

                entity.Property(e => e.RoleId).HasColumnName("Role_id");

                entity.Property(e => e.StatusApprovalId).HasColumnName("Status_approval_id");

                entity.Property(e => e.StatusRejectionId).HasColumnName("Status_rejection_id");

                entity.HasOne(d => d.DescriptionWaitingNavigation)
                    .WithMany(p => p.ApprovalsTblDescriptionWaitingNavigations)
                    .HasForeignKey(d => d.DescriptionWaiting)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Descr__0F624AF8");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.ApprovalsTbls)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Role___10566F31");

                entity.HasOne(d => d.StatusApproval)
                    .WithMany(p => p.ApprovalsTblStatusApprovals)
                    .HasForeignKey(d => d.StatusApprovalId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Statu__114A936A");

                entity.HasOne(d => d.StatusRejection)
                    .WithMany(p => p.ApprovalsTblStatusRejections)
                    .HasForeignKey(d => d.StatusRejectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Approvals__Statu__123EB7A3");
            });

            modelBuilder.Entity<ChargesByPaymentsTbl>(entity =>
            {
                entity.HasKey(e => e.ChargeByPaymentsId)
                    .HasName("PK__Charges___11A83C850709BDB2");

                entity.ToTable("Charges_By_Payments__tbl");

                entity.Property(e => e.ChargeByPaymentsId).HasColumnName("Charge_By_Payments_Id");

                entity.Property(e => e.CustomerChargeId).HasColumnName("Customer_Charge_Id");

                entity.Property(e => e.PaymentId).HasColumnName("Payment_Id");

                entity.Property(e => e.Sum).HasColumnType("money");

                entity.HasOne(d => d.CustomerCharge)
                    .WithMany(p => p.ChargesByPaymentsTbls)
                    .HasForeignKey(d => d.CustomerChargeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Charges_B__Custo__1332DBDC");

                entity.HasOne(d => d.Payment)
                    .WithMany(p => p.ChargesByPaymentsTbls)
                    .HasForeignKey(d => d.PaymentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Charges_B__Payme__14270015");
            });

            modelBuilder.Entity<CustomerChargesTabView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CustomerChargesTabView");

                entity.Property(e => e.AdId).HasColumnName("adId");

                entity.Property(e => e.BillingDate)
                    .HasColumnType("datetime")
                    .HasColumnName("billingDate");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.Location)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("location");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("price");

                entity.Property(e => e.Size)
                    .HasMaxLength(86)
                    .IsUnicode(false)
                    .HasColumnName("size");

                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("status");
            });

            modelBuilder.Entity<CustomerChargesTbl>(entity =>
            {
                entity.HasKey(e => e.CustomerChargeId)
                    .HasName("PK__Customer__35516CA9407C961B");

                entity.ToTable("Customer_Charges_tbl");

                entity.Property(e => e.CustomerChargeId).HasColumnName("Customer_Charge_Id");

                entity.Property(e => e.BalancePayment)
                    .HasColumnType("money")
                    .HasColumnName("balance_payment");

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DebitAmount)
                    .HasColumnType("money")
                    .HasColumnName("Debit_Amount");

                entity.Property(e => e.PaymentStatusId).HasColumnName("Payment_Status_Id");

                entity.Property(e => e.PublicationDateId).HasColumnName("Publication_Date_Id");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerChargesTbls)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customer___Custo__151B244E");

                entity.HasOne(d => d.PaymentStatus)
                    .WithMany(p => p.CustomerChargesTbls)
                    .HasForeignKey(d => d.PaymentStatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customer___Payme__160F4887");

                entity.HasOne(d => d.PublicationDate)
                    .WithMany(p => p.CustomerChargesTbls)
                    .HasForeignKey(d => d.PublicationDateId)
                    .HasConstraintName("FK__Customer___Publi__17036CC0");
            });

            modelBuilder.Entity<CustomerDetilesTabView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CustomerDetilesTabView");

                entity.Property(e => e.City)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("city");

                entity.Property(e => e.ContactDetails)
                    .IsUnicode(false)
                    .HasColumnName("contactDetails");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("customerName");

                entity.Property(e => e.CustomerType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("customerType");

                entity.Property(e => e.DetilesInvoice)
                    .IsUnicode(false)
                    .HasColumnName("detilesInvoice");

                entity.Property(e => e.HouseNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("houseNumber");

                entity.Property(e => e.Identification)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("identification");

                entity.Property(e => e.Street)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("street");
            });

            modelBuilder.Entity<CustomerPaymentsTabView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CustomerPaymentsTabView");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.Date)
                    .HasColumnType("datetime")
                    .HasColumnName("date");

                entity.Property(e => e.Detiles)
                    .IsUnicode(false)
                    .HasColumnName("detiles");

                entity.Property(e => e.Sum)
                    .HasColumnType("money")
                    .HasColumnName("sum");

                entity.Property(e => e.TypeOfCollection)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("type_of_collection");

                entity.Property(e => e.UserName)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("userName");
            });

            modelBuilder.Entity<CustomersMeansOfCommunicationTbl>(entity =>
            {
                entity.HasKey(e => e.MeansOfCommunicationId)
                    .HasName("PK__Customer__7579A8DA3908AF53");

                entity.ToTable("Customers_Means_Of_Communication_tbl");

                entity.Property(e => e.MeansOfCommunicationId).HasColumnName("Means_Of_Communication_Id");

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.MeansOfCommunicationTypeId).HasColumnName("Means_Of_Communication_Type_Id");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomersMeansOfCommunicationTbls)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customers__Custo__17F790F9");

                entity.HasOne(d => d.MeansOfCommunicationType)
                    .WithMany(p => p.CustomersMeansOfCommunicationTbls)
                    .HasForeignKey(d => d.MeansOfCommunicationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customers__Means__18EBB532");
            });

            modelBuilder.Entity<CustomersTbl>(entity =>
            {
                entity.HasKey(e => e.CustomerId)
                    .HasName("PK__Customer__8CB286B9999FBC55");

                entity.ToTable("Customers_tbl");

                entity.HasIndex(e => e.Identification, "UQ__Customer__724F06FDE8E84162")
                    .IsUnique();

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.City)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.CustomerCreditBalance)
                    .HasColumnType("money")
                    .HasColumnName("Customer_Credit_Balance")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("Customer_Name");

                entity.Property(e => e.CustomersTypeId).HasColumnName("Customers_Type_Id");

                entity.Property(e => e.HouseNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("House_Number");

                entity.Property(e => e.Identification)
                    .HasMaxLength(9)
                    .IsUnicode(false);

                entity.Property(e => e.InvoiceDetails)
                    .IsUnicode(false)
                    .HasColumnName("invoice_details");

                entity.Property(e => e.Street)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.HasOne(d => d.CustomersType)
                    .WithMany(p => p.CustomersTbls)
                    .HasForeignKey(d => d.CustomersTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customers__Custo__08B54D69");
            });

            modelBuilder.Entity<CustomersTypesTbl>(entity =>
            {
                entity.HasKey(e => e.CustomersTypeId)
                    .HasName("PK__Customer__627C5E27D0D9C69A");

                entity.ToTable("Customers_Types_tbl");

                entity.Property(e => e.CustomersTypeId).HasColumnName("Customers_Type_Id");

                entity.Property(e => e.CustomersTypeDescription)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Customers_Type__Description");
            });

            modelBuilder.Entity<CustomersView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("customersView");

                entity.Property(e => e.AwaitingPublicationAdCount).HasColumnName("awaitingPublicationAdCount");

                entity.Property(e => e.ContactDetails)
                    .IsUnicode(false)
                    .HasColumnName("contactDetails");

                entity.Property(e => e.CustomerCreditBalance)
                    .HasColumnType("money")
                    .HasColumnName("customerCreditBalance");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("customerName");

                entity.Property(e => e.DebtForCustomer)
                    .HasColumnType("money")
                    .HasColumnName("debtForCustomer");

                entity.Property(e => e.GeneralAdCount).HasColumnName("generalAdCount");
            });

            modelBuilder.Entity<DescSizesTbl>(entity =>
            {
                entity.HasKey(e => e.DescriptionSizeId)
                    .HasName("PK__Desc_siz__17847A7703D37250");

                entity.ToTable("Desc_sizes_tbl");

                entity.Property(e => e.DescriptionSizeId)
                    .ValueGeneratedNever()
                    .HasColumnName("Description_size_ID");

                entity.Property(e => e.DescriptionSize)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Description_size");
            });

            modelBuilder.Entity<DetilesCollectionView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("detilesCollectionView");

                entity.Property(e => e.AdId).HasColumnName("adId");

                entity.Property(e => e.BalancePayment)
                    .HasColumnType("money")
                    .HasColumnName("balancePayment");

                entity.Property(e => e.BillingDate)
                    .HasColumnType("datetime")
                    .HasColumnName("billingDate");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("price");

                entity.Property(e => e.PublicationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("publicationDate");

                entity.Property(e => e.SizeAndLocation)
                    .HasMaxLength(138)
                    .IsUnicode(false)
                    .HasColumnName("sizeAndLocation");
            });

            modelBuilder.Entity<EngagedTbl>(entity =>
            {
                entity.HasKey(e => e.EngagedId)
                    .HasName("PK__Engaged___43E86A5E65BBA816");

                entity.ToTable("Engaged_tbl");

                entity.Property(e => e.EngagedId).HasColumnName("Engaged_ID");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.AddresGroom)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("Addres_groom");

                entity.Property(e => e.AddressBride)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("Address_bride");

                entity.Property(e => e.BrideFname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Bride_fname");

                entity.Property(e => e.BrideLname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Bride_lname");

                entity.Property(e => e.EngagedDate)
                    .IsUnicode(false)
                    .HasColumnName("Engaged_date");

                entity.Property(e => e.GroomFname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Groom_fname");

                entity.Property(e => e.GroomLname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Groom_lname");

                entity.Property(e => e.ParentBride)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Parent_bride");

                entity.Property(e => e.ParentGroom)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Parent_groom");

                entity.Property(e => e.Seminar)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.Yeshiva)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.Ad)
                    .WithMany(p => p.EngagedTbls)
                    .HasForeignKey(d => d.AdId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Engaged_t__Ad_ID__19DFD96B");
            });

            modelBuilder.Entity<InnerViewAwaitingPublicationAdCount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("innerView_Awaiting_publication_ad_count");

                entity.Property(e => e.AwaitingPublicationAdCount).HasColumnName("awaitingPublicationAdCount");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");
            });

            modelBuilder.Entity<InnerViewDebtForCustomer>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("innerView_Debt_for_customer");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.DebtForCustomer)
                    .HasColumnType("money")
                    .HasColumnName("debtForCustomer");
            });

            modelBuilder.Entity<InnerViewGeneralAdCount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("innerView_General_ad_count");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.GeneralAdCount).HasColumnName("generalAdCount");
            });

            modelBuilder.Entity<LocationTbl>(entity =>
            {
                entity.HasKey(e => e.LocationId)
                    .HasName("PK__Location__D2BA00C28E37762E");

                entity.ToTable("Location_tbl");

                entity.Property(e => e.LocationId).HasColumnName("Location_ID");

                entity.Property(e => e.LocationDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Location_Description");
            });

            modelBuilder.Entity<MeansOfCommunicationTypesTbl>(entity =>
            {
                entity.HasKey(e => e.MeansOfCommunicationTypeId)
                    .HasName("PK__Means_Of__4C3ADE26919CB044");

                entity.ToTable("Means_Of_Communication_Types_tbl");

                entity.Property(e => e.MeansOfCommunicationTypeId).HasColumnName("Means_Of_Communication_Type_Id");

                entity.Property(e => e.MeansOfCommunicationTypeDescription)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Means_Of_Communication_Type_Description");
            });

            modelBuilder.Entity<MwGetAdsDetailsView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("MwGetAdsDetailsView");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DatePublicatioId).HasColumnName("Date_Publicatio_ID");

                entity.Property(e => e.Kategory)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("kategory");

                entity.Property(e => e.Location)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("location");

                entity.Property(e => e.Size)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("size");

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("status");
            });

            modelBuilder.Entity<MwGetUserDetailsView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("MwGetUserDetailsView");

                entity.Property(e => e.DescriptionRole)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Description_role");

                entity.Property(e => e.FullName)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("Full_Name");

                entity.Property(e => e.LastDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Last_Date");

                entity.Property(e => e.MainCommunication)
                    .IsUnicode(false)
                    .HasColumnName("mainCommunication");

                entity.Property(e => e.Password)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UserId).HasColumnName("User_Id");

                entity.Property(e => e.UserName)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("User_name");
            });

            modelBuilder.Entity<MwyomanAd>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("MWYomanAd");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.ApprovalId).HasColumnName("Approval_id");

                entity.Property(e => e.ApprovalId1).HasColumnName("approvalId");

                entity.Property(e => e.DateCompletion)
                    .HasColumnType("datetime")
                    .HasColumnName("Date_completion");

                entity.Property(e => e.DatePublicatioId).HasColumnName("Date_Publicatio_ID");

                entity.Property(e => e.DescriptionStatusApproval)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("Description_Status_approval");

                entity.Property(e => e.Statusad)
                    .IsUnicode(false)
                    .HasColumnName("statusad");

                entity.Property(e => e.UserName)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("User_name");
            });

            modelBuilder.Entity<MwyomanAdview>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("MWYomanAdview");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.Approval)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.DateCompletion)
                    .HasColumnType("datetime")
                    .HasColumnName("Date_completion");

                entity.Property(e => e.DatePublicatioId).HasColumnName("Date_Publicatio_ID");

                entity.Property(e => e.Statusad)
                    .IsUnicode(false)
                    .HasColumnName("statusad");

                entity.Property(e => e.UserName)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("User_name");
            });

            modelBuilder.Entity<NechamiViewAd>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("NechamiViewAd");

                entity.Property(e => e.AdId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("adId");

                entity.Property(e => e.Ategory)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ategory");

                entity.Property(e => e.Customer)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("customer");

                entity.Property(e => e.Date)
                    .HasColumnType("datetime")
                    .HasColumnName("date");

                entity.Property(e => e.Location)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("location");

                entity.Property(e => e.Size)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("size");

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("status");
            });

            modelBuilder.Entity<OuterCollectionView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("outerCollectionView");

                entity.Property(e => e.BillingDate).HasMaxLength(4000);

                entity.Property(e => e.ContactDetails)
                    .IsUnicode(false)
                    .HasColumnName("contactDetails");

                entity.Property(e => e.CreditCardBalance)
                    .HasColumnType("money")
                    .HasColumnName("creditCardBalance");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("customerName");

                entity.Property(e => e.Sum)
                    .HasColumnType("money")
                    .HasColumnName("sum");
            });

            modelBuilder.Entity<PaymentMethodsTbl>(entity =>
            {
                entity.HasKey(e => e.PaymentMethodId)
                    .HasName("PK__Payment___781302A6DB31E831");

                entity.ToTable("Payment_Methods_tbl");

                entity.Property(e => e.PaymentMethodId).HasColumnName("Payment_Method_Id");

                entity.Property(e => e.PaymentMethodDescription)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Payment_Method_Description");
            });

            modelBuilder.Entity<PaymentStatusesTbl>(entity =>
            {
                entity.HasKey(e => e.PaymentStatusId)
                    .HasName("PK__Payment___63CF7B59138973C3");

                entity.ToTable("Payment_Statuses_tbl");

                entity.Property(e => e.PaymentStatusId).HasColumnName("Payment_Status_Id");

                entity.Property(e => e.PaymentStatusDescription)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Payment_Status_Description");
            });

            modelBuilder.Entity<PaymentsTbl>(entity =>
            {
                entity.HasKey(e => e.PaymentId)
                    .HasName("PK__Payments__DA6C7FC1C6BDD458");

                entity.ToTable("Payments_tbl");

                entity.Property(e => e.PaymentId).HasColumnName("Payment_Id");

                entity.Property(e => e.CustomerId).HasColumnName("Customer_ID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DebitAmount)
                    .HasColumnType("money")
                    .HasColumnName("Debit_Amount");

                entity.Property(e => e.Detiles).IsUnicode(false);

                entity.Property(e => e.PaymentMethodId).HasColumnName("Payment_Method_Id");

                entity.Property(e => e.UserId).HasColumnName("User_id");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.PaymentsTbls)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Payments___Custo__1AD3FDA4");

                entity.HasOne(d => d.PaymentMethod)
                    .WithMany(p => p.PaymentsTbls)
                    .HasForeignKey(d => d.PaymentMethodId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Payments___Payme__1BC821DD");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.PaymentsTbls)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Payments___User___1CBC4616");
            });

            modelBuilder.Entity<PriceListTbl>(entity =>
            {
                entity.HasKey(e => e.PriceId)
                    .HasName("PK__Price_li__A4821BF2B0560D96");

                entity.ToTable("Price_list_tbl");

                entity.Property(e => e.PriceId).HasColumnName("Price_ID");

                entity.Property(e => e.AdTypeId).HasColumnName("Ad_type_ID");

                entity.Property(e => e.LocationId).HasColumnName("Location_ID");

                entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.SectionId).HasColumnName("Section_ID");

                entity.Property(e => e.SizeId).HasColumnName("Size_ID");

                entity.HasOne(d => d.Size)
                    .WithMany(p => p.PriceListTbls)
                    .HasForeignKey(d => d.SizeId)
                    .HasConstraintName("FK__Price_lis__Size___625A9A57");
            });

            modelBuilder.Entity<PublicatioDatesTbl>(entity =>
            {
                entity.HasKey(e => e.DatePublicatioId)
                    .HasName("PK__Publicat__7C19A300BD1BE937");

                entity.ToTable("Publicatio_dates_tbl");

                entity.Property(e => e.DatePublicatioId).HasColumnName("Date_Publicatio_ID");

                entity.Property(e => e.AdId).HasColumnName("Ad_ID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.PriceId).HasColumnName("Price_ID");

                entity.Property(e => e.StatusAd).HasColumnName("Status_Ad");

                entity.HasOne(d => d.Ad)
                    .WithMany(p => p.PublicatioDatesTbls)
                    .HasForeignKey(d => d.AdId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Publicati__Ad_ID__1EA48E88");

                entity.HasOne(d => d.StatusAdNavigation)
                    .WithMany(p => p.PublicatioDatesTbls)
                    .HasForeignKey(d => d.StatusAd)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Publicati__Statu__1F98B2C1");
            });

            modelBuilder.Entity<RolesTbl>(entity =>
            {
                entity.HasKey(e => e.RoleId)
                    .HasName("PK__Roles_tb__D80BB0936B18EEB6");

                entity.ToTable("Roles_tbl");

                entity.Property(e => e.RoleId).HasColumnName("Role_id");

                entity.Property(e => e.DescriptionRole)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Description_role");
            });

            modelBuilder.Entity<SectionsTbl>(entity =>
            {
                entity.HasKey(e => e.SectionId)
                    .HasName("PK__Sections__3B326FF73E45E0ED");

                entity.ToTable("Sections_tbl");

                entity.Property(e => e.SectionId).HasColumnName("Section_ID");

                entity.Property(e => e.ParentSection).HasColumnName("Parent_section");

                entity.Property(e => e.SectionName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("Section_name");

                entity.HasOne(d => d.ParentSectionNavigation)
                    .WithMany(p => p.InverseParentSectionNavigation)
                    .HasForeignKey(d => d.ParentSection)
                    .HasConstraintName("FK__Sections___Paren__52593CB8");
            });

            modelBuilder.Entity<SizesTbl>(entity =>
            {
                entity.HasKey(e => e.SizeId)
                    .HasName("PK__Sizes_tb__0BC3254086F3CB2B");

                entity.ToTable("Sizes_tbl");

                entity.Property(e => e.SizeId).HasColumnName("Size_ID");

                entity.Property(e => e.DescriptionSizeId).HasColumnName("Description_size_ID");

                entity.HasOne(d => d.DescriptionSize)
                    .WithMany(p => p.SizesTbls)
                    .HasForeignKey(d => d.DescriptionSizeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Sizes_tbl__Descr__634EBE90");
            });

            modelBuilder.Entity<StatusAdTbl>(entity =>
            {
                entity.HasKey(e => e.StatusAd)
                    .HasName("PK__Status_a__51934C72877DC87E");

                entity.ToTable("Status_ad_tbl");

                entity.Property(e => e.StatusAd).HasColumnName("Status_Ad");

                entity.Property(e => e.DescriptionStatusAd)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("Description_Status_Ad");
            });

            modelBuilder.Entity<StatusApprovalTbl>(entity =>
            {
                entity.HasKey(e => e.StatusApprovalId)
                    .HasName("PK__Status_a__F1AC9296F7854F95");

                entity.ToTable("Status_approval_tbl");

                entity.Property(e => e.StatusApprovalId).HasColumnName("Status_approval_id");

                entity.Property(e => e.DescriptionStatusApproval)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("Description_Status_approval");
            });

            modelBuilder.Entity<UsersMeansOfCommunicationTbl>(entity =>
            {
                entity.HasKey(e => e.MeansOfCommunicationId)
                    .HasName("PK__Users_Me__7579A8DAEF8EA5E7");

                entity.ToTable("Users_Means_Of_Communication_tbl");

                entity.Property(e => e.MeansOfCommunicationId).HasColumnName("Means_Of_Communication_Id");

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.MeansOfCommunicationTypeId).HasColumnName("Means_Of_Communication_Type_Id");

                entity.HasOne(d => d.MeansOfCommunicationType)
                    .WithMany(p => p.UsersMeansOfCommunicationTbls)
                    .HasForeignKey(d => d.MeansOfCommunicationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Users_Mea__Means__2180FB33");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UsersMeansOfCommunicationTbls)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Users_Mea__UserI__22751F6C");
            });

            modelBuilder.Entity<UsersTbl>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK__Users_tb__206D91706FE222A2");

                entity.ToTable("Users_tbl");

                entity.HasIndex(e => e.Password, "UQ__Users_tb__87909B153EA05557")
                    .IsUnique();

                entity.Property(e => e.UserId).HasColumnName("User_Id");

                entity.Property(e => e.FullName)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("Full_Name");

                entity.Property(e => e.LastDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Last_Date");

                entity.Property(e => e.Password)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.RoleId).HasColumnName("Role_id");

                entity.Property(e => e.UserName)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("User_name");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.UsersTbls)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Users_tbl__Role___02084FDA");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
