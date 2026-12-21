USE [master];
GO

CREATE DATABASE [ad_MAN2];
GO

ALTER DATABASE [ad_MAN2] SET COMPATIBILITY_LEVEL = 140
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ad_MAN2].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ad_MAN2] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ad_MAN2] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ad_MAN2] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ad_MAN2] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ad_MAN2] SET ARITHABORT OFF 
GO
ALTER DATABASE [ad_MAN2] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ad_MAN2] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ad_MAN2] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ad_MAN2] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ad_MAN2] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ad_MAN2] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ad_MAN2] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ad_MAN2] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ad_MAN2] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ad_MAN2] SET  ENABLE_BROKER 
GO
ALTER DATABASE [ad_MAN2] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ad_MAN2] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ad_MAN2] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ad_MAN2] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ad_MAN2] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ad_MAN2] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ad_MAN2] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ad_MAN2] SET RECOVERY FULL 
GO
ALTER DATABASE [ad_MAN2] SET  MULTI_USER 
GO
ALTER DATABASE [ad_MAN2] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ad_MAN2] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ad_MAN2] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ad_MAN2] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ad_MAN2] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ad_MAN2] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'ad_MAN2', N'ON'
GO
ALTER DATABASE [ad_MAN2] SET QUERY_STORE = OFF
GO
USE [ad_MAN2]
GO
/****** Object:  UserDefinedTableType [dbo].[LoadCustomerCredit]    Script Date: 21/12/2026 03:23:46 ******/
CREATE TYPE [dbo].[LoadCustomerCredit] AS TABLE(
	[Customer_ID] [int] NULL,
	[SumCreditCard] [decimal](18, 0) NULL
)
GO
/****** Object:  UserDefinedTableType [dbo].[MeansCommunicationType]    Script Date: 21/12/2026 03:23:46 ******/
CREATE TYPE [dbo].[MeansCommunicationType] AS TABLE(
	[selectMean] [int] NULL,
	[details] [varchar](max) NULL,
	[main] [bit] NULL
)
GO
/****** Object:  Table [dbo].[Advertising_ad_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Advertising_ad_tbl](
	[Advertising_ad_ID] [int] IDENTITY(1,1) NOT NULL,
	[Order_date] [datetime] NOT NULL,
	[Customer_ID] [int] NOT NULL,
	[Content] [varchar](max) NULL,
	[Status_Ad] [int] NOT NULL,
	[Ad_type_ID] [int] NULL,
	[Ad_Name] [varchar](100) NULL,
	[Note] [varchar](max) NULL,
	[Size_ID] [int] NULL,
	[Location_ID] [int] NULL,
	[Section_ID] [int] NULL,
	[Deployment] [bit] NULL,
	[Bold] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Advertising_ad_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Desc_sizes_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Desc_sizes_tbl](
	[Description_size_ID] [int] NOT NULL,
	[Description_size] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[Description_size_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Location_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Location_tbl](
	[Location_ID] [int] IDENTITY(1,1) NOT NULL,
	[Location_Description] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Location_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Status_ad_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Status_ad_tbl](
	[Status_Ad] [int] IDENTITY(1,1) NOT NULL,
	[Description_Status_Ad] [varchar](250) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Status_Ad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Ad_Types_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ad_Types_tbl](
	[Ad_type_ID] [int] IDENTITY(1,1) NOT NULL,
	[Ad_type_Description] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Ad_type_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Publicatio_dates_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Publicatio_dates_tbl](
	[Date_Publicatio_ID] [int] IDENTITY(1,1) NOT NULL,
	[Ad_ID] [int] NOT NULL,
	[Date] [datetime] NULL,
	[Status_Ad] [int] NOT NULL,
	[Price] [decimal](10, 2) NULL,
	[Price_ID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Date_Publicatio_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sizes_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sizes_tbl](
	[Size_ID] [int] IDENTITY(1,1) NOT NULL,
	[Height] [int] NOT NULL,
	[Width] [int] NOT NULL,
	[Along] [bit] NULL,
	[Description_size_ID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Size_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[MwGetAdsDetailsView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[MwGetAdsDetailsView]
as 
select p.Ad_ID
,(select [Ad_type_Description] from Ad_Types_tbl
where [Ad_type_ID]=ad.[Ad_type_ID]) as kategory,
(select [Description_Status_Ad] from [dbo].[Status_ad_tbl]
where [Status_Ad]=p.[Status_Ad]) as [status],
(select d.Description_size from [dbo].[Sizes_tbl] s
join [dbo].[Desc_sizes_tbl] d on s.Description_size_ID = d.Description_size_ID
where [Size_ID]=ad.[Size_ID]) as size,
(select [Location_Description] from [dbo].[Location_tbl]
where [Location_ID]=ad.[Location_ID]) as location,
p.Date_Publicatio_ID,p.Date,ad.Customer_ID

from Advertising_ad_tbl ad join Publicatio_dates_tbl p
on p.Ad_ID = ad.Advertising_ad_ID
GO
/****** Object:  Table [dbo].[Roles_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles_tbl](
	[Role_id] [int] IDENTITY(1,1) NOT NULL,
	[Description_role] [varchar](40) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Role_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users_Means_Of_Communication_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users_Means_Of_Communication_tbl](
	[Means_Of_Communication_Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[Means_Of_Communication_Type_Id] [int] NOT NULL,
	[Content] [varchar](max) NULL,
	[Main] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Means_Of_Communication_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users_tbl](
	[User_Id] [int] IDENTITY(1,1) NOT NULL,
	[Role_id] [int] NOT NULL,
	[User_name] [varchar](45) NOT NULL,
	[Password] [varchar](20) NOT NULL,
	[Last_Date] [datetime] NULL,
	[Full_Name] [varchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[User_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Password] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[MwGetUserDetailsView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[MwGetUserDetailsView]
as
select [Full_Name], [User_name], r.Description_role, Last_Date, 
(SELECT cu.Content from [dbo].[Users_Means_Of_Communication_tbl] cu
where cu.Main=1 and cu.UserId=u.[User_Id]) as mainCommunication,[Password],
[User_Id]
FROM [dbo].[Users_tbl] u JOIN [dbo].[Roles_tbl] r
ON r.Role_id=u.Role_id
GO
/****** Object:  Table [dbo].[Customers_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customers_tbl](
	[Customer_ID] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Name] [varchar](30) NULL,
	[Customers_Type_Id] [int] NOT NULL,
	[Identification] [varchar](9) NOT NULL,
	[Street] [varchar](40) NULL,
	[City] [varchar](40) NULL,
	[House_Number] [varchar](10) NULL,
	[Customer_Credit_Balance] [money] NULL,
	[invoice_details] [varchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[Customer_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Identification] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Customers_Means_Of_Communication_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customers_Means_Of_Communication_tbl](
	[Means_Of_Communication_Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_ID] [int] NOT NULL,
	[Means_Of_Communication_Type_Id] [int] NOT NULL,
	[Content] [varchar](max) NULL,
	[Main] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Means_Of_Communication_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Means_Of_Communication_Types_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Means_Of_Communication_Types_tbl](
	[Means_Of_Communication_Type_Id] [int] IDENTITY(1,1) NOT NULL,
	[Means_Of_Communication_Type_Description] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Means_Of_Communication_Type_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Price_list_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Price_list_tbl](
	[Price_ID] [int] IDENTITY(1,1) NOT NULL,
	[Ad_type_ID] [int] NULL,
	[Size_ID] [int] NULL,
	[Location_ID] [int] NULL,
	[Section_ID] [int] NULL,
	[Bold] [bit] NULL,
	[Price] [decimal](10, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[Price_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[adView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create view [dbo].[adView]
as
select
  pd.Date_Publicatio_ID as 'publicationDateId',aad.[Advertising_ad_ID] AS 'adId', 
     pd.[Date] AS 'publicationDate',
    CASE 
    WHEN ds.Description_size IS NULL OR s.Height IS NULL OR s.Width IS NULL OR l.Location_Description IS NULL THEN ISNULL(ds.Description_size, '')
    ELSE ISNULL(ds.Description_size, '') + '; ' + CAST(s.Height AS VARCHAR) + ' על ' + CAST(s.Width AS VARCHAR) + '  ' + l.Location_Description
  END AS 'sizeAndLocation',
  p.Price  AS 'price',
    c.Customer_Name AS 'customerName',
  moct.Means_Of_Communication_Type_Description + ':' +cmoc.Content AS 'contactDetails'
from [dbo].[Advertising_ad_tbl] aad
join [dbo].[Publicatio_dates_tbl] pd
on aad.[Advertising_ad_ID]=pd.Ad_ID 
left join [dbo].[Sizes_tbl] s
on s.Size_ID=aad.Size_ID
left join [dbo].[Desc_sizes_tbl] ds
on s.Description_size_ID=ds.Description_size_ID
left join [dbo].[Location_tbl] l
on l.Location_ID=aad.Location_ID
join [dbo].[Price_list_tbl] p
on p.Price_ID=pd.Price_ID
join [dbo].[Customers_tbl] c
on c.Customer_ID=aad.Customer_ID
join [dbo].[Customers_Means_Of_Communication_tbl] cmoc
on cmoc.Customer_ID=c.Customer_ID
join [dbo].[Means_Of_Communication_Types_tbl] moct
on cmoc.Means_Of_Communication_Type_Id=moct.Means_Of_Communication_Type_Id
where pd.Status_Ad=7

GO
/****** Object:  Table [dbo].[Customer_Charges_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customer_Charges_tbl](
	[Customer_Charge_Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_ID] [int] NOT NULL,
	[Debit_Amount] [money] NOT NULL,
	[Date] [datetime] NOT NULL,
	[Payment_Status_Id] [int] NOT NULL,
	[Publication_Date_Id] [int] NULL,
	[balance_payment] [money] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Customer_Charge_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[outerCollectionView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[outerCollectionView]
as
select cc.Customer_ID as 'customerId',
CASE WHEN MIN(cc.[Date]) = MAX(cc.[Date]) THEN FORMAT(MIN(cc.[Date]), 'dd/MM/yyyy HH:mm:ss')
         ELSE FORMAT(MIN(cc.[Date]), 'dd/MM/yyyy HH:mm:ss') + ' - ' + FORMAT(MAX(cc.[Date]), 'dd/MM/yyyy HH:mm:ss')
    END AS 'BillingDate',sum(cc.balance_payment) as 'sum',c.Customer_Name as 'customerName' ,moct.Means_Of_Communication_Type_Description + ': ' + cmoc.Content AS 'contactDetails', c.Customer_Credit_Balance as 'creditCardBalance'
from Customer_Charges_tbl cc
join Customers_tbl c
on cc.Customer_ID=c.Customer_ID 
join [dbo].[Customers_Means_Of_Communication_tbl] cmoc
on cmoc.Customer_ID=cc.Customer_ID
join [dbo].[Means_Of_Communication_Types_tbl] moct
on cmoc.Means_Of_Communication_Type_Id=moct.Means_Of_Communication_Type_Id
group by cc.Customer_ID,c.Customer_Name,cmoc.Content,moct.Means_Of_Communication_Type_Description,c.Customer_Credit_Balance
having sum(cc.balance_payment)>0
GO
/****** Object:  View [dbo].[detilesCollectionView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[detilesCollectionView]
as
select
 c.Customer_ID AS 'customerId',
  pd.[Date] AS 'publicationDate',
  cc.Date  as 'billingDate'    ,
  aad.[Advertising_ad_ID] AS 'adId', 
   CASE 
    WHEN ds.Description_size IS NULL OR s.Height IS NULL OR s.Width IS NULL OR l.Location_Description IS NULL THEN ISNULL(ds.Description_size, '')
    ELSE ISNULL(ds.Description_size, '') + '; ' + CAST(s.Height AS VARCHAR) + ' על ' + CAST(s.Width AS VARCHAR) + '  ' + l.Location_Description
  END AS 'sizeAndLocation',
  p.Price  AS 'price',cc.balance_payment as 'balancePayment'
from [dbo].[Advertising_ad_tbl] aad
join [dbo].[Publicatio_dates_tbl] pd
on aad.[Advertising_ad_ID]=pd.Ad_ID 
left join [dbo].[Sizes_tbl] s
on s.Size_ID=aad.Size_ID
left join [dbo].[Desc_sizes_tbl] ds
on s.Description_size_ID=ds.Description_size_ID
left join [dbo].[Location_tbl] l
on l.Location_ID=aad.Location_ID
join [dbo].[Price_list_tbl] p
on p.Price_ID=pd.Price_ID
join [dbo].[Customers_tbl] c
on c.Customer_ID=aad.Customer_ID
join Customer_Charges_tbl cc
on c.Customer_ID=cc.Customer_ID and pd.Date_Publicatio_ID=cc.Publication_Date_Id
where cc.balance_payment>0
GO
/****** Object:  View [dbo].[innerView_General_ad_count]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[innerView_General_ad_count]
as
select aad.Customer_ID as 'customerId',count(aad.Advertising_ad_ID) as 'generalAdCount'
from Advertising_ad_tbl aad
group by(aad.Customer_ID)
GO
/****** Object:  View [dbo].[innerView_Awaiting_publication_ad_count]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[innerView_Awaiting_publication_ad_count]
as
select aad.Customer_ID as 'customerId',count(pd.Date_Publicatio_ID) as 'awaitingPublicationAdCount'
from Advertising_ad_tbl aad
join Publicatio_dates_tbl pd
on aad.Advertising_ad_ID=pd.Ad_ID
where pd.Status_Ad=6 
and aad.Advertising_ad_ID=pd.Ad_ID
group by(aad.Customer_ID)
GO
/****** Object:  View [dbo].[innerView_Debt_for_customer]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[innerView_Debt_for_customer]
as
select cc.Customer_ID as 'customerId',sum(cc.balance_payment) as 'debtForCustomer'
from Customer_Charges_tbl cc
group by cc.Customer_ID
GO
/****** Object:  View [dbo].[customersView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[customersView]
as
select c.Customer_ID as 'customerId',c.Customer_Name as 'customerName',  moct.Means_Of_Communication_Type_Description + ':' +cmoc.Content AS 'contactDetails',isnull(iv_gac.generalAdCount,0) as'generalAdCount',isnull(iv_apac.awaitingPublicationAdCount,0) as 'awaitingPublicationAdCount',isnull(iv_dfc.debtForCustomer,0) as 'debtForCustomer',c.Customer_Credit_Balance as 'customerCreditBalance'
from Customers_tbl c
 join Customers_Means_Of_Communication_tbl cmoc
on c.Customer_ID=cmoc.Customer_ID 
 join Means_Of_Communication_Types_tbl moct
on moct.Means_Of_Communication_Type_Id=cmoc.Means_Of_Communication_Type_Id 
left join innerView_General_ad_count iv_gac 
on iv_gac.customerId=c.Customer_ID
left join innerView_Awaiting_publication_ad_count iv_apac
on iv_apac.customerId=c.Customer_ID
left join innerView_Debt_for_customer iv_dfc
on iv_dfc.customerId=c.Customer_ID
GO
/****** Object:  Table [dbo].[Customers_Types_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customers_Types_tbl](
	[Customers_Type_Id] [int] IDENTITY(1,1) NOT NULL,
	[Customers_Type__Description] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Customers_Type_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[CustomerDetilesTabView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[CustomerDetilesTabView]
as
select c.Customer_ID as 'customerId',c.Customer_Name as 'customerName',ct.Customers_Type__Description as 'customerType',c.Identification as 'identification',c.Street as 'street',c.City as 'city',c.House_Number as 'houseNumber',c.invoice_details as 'detilesInvoice',moct.Means_Of_Communication_Type_Description + ':' +cmoc.Content AS 'contactDetails'
from Customers_tbl c  
join Customers_Means_Of_Communication_tbl cmoc
on c.Customer_ID=cmoc.Customer_ID 
join Customers_Types_tbl ct
on c.Customers_Type_Id=ct.Customers_Type_Id
join Means_Of_Communication_Types_tbl moct
on moct.Means_Of_Communication_Type_Id=cmoc.Means_Of_Communication_Type_Id
GO
/****** Object:  Table [dbo].[Payment_Statuses_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Payment_Statuses_tbl](
	[Payment_Status_Id] [int] IDENTITY(1,1) NOT NULL,
	[Payment_Status_Description] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Payment_Status_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[CustomerChargesTabView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[CustomerChargesTabView]
as
select
aad.Customer_ID as'customerId',  aad.[Advertising_ad_ID] AS 'adId',cc.Date as 'billingDate', 
 CASE 
        WHEN ds.Description_size IS NULL OR s.Height IS NULL OR s.Width IS NULL THEN ISNULL(ds.Description_size, '')
        ELSE ISNULL(ds.Description_size, '') + '; ' + CAST(s.Height AS VARCHAR) + ' על ' + CAST(s.Width AS VARCHAR)
    END AS 'size',
    CASE 
        WHEN l.Location_Description IS NULL THEN ''
        ELSE l.Location_Description
    END AS 'location',
p.Price  AS 'price',ps.Payment_Status_Description as 'status'
from [dbo].[Advertising_ad_tbl] aad
join [dbo].[Publicatio_dates_tbl] pd
on aad.[Advertising_ad_ID]=pd.Ad_ID 
left join [dbo].[Sizes_tbl] s
on s.Size_ID=aad.Size_ID
left join [dbo].[Desc_sizes_tbl] ds
on s.Description_size_ID=ds.Description_size_ID
left join [dbo].[Location_tbl] l
on l.Location_ID=aad.Location_ID
join [dbo].[Price_list_tbl] p
on p.Price_ID=pd.Price_ID
join [dbo].[Customer_Charges_tbl] cc
on cc.Publication_Date_Id=pd.Date_Publicatio_ID
join Payment_Statuses_tbl ps
on ps.Payment_Status_Id=cc.Payment_Status_Id
GO
/****** Object:  Table [dbo].[Payments_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Payments_tbl](
	[Payment_Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_ID] [int] NOT NULL,
	[Debit_Amount] [money] NOT NULL,
	[Payment_Method_Id] [int] NOT NULL,
	[Detiles] [varchar](max) NULL,
	[Date] [datetime] NULL,
	[User_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Payment_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[CustomerPaymentsTabView]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[CustomerPaymentsTabView]
as
select p.Customer_ID as 'customerId', p.Date as 'date',u.Full_Name as 'userName',moct.Means_Of_Communication_Type_Description as 'type_of_collection',p.Debit_Amount as 'sum',p.Detiles as 'detiles'
from Payments_tbl p
join Means_Of_Communication_Types_tbl moct
on p.Payment_Method_Id=moct.Means_Of_Communication_Type_Id
join Users_tbl u
on u.User_Id=p.User_id
GO
/****** Object:  Table [dbo].[Approvals_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Approvals_tbl](
	[Approval_id] [int] IDENTITY(1,1) NOT NULL,
	[Role_id] [int] NOT NULL,
	[Description] [varchar](max) NOT NULL,
	[Description_waiting] [int] NOT NULL,
	[Description_rejection] [varchar](max) NULL,
	[Description_approval] [varchar](max) NULL,
	[If_certain_date] [bit] NULL,
	[Status_rejection_id] [int] NOT NULL,
	[Status_approval_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Approval_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Approvals_ad_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Approvals_ad_tbl](
	[Ad_ID] [int] NOT NULL,
	[Date_Publicatio_ID] [int] NOT NULL,
	[Approval_id] [int] NOT NULL,
	[Date_completion] [datetime] NULL,
	[User_Id] [int] NULL,
	[Note] [nvarchar](max) NULL,
	[approvalId] [int] IDENTITY(1,1) NOT NULL,
	[Status_approval_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[approvalId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Status_approval_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Status_approval_tbl](
	[Status_approval_id] [int] IDENTITY(1,1) NOT NULL,
	[Description_Status_approval] [varchar](250) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Status_approval_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[MWYomanAd]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE view  [dbo].[MWYomanAd]
as
select aa.Date_completion,u.User_name,aa.Approval_id,
case 
when aa.Status_approval_id=3
then 
(select Description_rejection
from Approvals_tbl 
where Approval_id = aa.Approval_id)
when  aa.Status_approval_id=4
then 
(select Description_approval
from Approvals_tbl 
where Approval_id = aa.Approval_id)
when  aa.Status_approval_id=2
then
(select Description_approval
from Approvals_tbl 
where Approval_id= aa.Approval_id)
end statusad
,
sa.Description_Status_approval
,aa.Note,aa.Ad_ID,
pd.Date_Publicatio_ID,aa.approvalId
from Publicatio_dates_tbl pd join Approvals_ad_tbl aa
on pd.Date_Publicatio_ID= aa.Date_Publicatio_ID
join Users_tbl u
on u.User_Id = aa.User_Id 
join Status_approval_tbl sa 
on aa.Status_approval_id= sa.Status_approval_id
GO
/****** Object:  Table [dbo].[Sections_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sections_tbl](
	[Section_ID] [int] IDENTITY(1,1) NOT NULL,
	[Parent_section] [int] NULL,
	[Section_name] [varchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Section_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[NechamiViewAd]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[NechamiViewAd]
AS


SELECT Advertising_ad_ID  AS 'adId',
CASE [Ad_type_ID]
WHEN 1 THEN 'מודעת שטח'
WHEN 2 THEN 'מודעת לוח'
WHEN 3 THEN 'מודעת מאורסים'
ELSE 'סוג לא קיים'
END AS 'ategory',
(SELECT dst.Description_size FROM Desc_sizes_tbl dst WHERE dst.Description_size_ID=(SELECT st.Description_size_ID FROM Sizes_tbl st WHERE st.Size_ID=ad.Size_ID))
AS 'size',
CASE [Ad_type_ID]
WHEN 1 THEN (SELECT L.Location_Description FROM [dbo].[Location_tbl] l  WHERE L.Location_ID = ad.Location_ID)
WHEN 2 THEN (SELECT s.Section_name FROM [dbo].[Sections_tbl] s  WHERE s.Section_ID = ad.Section_ID)
WHEN 3 THEN 'טור מאורסים'
ELSE 'מיקום אחר'
END 'location',
(SELECT c.Customer_Name FROM [dbo].[Customers_tbl] c  WHERE c.Customer_ID = ad.Customer_ID)AS 'customer',
(SELECT st.Description_Status_Ad FROM [dbo].[Status_ad_tbl] st  WHERE st.Status_Ad = ad.Status_Ad)AS 'status',
(select top 1 p.Date_Publicatio_ID from Publicatio_dates_tbl p WHERE p.Ad_ID =ad.Advertising_ad_ID) as 'date'

FROM Advertising_ad_tbl ad
GO
/****** Object:  Table [dbo].[Charges_By_Payments__tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Charges_By_Payments__tbl](
	[Charge_By_Payments_Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Charge_Id] [int] NOT NULL,
	[Payment_Id] [int] NOT NULL,
	[Sum] [money] NULL,
PRIMARY KEY CLUSTERED 
(
	[Charge_By_Payments_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Engaged_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Engaged_tbl](
	[Engaged_ID] [int] IDENTITY(1,1) NOT NULL,
	[Ad_ID] [int] NOT NULL,
	[Groom_fname] [varchar](100) NULL,
	[Groom_lname] [varchar](100) NULL,
	[Parent_groom] [varchar](100) NULL,
	[Yeshiva] [varchar](200) NULL,
	[Addres_groom] [varchar](200) NULL,
	[Bride_fname] [varchar](100) NULL,
	[Bride_lname] [varchar](100) NULL,
	[Parent_bride] [varchar](100) NULL,
	[Seminar] [varchar](200) NULL,
	[Address_bride] [varchar](200) NULL,
	[Engaged_date] [varchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[Engaged_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Payment_Methods_tbl]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Payment_Methods_tbl](
	[Payment_Method_Id] [int] IDENTITY(1,1) NOT NULL,
	[Payment_Method_Description] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Payment_Method_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Advertising_ad_tbl] ADD  DEFAULT (getdate()) FOR [Order_date]
GO
ALTER TABLE [dbo].[Customer_Charges_tbl] ADD  DEFAULT ((0)) FOR [balance_payment]
GO
ALTER TABLE [dbo].[Customers_tbl] ADD  CONSTRAINT [DF_Customers_tbl_Customer_Credit_Balance]  DEFAULT ((0)) FOR [Customer_Credit_Balance]
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Ad_type_ID])
REFERENCES [dbo].[Ad_Types_tbl] ([Ad_type_ID])
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Customer_ID])
REFERENCES [dbo].[Customers_tbl] ([Customer_ID])
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Location_ID])
REFERENCES [dbo].[Location_tbl] ([Location_ID])
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Section_ID])
REFERENCES [dbo].[Sections_tbl] ([Section_ID])
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Status_Ad])
REFERENCES [dbo].[Status_ad_tbl] ([Status_Ad])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Ad_ID])
REFERENCES [dbo].[Advertising_ad_tbl] ([Advertising_ad_ID])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Approval_id])
REFERENCES [dbo].[Approvals_tbl] ([Approval_id])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Date_Publicatio_ID])
REFERENCES [dbo].[Publicatio_dates_tbl] ([Date_Publicatio_ID])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Status_approval_id])
REFERENCES [dbo].[Status_approval_tbl] ([Status_approval_id])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([Status_approval_id])
REFERENCES [dbo].[Status_approval_tbl] ([Status_approval_id])
GO
ALTER TABLE [dbo].[Approvals_ad_tbl]  WITH CHECK ADD FOREIGN KEY([User_Id])
REFERENCES [dbo].[Users_tbl] ([User_Id])
GO
ALTER TABLE [dbo].[Approvals_tbl]  WITH CHECK ADD FOREIGN KEY([Description_waiting])
REFERENCES [dbo].[Status_ad_tbl] ([Status_Ad])
GO
ALTER TABLE [dbo].[Approvals_tbl]  WITH CHECK ADD FOREIGN KEY([Role_id])
REFERENCES [dbo].[Roles_tbl] ([Role_id])
GO
ALTER TABLE [dbo].[Approvals_tbl]  WITH CHECK ADD FOREIGN KEY([Status_approval_id])
REFERENCES [dbo].[Status_ad_tbl] ([Status_Ad])
GO
ALTER TABLE [dbo].[Approvals_tbl]  WITH CHECK ADD FOREIGN KEY([Status_rejection_id])
REFERENCES [dbo].[Status_ad_tbl] ([Status_Ad])
GO
ALTER TABLE [dbo].[Charges_By_Payments__tbl]  WITH CHECK ADD FOREIGN KEY([Customer_Charge_Id])
REFERENCES [dbo].[Customer_Charges_tbl] ([Customer_Charge_Id])
GO
ALTER TABLE [dbo].[Charges_By_Payments__tbl]  WITH CHECK ADD FOREIGN KEY([Payment_Id])
REFERENCES [dbo].[Payments_tbl] ([Payment_Id])
GO
ALTER TABLE [dbo].[Customer_Charges_tbl]  WITH CHECK ADD FOREIGN KEY([Customer_ID])
REFERENCES [dbo].[Customers_tbl] ([Customer_ID])
GO
ALTER TABLE [dbo].[Customer_Charges_tbl]  WITH CHECK ADD FOREIGN KEY([Payment_Status_Id])
REFERENCES [dbo].[Payment_Statuses_tbl] ([Payment_Status_Id])
GO
ALTER TABLE [dbo].[Customer_Charges_tbl]  WITH CHECK ADD FOREIGN KEY([Publication_Date_Id])
REFERENCES [dbo].[Publicatio_dates_tbl] ([Date_Publicatio_ID])
GO
ALTER TABLE [dbo].[Customers_Means_Of_Communication_tbl]  WITH CHECK ADD FOREIGN KEY([Customer_ID])
REFERENCES [dbo].[Customers_tbl] ([Customer_ID])
GO
ALTER TABLE [dbo].[Customers_Means_Of_Communication_tbl]  WITH CHECK ADD FOREIGN KEY([Means_Of_Communication_Type_Id])
REFERENCES [dbo].[Means_Of_Communication_Types_tbl] ([Means_Of_Communication_Type_Id])
GO
ALTER TABLE [dbo].[Customers_tbl]  WITH CHECK ADD FOREIGN KEY([Customers_Type_Id])
REFERENCES [dbo].[Customers_Types_tbl] ([Customers_Type_Id])
GO
ALTER TABLE [dbo].[Engaged_tbl]  WITH CHECK ADD FOREIGN KEY([Ad_ID])
REFERENCES [dbo].[Advertising_ad_tbl] ([Advertising_ad_ID])
GO
ALTER TABLE [dbo].[Payments_tbl]  WITH CHECK ADD FOREIGN KEY([Customer_ID])
REFERENCES [dbo].[Customers_tbl] ([Customer_ID])
GO
ALTER TABLE [dbo].[Payments_tbl]  WITH CHECK ADD FOREIGN KEY([Payment_Method_Id])
REFERENCES [dbo].[Payment_Methods_tbl] ([Payment_Method_Id])
GO
ALTER TABLE [dbo].[Payments_tbl]  WITH CHECK ADD FOREIGN KEY([User_id])
REFERENCES [dbo].[Users_tbl] ([User_Id])
GO
ALTER TABLE [dbo].[Price_list_tbl]  WITH CHECK ADD FOREIGN KEY([Size_ID])
REFERENCES [dbo].[Desc_sizes_tbl] ([Description_size_ID])
GO
ALTER TABLE [dbo].[Publicatio_dates_tbl]  WITH CHECK ADD FOREIGN KEY([Ad_ID])
REFERENCES [dbo].[Advertising_ad_tbl] ([Advertising_ad_ID])
GO
ALTER TABLE [dbo].[Publicatio_dates_tbl]  WITH CHECK ADD FOREIGN KEY([Status_Ad])
REFERENCES [dbo].[Status_ad_tbl] ([Status_Ad])
GO
ALTER TABLE [dbo].[Sections_tbl]  WITH CHECK ADD FOREIGN KEY([Parent_section])
REFERENCES [dbo].[Sections_tbl] ([Section_ID])
GO
ALTER TABLE [dbo].[Sizes_tbl]  WITH CHECK ADD FOREIGN KEY([Description_size_ID])
REFERENCES [dbo].[Desc_sizes_tbl] ([Description_size_ID])
GO
ALTER TABLE [dbo].[Users_Means_Of_Communication_tbl]  WITH CHECK ADD FOREIGN KEY([Means_Of_Communication_Type_Id])
REFERENCES [dbo].[Means_Of_Communication_Types_tbl] ([Means_Of_Communication_Type_Id])
GO
ALTER TABLE [dbo].[Users_Means_Of_Communication_tbl]  WITH CHECK ADD FOREIGN KEY([UserId])
REFERENCES [dbo].[Users_tbl] ([User_Id])
GO
ALTER TABLE [dbo].[Users_tbl]  WITH CHECK ADD FOREIGN KEY([Role_id])
REFERENCES [dbo].[Roles_tbl] ([Role_id])
GO
ALTER TABLE [dbo].[Advertising_ad_tbl]  WITH CHECK ADD  CONSTRAINT [check_maxStatus] CHECK  (([Status_Ad]<=(5)))
GO
ALTER TABLE [dbo].[Advertising_ad_tbl] CHECK CONSTRAINT [check_maxStatus]
GO
ALTER TABLE [dbo].[Customers_tbl]  WITH CHECK ADD  CONSTRAINT [check_Identification] CHECK  ((len([Identification])=(9)))
GO
ALTER TABLE [dbo].[Customers_tbl] CHECK CONSTRAINT [check_Identification]
GO
/****** Object:  StoredProcedure [dbo].[aAddCharge]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc [dbo].[aAddCharge] 
@publicationDateId int, @price int
as
begin 
insert into Customer_Charges_tbl([Customer_ID],[Debit_Amount],[Date],[Payment_Status_Id],[Publication_Date_Id],[balance_payment])
select aad.Customer_ID,@price,GETDATE(),1,@publicationDateId,@price
from [dbo].[Advertising_ad_tbl] aad
join [dbo].[Publicatio_dates_tbl] pd
on pd.Ad_ID= aad.Advertising_ad_ID and pd.Date_Publicatio_ID=@publicationDateId
end;
GO
/****** Object:  StoredProcedure [dbo].[aAddCustomer]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[aAddCustomer]

@customerName varchar(50),@customerType varchar(50),@identification varchar(50),@street varchar(50),@city varchar(50),@houseNumber int,@meansCommunication dbo.MeansCommunicationType READONLY ,@nameForInvoice varchar(50),@cityForInvoice varchar(50),@streetForInvoice varchar(50),@houseNumberForInvoice varchar
as
begin 
insert into [dbo].[Customers_tbl]([Customer_Name], [Customers_Type_Id], [Identification], [Street], [City], [House_Number],[invoice_details])
select @customerName,(select Customers_Type_Id from [dbo].[Customers_Types_tbl] where Customers_Type__Description = @customerType),@identification,@street,@city,@houseNumber,'שם: '+@nameForInvoice+' עיר: '+@cityForInvoice+' רחוב: '+@streetForInvoice+'מספר בית: '+@houseNumberForInvoice 
DECLARE @customerId INT;
SET @customerId = SCOPE_IDENTITY();


insert into [dbo].[Customers_Means_Of_Communication_tbl]([Customer_ID],[Means_Of_Communication_Type_Id],[Content],[Main])
SELECT @customerId, selectMean, details, main
FROM @meansCommunication;
end;
GO
/****** Object:  StoredProcedure [dbo].[aAddPayment]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[aAddPayment]
@customerId int,@debitAmount int,@paymentMethod int,@details varchar (100),@userId int,
@paymentId int output
as
begin 
if(@paymentMethod=4)
begin
update Customers_tbl
set Customer_Credit_Balance=Customer_Credit_Balance-@debitAmount
where Customer_ID=@customerId
end
insert into [dbo].[Payments_tbl]([Customer_ID],[Debit_Amount],[Payment_Method_Id],[Detiles],[Date],[User_id])
select @customerId,@debitAmount,@paymentMethod,@details,getdate(),@userId
set @paymentId=SCOPE_IDENTITY();
end;
GO
/****** Object:  StoredProcedure [dbo].[aContinueAddPayment]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[aContinueAddPayment]
@paymentStatus int,@debitAmount money,@chargeId int,@idPayment int
as
begin
update [dbo].[Customer_Charges_tbl] 
set Payment_Status_Id=@paymentStatus,
balance_payment=balance_payment-@debitAmount
where [dbo].[Customer_Charges_tbl].Customer_Charge_Id=@chargeId

insert into [dbo].[Charges_By_Payments__tbl]([Customer_Charge_Id],[Payment_Id],[Sum])
select @chargeId,@idPayment,@debitAmount
end;
GO
/****** Object:  StoredProcedure [dbo].[aLoadCustomerCredit]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[aLoadCustomerCredit]
@CreditCustomerData  dbo.LoadCustomerCredit readonly
as
begin
 UPDATE c
    SET c.Customer_Credit_Balance += cd.SumCreditCard
    FROM Customers_tbl c
    INNER JOIN @CreditCustomerData cd ON c.Customer_ID = cd.Customer_ID
end
GO
/****** Object:  StoredProcedure [dbo].[aUpdateStatusFor_Awaiting_payment]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc [dbo].[aUpdateStatusFor_Awaiting_payment] 
@publicationDateId int, @updatedStatus int
as
begin
update Publicatio_dates_tbl 
set Status_Ad=@updatedStatus
where Date_Publicatio_ID=@publicationDateId
end;
GO
/****** Object:  StoredProcedure [dbo].[aUpdateStatusFor_cancelled]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc  [dbo].[aUpdateStatusFor_cancelled]
@publicationDateId int, @updatedStatus int
as
begin
update Publicatio_dates_tbl 
set Status_Ad=@updatedStatus
where Date_Publicatio_ID=@publicationDateId
end;
GO
/****** Object:  StoredProcedure [dbo].[MwProcUserComunications]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc [dbo].[MwProcUserComunications] (@UserId int)
as
select (select Means_Of_Communication_Type_Description 
from [dbo].[Means_Of_Communication_Types_tbl] c
where c.Means_Of_Communication_Type_Id = uc.Means_Of_Communication_Type_Id)
as 'typeCComunication' , Content,Main
from Users_Means_Of_Communication_tbl uc
where [UserId] = @UserId
GO
/****** Object:  StoredProcedure [dbo].[MWUpdateAdApi]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[MWUpdateAdApi](@content varchar(max))
as

insert into Advertising_ad_tbl
values(getdate(),9,@content,5,2,'שערים יציגים','',2,2,15,1,0)

declare @AdId int=
(select top 1 Advertising_ad_ID
from Advertising_ad_tbl
order by Advertising_ad_ID desc)

insert into Publicatio_dates_tbl
values(@AdId,DATEADD(day, 1, GETDATE()),5,null,0)
GO
/****** Object:  StoredProcedure [dbo].[MwUpdateCancle]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[MwUpdateCancle](@adId int,@userId int,@publicationId int)
as

declare @descriptionWaiting int=
(select ap.Description_waiting
from Approvals_tbl ap join Publicatio_dates_tbl pd
on [Status_Ad]=[Description_waiting]
where pd.Date_Publicatio_ID = @publicationId)

declare @status int=
(select top 1 Description_waiting
from Approvals_tbl a
join Approvals_ad_tbl aa
on aa.Approval_id = a.Approval_id
where @publicationId = aa.Date_Publicatio_ID
and aa.Status_approval_id<>4
order by Date_completion desc)

declare @approvalId int=
(select Approval_id
from Approvals_tbl
where Description_waiting=@status
)

if(@descriptionWaiting <8)
begin
if(@descriptionWaiting <5)
begin
update Approvals_ad_tbl
set Date_completion=getdate(),User_Id=@userId,Status_approval_id=4
where Ad_ID=@adId and Date_completion=
(select top 1 Date_completion
from Approvals_ad_tbl
where Date_Publicatio_ID = @publicationId
and [Status_approval_id] <> 4 
and  @publicationId in(
select [Date_Publicatio_ID]
from [dbo].[Publicatio_dates_tbl]
where [Date]>GETDATE())
order by Date_completion desc)

update Approvals_ad_tbl
set Approval_id=@approvalId
where Ad_ID=@adId and Date_completion is null
end

else
begin
update Approvals_ad_tbl
set Date_completion=getdate(),User_Id=@userId,Status_approval_id=4
where Date_Publicatio_ID=@publicationId and Date_completion=
(select top 1 Date_completion
from Approvals_ad_tbl
where Date_Publicatio_ID=@publicationId
and [Status_approval_id] <>4
and  @publicationId in(
select [Date_Publicatio_ID]
from [dbo].[Publicatio_dates_tbl]
where [Date]>GETDATE())
order by Date_completion desc)

update Approvals_ad_tbl
set Approval_id=@approvalId
where Date_Publicatio_ID=@publicationId and Date_completion is null
end
end

update [dbo].[Advertising_ad_tbl] 
set [Status_Ad] =  @status
where ([Advertising_ad_ID] =@adId
and @status<6)

update [dbo].[Publicatio_dates_tbl]
set [Status_Ad] = @status
where ((Date_Publicatio_ID = @publicationId)
or(@status <6 and Ad_ID= @adId))
and  @publicationId in(
select [Date_Publicatio_ID]
from [dbo].[Publicatio_dates_tbl]
where [Date]>GETDATE())
GO
/****** Object:  StoredProcedure [dbo].[MWUpdateLasteEnterDate]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[MWUpdateLasteEnterDate]
(@userId int)
as
update Users_tbl
set Last_Date=GETDATE()
where [User_Id] = @userId
GO
/****** Object:  StoredProcedure [dbo].[MWUpdateStatus]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[MWUpdateStatus](@adId int,@StatusApprovalId int,@userId int,
@note nvarchar(max),@publicationId int)
as

declare @status int=
(select top 1 case 
when @StatusApprovalId = 3
then ap.[Status_rejection_id]

when @StatusApprovalId = 2 
then ap.Status_approval_id
end statusApproval

from Approvals_tbl ap join Publicatio_dates_tbl pd
on [Status_Ad]=[Description_waiting]
where pd.Date_Publicatio_ID = @publicationId)

declare @approvalId int=
(select Approval_id
from Approvals_tbl
where Description_waiting=@status
)

declare @descriptionWaiting int=
(select top 1  ap.Description_waiting
from Approvals_tbl ap join Publicatio_dates_tbl pd
on [Status_Ad]=[Description_waiting]
where pd.Date_Publicatio_ID = @publicationId)

if(@descriptionWaiting <8)
begin
if(@descriptionWaiting <5)
begin
update Approvals_ad_tbl
set Status_approval_id=@StatusApprovalId,Date_completion=getdate(),[User_Id]=@userId
,Note=@note
where Ad_ID=@adId and Date_completion is null
and  @publicationId in(
select [Date_Publicatio_ID]
from [dbo].[Publicatio_dates_tbl]
where [Date]>GETDATE())

declare @publicationIdNow int=0
while (@publicationIdNow <> (select top 1 Date_Publicatio_ID
from Publicatio_dates_tbl
where Ad_ID = @adId
and [Date]>GETDATE()
order by Date_Publicatio_ID desc))
begin
set @publicationIdNow=(select top 1 Date_Publicatio_ID
from Publicatio_dates_tbl
where Ad_ID = @adId and Date_Publicatio_ID>@publicationIdNow
and [Date]>GETDATE()
order by Date_Publicatio_ID)

insert into Approvals_ad_tbl 
values(@adId,@publicationIdNow,@approvalId,null,null,@note,1)
end
end

else
begin

update Approvals_ad_tbl
set Status_approval_id=@StatusApprovalId,Date_completion=getdate(),[User_Id]=@userId,
Note=@note
where Ad_ID=@adId and Date_Publicatio_ID=@publicationId and
 Date_completion is null

insert into Approvals_ad_tbl 
values(@adId,@publicationId,@approvalId,null,null,@note,1)
end
end
update [dbo].[Advertising_ad_tbl] 
set [Status_Ad] =  @status
where ([Advertising_ad_ID] =@adId
and @status<6)

update [dbo].[Publicatio_dates_tbl]
set [Status_Ad] = @status
where ((Date_Publicatio_ID = @publicationId)
or(@status <6 and Ad_ID= @adId))
and  @publicationId in(
select [Date_Publicatio_ID]
from [dbo].[Publicatio_dates_tbl]
where [Date]>GETDATE())
GO
/****** Object:  StoredProcedure [dbo].[MWUpdateUserComunicatiom]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE proc [dbo].[MWUpdateUserComunicatiom]
(@UserId int,@typeComunication int, @content varchar(max),
@main bit,@comunicationId int)
as
begin
declare @myUserId int = @UserId
if((select count([User_Id]) from Users_tbl where [User_Id]=@userId)=0)
set @myUserId=(select top 1 [User_Id] from Users_tbl u order by [User_Id] desc)

if((select count(Means_Of_Communication_Id) from Users_Means_Of_Communication_tbl
where Means_Of_Communication_Id=@comunicationId)>0)
begin
update [dbo].[Users_Means_Of_Communication_tbl]
set Means_Of_Communication_Type_Id=@typeComunication,Content=@content,Main=@main,
[UserId]=@myUserId 
where Means_Of_Communication_Id=@comunicationId
end

else
begin
insert into [dbo].[Users_Means_Of_Communication_tbl]
([UserId],Means_Of_Communication_Type_Id,Content,Main)
values(@myUserId ,@typeComunication,@content,@main)
end
end
GO
/****** Object:  StoredProcedure [dbo].[MWUpdateUserDetails]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc [dbo].[MWUpdateUserDetails] 
(@UserId int,@fullName varchar(200),@userName varchar(45),
@roleId int,@password varchar(20))
as
begin
if((select count([User_Id]) from Users_tbl where [User_Id]=@userId)>0)
begin
update [dbo].[Users_tbl]
set Full_Name=@fullName, [User_name]=@userName ,Role_id=@roleId ,[Password]=@password
where [User_Id]=@UserId
end

else
begin
insert into [dbo].[Users_tbl](Full_Name, [User_name],Role_id,[Password])
values(@fullName,@userName ,@roleId ,@password);
end
end
GO
/****** Object:  StoredProcedure [dbo].[NechamiInseartAd]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create  PROC [dbo].[NechamiInseartAd] (@CustomerID INT,@Content VARCHAR(MAX),@Size INT,@location INT,@Ad_Name VARCHAR(100),@Note VARCHAR (MAX),@deployment BIT)
AS
DECLARE @CorrectSize INT SET @CorrectSize =(SELECT TOP 1 st.Size_ID FROM Sizes_tbl st WHERE st.Description_size_ID=@Size AND st.Along=@deployment)
INSERT INTO Advertising_ad_tbl (Order_date,Customer_ID, Content, Status_Ad, Ad_type_ID, Size_ID, Location_ID, Ad_Name,Note)
	VALUES (GETDATE(),@CustomerID,@Content,1,1, @CorrectSize, @location,@Ad_Name,@Note);
GO
/****** Object:  StoredProcedure [dbo].[NechamiInseartAngeged]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	CREATE PROC [dbo].[NechamiInseartAngeged] (@CustomerID INT,@GroomFname VARCHAR(MAX),@GroomLname 
	VARCHAR(MAX),@ParentGroom VARCHAR(MAX),@Yeshiva VARCHAR(MAX),@AddresGroom VARCHAR(MAX)
	,@BrideFname VARCHAR(MAX),@Bridelname VARCHAR(MAX),@ParentBride VARCHAR(MAX),@Seminar VARCHAR(MAX),
	@AddressBride VARCHAR(MAX),@EngagedDate VARCHAR(MAX))
AS
	
INSERT INTO Advertising_ad_tbl (Order_date,Customer_ID,Ad_type_ID,Status_Ad)
	VALUES (GETDATE(),@CustomerID,3,1);

	DECLARE @AdId INT SET @AdId=(SELECT TOP 1 Advertising_ad_ID FROM  Advertising_ad_tbl ORDER BY Advertising_ad_ID DESC )
	INSERT INTO [dbo].[Engaged_tbl](Ad_ID,Groom_fname, Groom_lname, Parent_groom, Yeshiva,
	Addres_groom, Bride_fname, Bride_lname, Parent_bride, Seminar, Address_bride, Engaged_date)
	VALUES(@AdId,@GroomFname,@GroomLname,@ParentGroom,@Yeshiva,@AddresGroom,@BrideFname,@Bridelname,
	@ParentBride,@Seminar,@AddressBride,@EngagedDate)
GO
/****** Object:  StoredProcedure [dbo].[NechamiInseartBoard]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	create PROC [dbo].[NechamiInseartBoard] (@CustomerID INT,@Content VARCHAR(MAX),@section INT,@bold BIT,@Ad_Name VARCHAR(100))
AS
INSERT INTO Advertising_ad_tbl (Order_date,Customer_ID, Content, Status_Ad, Ad_type_ID, Section_ID, Bold,Ad_Name)
	VALUES (GETDATE(),@CustomerID,@Content, 1,2, @section, @bold,@Ad_Name);
GO
/****** Object:  StoredProcedure [dbo].[NechamiInsertDate]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

	create PROC [dbo].[NechamiInsertDate] (@CustomerID INT,@Content VARCHAR(MAX),@section INT,@bold BIT,@Ad_Name VARCHAR(100))
AS
INSERT INTO Advertising_ad_tbl (Order_date,Customer_ID, Content, Status_Ad, Ad_type_ID, Section_ID, Bold,Ad_Name)
	VALUES (GETDATE(),@CustomerID,@Content, 1,2, @section, @bold,@Ad_Name);
GO
/****** Object:  StoredProcedure [dbo].[NechamiInsertDates]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	create PROC [dbo].[NechamiInsertDates] (@PublicatioDate DATE,@Price INT)
	AS
	DECLARE @AdId INT SET @AdId=(SELECT TOP 1 Advertising_ad_ID FROM  Advertising_ad_tbl ORDER BY Advertising_ad_ID DESC )
	DECLARE @priceID INT SET @priceID=(SELECT plt.Price_ID FROM Price_list_tbl plt WHERE plt.Price=@Price)
	INSERT INTO Publicatio_dates_tbl  (Ad_ID, Date, Status_Ad, Price,Price_ID)
	VALUES(	@AdId,@PublicatioDate,1,@Price,@priceID)
GO
/****** Object:  StoredProcedure [dbo].[NechamiUpdateAngegedContent]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[NechamiUpdateAngegedContent] (@id INT ,@GroomFname VARCHAR(MAX),@GroomLname 
	VARCHAR(MAX),@ParentGroom VARCHAR(MAX),@Yeshiva VARCHAR(MAX),@AddresGroom VARCHAR(MAX)
	,@BrideFname VARCHAR(MAX),@Bridelname VARCHAR(MAX),@ParentBride VARCHAR(MAX),@Seminar VARCHAR(MAX),
	@AddressBride VARCHAR(MAX),@EngagedDate VARCHAR(MAX))
AS
UPDATE [dbo].[Engaged_tbl] SET Groom_fname=@GroomFname,Groom_lname=@GroomLname,
Parent_groom=@ParentGroom,Yeshiva=@Yeshiva,Addres_groom=@AddresGroom,Bride_fname=@BrideFname
,Bride_lname=@Bridelname,Parent_bride=@ParentBride,Seminar=@Seminar,
Address_bride=@AddressBride,Engaged_date=@EngagedDate
WHERE Ad_ID=@id
GO
/****** Object:  StoredProcedure [dbo].[NechamiupdateContent]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[NechamiupdateContent] (@id INT ,@content VARCHAR(MAX))
AS
UPDATE Advertising_ad_tbl SET Content=@content
WHERE Advertising_ad_ID=@id
GO
/****** Object:  StoredProcedure [dbo].[NechamiUpdateSection]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[NechamiUpdateSection] (@id INT,@section INT,@bold BIT)
AS
UPDATE Advertising_ad_tbl SET [Section_ID]=@section,[Bold]=@bold
WHERE [Advertising_ad_ID]=@id
UPDATE [dbo].[Publicatio_dates_tbl] SET [Price]=
(SELECT Price FROM [dbo].[Price_list_tbl] WHERE Bold=@bold)
WHERE [Ad_ID]=@id

UPDATE [dbo].[Publicatio_dates_tbl] 
SET Price_ID = (SELECT TOP 1 plt.Price_ID 
                FROM Price_list_tbl plt 
                WHERE plt.Price = (SELECT Price 
                                   FROM [dbo].[Publicatio_dates_tbl] 
                                   WHERE Ad_ID = @id)  
                )
WHERE [Ad_ID] = @id;
GO
/****** Object:  StoredProcedure [dbo].[NechamiUpdateSize]    Script Date: 21/12/2026 03:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[NechamiUpdateSize] (@id INT,@size INT,@location INT,@along BIT)
AS
UPDATE Advertising_ad_tbl SET [Size_ID]=(SELECT [Size_ID] FROM [dbo].[Sizes_tbl] WHERE [Description_size_ID]=@size)
,[Location_ID]=@location
WHERE [Advertising_ad_ID]=@id
UPDATE [dbo].[Publicatio_dates_tbl]  SET [Price]=
(SELECT Price FROM [dbo].[Price_list_tbl] WHERE Size_ID=@size AND Location_ID=@location)
WHERE [Ad_ID]=@id

UPDATE [dbo].[Publicatio_dates_tbl] 
SET Price_ID = (SELECT TOP 1 plt.Price_ID 
                FROM Price_list_tbl plt 
                WHERE plt.Price = (SELECT Price 
                                   FROM [dbo].[Publicatio_dates_tbl] 
                                   WHERE Ad_ID = @id)  
                )
WHERE [Ad_ID] = @id;
GO
USE [master]
GO
ALTER DATABASE [ad_MAN2] SET  READ_WRITE 
GO
