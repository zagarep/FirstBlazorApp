--SELECT * 
--FROM Person.Password;

--SELECT *
--FROM Person.PERSON;

--SELECT BusinessEntityID,FirstName,MiddleName,LastName
--FROM Person.Person;
--SELECT FirstName,MiddleName,LastName
--FROM Person.Person;

--SELECT FirstName
--FROM Person.Person;

--SELECT JobTitle
--from HumanResources.Employee;

--SELECT DISTINCT JobTitle
--from HumanResources.Employee;

--SELECT OrganizationLevel
--FROM HumanResources.Employee;

--SELECT DISTINCT OrganizationLevel
--from HumanResources.Employee;

--SELECT DISTINCT Title,Suffix
--FROM Person.Person;

--SELECT NationalIDNumber,HireDate,VacationHours
-- FROM HumanResources.Employee;

-- SELECT 
--    VacationHours,
--    CASE 
--        WHEN VacationHours > 70 THEN 'Vacation hours over limit'
--        ELSE 'Vacation hours within limit'
--    END AS VacationHourLimit
--FROM HumanResources.Employee;

--SELECT	BusinessEntityID,NationalIDNumber,BirthDate
--FROM HumanResources.Employee
----WHERE MaritalStatus = 's';
-- WHERE year(BirthDate) = '1991';

-- SELECT StateProvinceID,CountryRegionCode
-- FROM Person.StateProvince
-- WHERE StateProvinceID >= 110;
---- WHERE CountryRegionCode != 'US';

--SELECT StandardCost,ListPrice
--FROM Production.Product
--WHERE StandardCost + ListPrice > 0;

--SELECT StandardCost,Name,ProductID,ListPrice,SafetyStockLevel
--FROM Production.Product
--WHERE ProductID < 600 OR StandardCost >100 AND SafetyStockLevel BETWEEN 500 AND 1200 AND ListPrice = 147.14;

--SELECT StandardCost,Name,ProductID,ListPrice,SafetyStockLevel,DaysToManufacture
--FROM Production.Product
--WHERE ProductID = 12 OR ProductID = 100 OR ProductID = 2 OR StandardCost BETWEEN 50 AND 100;

--SELECT ProductID,StandardCost,Name 
--FROM Production.Product
--WHERE ProductID >= 1000 And StandardCost >=85 And Name = 'HL Road Handlebars';

--SELECT Title,FirstName,MiddleName,LastName,
--     CONCAT(Title, ' ' , FirstName ,'  ' ,MiddleName ,' ' , LastName )
--	 AS FullName
--FROM Person.Person;


--SELECT  FirstName,BusinessEntityID,CONCAT_WS('.','advanture-work','com')
--AS domain
--FROM Person.Person;

--SELECT FirstName ,BusinessEntityID,
--        CONCAT_WS ('.', 'AdvantureWork','com') AS PersionEmail,
--		CONCAT_WS('.','AdvantureWork','com') AS PersionDomain
--FROM Person.Person;

--SELECT FirstName,BusinessEntityID,
--              CONCAT(FirstName,BusinessEntityID,
--			  '@', CONCAT_WS('.' , 'Advanture-Work' ,'com')) AS PersionEmail,
--                    CONCAT_WS('.','AdvantureWork','com') AS PersionDomain
--FROM Person.Person;

--j

--SELECT ProductID,Name,Color
--FROM Production.Product;

--SELECT ProductID,Name,Color
--FROM Production.Product
--WHERE ProductID BETWEEN  1 AND 500 ;

--SELECT BusinessEntityID ,CAST(BirthDate AS datetime)AS BirthdateTime
--FROM HumanResources.Employee;

--SELECT PurchaseOrderId,ModifiedDate
--FROM Purchasing.PurchaseOrderDetail
--WHERE ModifiedDate NOT BETWEEN '2014-02-03' AND '2015-08-12';

--SELECT PurchaseOrderId,ModifiedDate
--FROM Purchasing.PurchaseOrderDetail
--WHERE CAST ( ModifiedDate AS DATE)  BETWEEN '2014-02-03' AND '2015-08-12';

--SELECT *
--FROM Person.StateProvince;
----WHERE StateProvinceID IN ('AK','AZ','CO','MZ','IA');

--SELECT *
--FROM Person.StateProvince
--WHERE StateProvinceCode NOT IN ('AK','AZ','CO','MZ','IA');

--SELECT BusinessEntityID,JobTitle
--FROM HumanResources.Employee
--WHERE JobTitle LIKE '%Engineer';

--SELECT * 
--FROM Person.StateProvince
----WHERE StateProvinceCode LIKE 'A[BKL]% ';
----WHERE StateProvinceCode LIKE '[IL]A% ';
--WHERE StateProvinceCode LIKE '%V[I]C%';

--SELECT *
--FROM Production.Product
----WHERE ProductNumber LIKE 'L[I-O]%';
----WHERE ProductNumber LIKE 'L%';
--WHERE ProductNumber LIKE 'L[^I-N]-[^4-6]%';

--SELECT * 
--FROM Person.StateProvince
----ERE StateProvinceCode LIKE 'A[BKL]%';
--WHERE Name LIKE 'AL_____';

--SELECT * 
--FROM Purchasing.Vendor
--WHERE NAME LIKE '%%';

--SELECT JobCandidateID,ModifiedDate
--FROM HumanResources.JobCandidate
--ORDER BY ModifiedDate DESC;

----SELECT TOP 3 JobCandidateID,ModifiedDate
----FROM HumanResources.JobCandidate
----ORDER BY ModifiedDate DESC;

--SELECT *
--FROM Person.Address
--ORDER BY AddressID DESC;

--SELECT AddressID,CONCAT(AddressLine1,' ',AddressLine2, ' ',city,
--' ',StateProvinceID,' ',PostalCode) AS PostalAddress
--FROM Person.Address
--ORDER BY AddressID;

--SELECT BusinessEntityID,NationalIDNumber,HireDate
--FROM HumanResources.Employee
--ORDER BY HireDate DESC;

--SELECT AddressID,AddressLine1,LEN(AddressLine1) AS LengthAddress1
--FROM Person.Address
--ORDER BY LEN(AddressLine1)ASC;

--SELECT BusinessEntityID,NationalIDNumber,HireDate
--FROM HumanResources.Employee
--ORDER BY HireDate ASC
--OFFSET 5 ROWS
--FETCH NEXT 20 ROWS ONLY;

--SELECT  TOP 5 HireDate
--FROM HumanResources.Employee
--ORDER BY HireDate DESC;

--SELECT BusinessEntityID,NationalIDNumber,HireDate
--FROM HumanResources.Employee
--ORDER BY HireDate DESC
--OFFSET 0 ROWS
--FETCH NEXT 5 ROWS ONLY;

--SELECT  JobCandidateID,ModifiedDate
--FROM HumanResources.JobCandidate
--ORDER BY ModifiedDate DESC
--OFFSET 0 ROWS
--FETCH NEXT 2 ROWS ONLY;


--SELECT TOP 3 WITH TIES SalesOrderID,SalesOrderDetailID,OrderQty
--FROM Sales.SalesOrderDetail
--ORDER BY OrderQty DESC;

--SELECT TOP 10 PERCENT  SalesOrderID,SalesOrderDetailID,OrderQty
--FROM Sales.SalesOrderDetail
--ORDER BY OrderQty DESC;

--SELECT SalesOrderID,ORderQty
--FROM Sales.SalesOrderDetail;

--SELECT SalesOrderID,  SUM(ORderQty)
--FROM Sales.SalesOrderDetail
--GROUP BY SalesOrderID;

--SELECT GroupName 
--FROM HumanResources.Department
--GROUP BY GroupName;

--SELECT GroupName, COUNT(*)
--FROM HumanResources.Department
--GROUP BY GroupName;

--SELECT *
--FROM Production.Product;

--SELECT  SUM(StandardCost)
--FROM Production.Product;

--SELECT SUM(All StandardCost)
--FROM Production.Product;

--SELECT SUM (DISTINCT StandardCost)
--FROM Production.Product;

--SELECT MakeFlag,AVG(DISTINCT StandardCost) AS AvgStdCost
--FROM Production.Product
--GROUP BY MakeFlag;

--SELECT MakeFlag, AVG(ALL StandardCost) AS  AvgStdCost
--FROM Production.Product
--GROUP BY MakeFlag;

--SELECT MakeFlag, AVG(DISTINCT StandardCost) AS  AvgStdCost
--FROM Production.Product
--GROUP BY MakeFlag;

--SELECT COUNT(*)
--FROM Production.Product;

--SELECT *
--FROM Production.Product;

--SELECT COUNT(color)
--FROM Production.Product;

--SELECT MakeFlag,MAX(StandardCost) AS MaxStdCost
--FROM Production.Product
--GROUP BY MakeFlag
--ORDER BY MAX(StandardCost);

--SELECT MIN(StandardCost)
--FROM Production.Product
--WHERE StandardCost >0;

--SELECT CHARINDEX('D','DAD');
--SELECT CHARINDEX('D','DAD',2);

--SELECT Name 
--FROM Production.Product;

--SELECT Name,CHARINDEX('Cr',Name)
--FROM Production.Product
--WHERE Name LIKE '%Cr%';

--SELECT FORMAT (20020726,'####-##-##');

--SELECT FirstName,LEFT(FirstName,5)AS ExtractNameFromLeft
--FROM Person.Person;

--SELECT FirstName,Right(FirstName,4)AS ExtractNameFromRight
--FROM Person.Person;

--SELECT FirstName,LEN(FirstName) AS ExtractNameLenght
--FROM Person.Person;

--SELECT FirstName,LOWER(FirstName) AS LowerName
--FROM  Person.Person;

--SELECT FirstName,UPPER(FirstName) AS upperCase
--FROM  Person.Person;

--SELECT LTRIM('    POoja');

--SELECT Name
--FROM Production.Product;

--SELECT Name,PATINDEX('%Lock%',Name) AS INDEXPOSITION
--FROM Production.Product
--WHERE Name LIKE '%Lock%';


--SELECT LoginID ,REPLACE(LoginID, 'adventure-works','aw') AS newLoginID
--FROM HumanResources.Employee;

--SELECT FirstName,REPLICATE(FirstName,3) AS ReplicateName
--FROM Person.Person;

--SELECT FirstName,REVERSE(FirstName) AS RevrseName
--FROM Person.Person;

--SELECT TOP 100 LastName, SUBSTRING(LastName,1,2)AS SubstringName
--FROM Person.Person
--ORDER BY FirstName;

----year,y,yyyy,yy
----quarter,q,qq
----month,m,mm
----d,dd,day
----hh,hour
----minute,mi,n
----second,ss,s
----milisecond,ms

--SELECT ProductID,SellStartDate,DATEADD(yyyy,3,SellStartDate) AS newDAte
--FROM Production.Product;

--SELECT ProductID,SellStartDate,DATEADD(m,3,SellStartDate)AS newDAte
--FROM Production.Product;

--SELECT ProductID,SellStartDate,SellEndDate,datediff(yyyy,SellStartDate,SellEndDate) AS datediff
--FROM Production.Product
--WHERE SellEndDate IS NOT NULL;

--SELECT ProductID,SellStartDate,datepart(year,sellstartdate) AS exactdate
--FROM Production.Product;

--SELECT ProductID,SellStartDate,dateName(month,sellstartdate)AS exactdate
--FROM Production.Product;

--SELECT ProductID,SellStartDate,eomonth(sellstartdate) AS ENDmonth
--FROM Production.Product;

--SELECT CURRENT_TIMESTAMP;
--SELECT getdate();
--SELECT sysdatetime();
--SELECT SYSDATETIMEOFFSET();

--SELECT *
--FROM Production.Product;

--SELECT TOP 3 MakeFlag,FinishedGoodsFlag

-- FROM Production.Product
-- UNION ALL SELECT MakeFlag ,FinishedGoodsFlag

-- FROM Production.Product;

-- SELECT SellStartDate,isdate(SellStartDate)
-- FROM Production.Product;
-- SELECT isnull(NULL,'ABC');

--SELECT  PasswordSalt,rowguid
--FROM Person.Password;

--SELECT * FROM
--Production.Product;

--SELECT SellStartDate, isdate(SellStartDate) AS ValidORNOT
--FROM Production.Product;

--SELECT isdate(1) AS booleanvalue;

--SELECT color,isnull(color,'null')AS checkvalue
--FROM Production.Product;

--SELECT StandardCost, isnumeric(StandardCost) AS TestNumeric
--FROM Production.Product;

--SELECT COALESCE(null,null,null,'pooja','radha');

--SELECT Title,LastName,COALESCE(title,lastName)
--FROM Person.Person;

--SELECT StandardCost,Convert(varchar,StandardCost) AS newvale
--FROM Production.Product;

--SELECT MAX(StandardCost)
--FROM Production.Product
--HAVING MAX(StandardCost) > 20;

--SELECT * FROM
--Purchasing.PurchaseOrderDetail;

--SELECT DueDate, SUM(OrderQty) AS TotalOrderPerDate
--FROM Purchasing.PurchaseOrderDetail
--/*
--WHERE YEAR(DueDate) > 2011 AND Month(DueDate)<12  */
--GROUP BY DueDate
--HAVING SUM(OrderQty) < 6000
--ORDER BY DueDate DESC;

----Excution order
----Select ->From -> Where -> GroupBy -> Having -> Order By

--SELECT BusinessEntityID,NationalIDNumber,JobTitle,HireDate
--FROM HumanResources.Employee
--WHERE BusinessEntityID IN 
--  (SELECT BusinessEntityID
--  FROM HumanResources.EmployeeDepartmentHistory
--  WHERE BusinessEntityID <=100)
--  ORDER BY BusinessEntityID;



--  SELECT MIN(UnitPrice)
--  FROM Purchasing.PurchaseOrderDetail
--  WHERE UnitPrice IN 
--  (SELECT TOP 2 UnitPrice
--  FROM Purchasing.PurchaseOrderDetail
--  ORDER BY UnitPrice DESC)
--  ;

--  SELECT MIN(UnitPrice)
--  FROM Purchasing.PurchaseOrderDetail
--  WHERE UnitPrice IN 
--  (SELECT TOP 3 UnitPrice
--  FROM Purchasing.PurchaseOrderDetail
--  GROUP BY UnitPrice
--  ORDER BY UnitPrice DESC)
--  ;

--  SELECT BusinessEntityId,JobTitle
--  FROM HumanResources.Employee
--  WHERE EXISTS
--     (SELECT DepartmentID
--	 FROM HumanResources.Department
--	 WHERE Name = 'Sales'
--	 )
--	 AND JobTitle LIKE '%Sales%';

--SELECT DISTINCT ProductSubCategoryID
--FROM Production.Product
--WHERE ProductSubcategoryID IN
-- (SELECT ProductSubcategoryID 
-- FROM Production.ProductSubcategory
-- WHERE ProductCategoryID IN
-- (SELECT ProductCategoryID 
--   FROM Production.ProductCategory
--   WHERE Name LIKE '%Bike%'
--   )
--   );

--SELECT PurchaseOrderID,TaxAmt,
--(SELECT sum(OrderQty)
--FROM Purchasing.PurchaseOrderDetail AS pod
--WhERE pod.PurchaseOrderID = poh.PurchaseOrderID
--GROUP BY pod.PurchaseOrderID)
--AS SumOrderQty
--FROM Purchasing.PurchaseOrderHeader AS poh
--order by poh.PurchaseOrderID;


--SELECT avg(minUnitPrice) AS avgMinUnitPriceOrder
--FROM
--(SELECT PurchaseOrderID,min(UnitPrice) AS minUnitPrice
--FROM Purchasing.PurchaseOrderDetail
--GROUP BY PurchaseOrderID
--) AS minUnitPricePerOrder;

--SELECT purchaseOrderId,Duedate,UnitPrice
--FROM Purchasing.PurchaseOrderDetail
--WHERE DueDate >=
--ANY (SELECT OrderDate
--FROM Purchasing.PurchaseOrderHeader);

--SELECT PurchaseOrderId
--FROM Purchasing .PurchaseOrderDetail
--UNION ALL
--SELECT PurchaseOrderID
--FROM Purchasing .PurchaseOrderHeader;

--SELECT PurchaseOrderDetailID
--FROM Purchasing .PurchaseOrderDetail
--UNION 
--SELECT TaxAmt
--FROM Purchasing .PurchaseOrderHeader
--ORDER BY PurchaseOrderDetailID ASC;

--SELECT BusinessEntityID
--FROM HumanResources.Employee
--UNION
--SELECT BusinessEntityID
--FROM Person.Person
--UNION
--SELECT BusinessEntityID
--FROM Purchasing.ProductVendor
--UNION
--SELECT CustomerID
--FROM Sales.Customer
--UNION
--SELECT BusinessEntityID
--FROM Sales.SalesPerson;

--SELECT PurchaseOrderId
--FROM Purchasing.PurchaseOrderDetail
--UNION 
--SELECT PurchaseOrderID
--FROM Purchasing.PurchaseOrderHeader

--SELECT ProductSubCategoryID
--FROM Production.Product
--  INTERSECT
--SELECT ProductSubCategoryID
--FROM Production.ProductSubcategory;


--SELECT SalesOrderID
--FROM Sales.SalesOrderDetail
--   EXCEPT
--SELECT CustomerID
--FROM Sales.Customer;

--SELECT Purchasing.PurchaseOrderDetail.PurchaseOrderID,
--       Purchasing.PurchaseOrderDetail.PurchaseOrderDetailID,
--	   Purchasing.PurchaseOrderHeader.OrderDate,
--	   Purchasing.PurchaseOrderHeader.ShipDate
--FROM Purchasing.PurchaseOrderDetail,Purchasing.PurchaseOrderHeader
--WHERE Purchasing.PurchaseOrderDetail.PurchaseOrderID
--    =
--	Purchasing.PurchaseOrderHeader.PurchaseOrderID;

--SELECT pod.PurchaseOrderID,
--       pod.PurchaseOrderDetailID,
--	   pod.OrderQty,
--	   poh.OrderDate,
--	   poh.ShipDate
--FROM Purchasing.PurchaseOrderDetail pod
--     INNER JOIN
--Purchasing.PurchaseOrderHeader poh
--ON pod.PurchaseOrderID  = poh.PurchaseOrderID;

--SELECT pod.PurchaseOrderID,
--       pod.PurchaseOrderDetailID,
--	   pod.OrderQty,
--	   poh.OrderDate,
--	   poh.ShipDate
--FROM Purchasing.PurchaseOrderHeader poh
--  INNER JOIN
--Purchasing.PurchaseOrderDetail pod
--ON pod.PurchaseOrderID = poh.PurchaseOrderID
--WHERE YEAR(OrderDate) = 2014;

--SELECT c.CustomerID,BusinessEntityID,StoreID,CreditCardID
--FROM Sales.Customer c
--  Right outer JOIN
-- Sales.PersonCreditCard pcc
-- ON  pcc.BusinessEntityID = c.CustomerID
-- WHERE c.PersonID IS  NULL;

-- SELECT c.PersonID,pcc.BusinessEntityID,c.StoreId,pcc.CreditCardId
-- FROM Sales.Customer c
-- LEFT OUTER JOIN
--Sales.PersonCreditCard pcc
--ON c.PersonID = pcc.BusinessEntityID
--WHERE c.PersonID IS NOT NULL;

-- SELECT BusinessEntityID 
-- FROM Sales.PersonCreditCard
-- ORDER BY BusinessEntityID ASC;


-- DROP DATABASE databse123;

USE mydb;

--CREATE TABLE Strores 
--(
--   StoreId INT IDENTITY,
--   StoreNumber Varchar(50),
--   PhoneNumber CHAR (14), --91-8433768282
--   Email Varchar (50),
--   Address Varchar(120),
--   City Varchar(40),
--   State Varchar(10),
--   ZipCode INT
--);
--CREATE TABLE retail_Strores 
--(
--   StoreId INT IDENTITY,
--   StoreNumber Varchar(50),
--   PhoneNumber CHAR (14), --91-8433768282
--   Email Varchar (50),
--   Address Varchar(120),
--   City Varchar(40),
--   State Varchar(10),
--   ZipCode INT
--);
--CREATE TABLE retail_NotNullStrores 
--(
--   StoreId INT IDENTITY,
--   StoreNumber Varchar(50)NOT NULL UNIQUE,
--   PhoneNumber CHAR (14) NOT NULL, --91-8433768282
--   Email Varchar (50) NOT NULL,
--   Address Varchar(120) NOT NULL,
--   City Varchar(40) NOT NULL,
--   State Varchar(10) NOT NULL,
--   ZipCode INT NOT NULL
--);

--CREATE TABLE CheckItems
--(
--ItemID INT IDENTITY,
--ItemName Varchar(255) NOT NULL UNIQUE,
--MinQty INT CHECK(MinQty >= 10)
--);

--CREATE TABLE CheckItems1
--(
--  ItemId INT IDENTITY,
--  ItemName VARCHAR (255) NOT NULL UNIQUE,
--  MinQty INT,
--  CONSTRAINT CHK_CheckItems1_MinQty_ItemName CHECK (MinQty >=10
--   AND ItemName <> 'General Sore')
--   );


--   CREATE TABLE retail_UniqueStrores 
--(
--   StoreId INT IDENTITY,
--   StoreNumber Varchar(50)NOT NULL ,
--   PhoneNumber CHAR (14) NOT NULL, --91-8433768282
--   Email Varchar (50) NOT NULL,
--   Address Varchar(120) NOT NULL,
--   City Varchar(40) NOT NULL,
--   State Varchar(10) NOT NULL,
--   ZipCode INT NOT NULL
--   CONSTRAINT UK_UniqueStrores_StoreID_StroreNumber UNIQUE(StoreId,StoreNumber)
--);

--CREATE TABLE retail_DefaultItems
--(
--  ItemId INT IDENTITY,
--  ItemName Varchar(255) NOT NULL DEFAULT 'General Stores',
--   MinQty INT
--);

--CREATE TABLE retail_DefaultStores
--(
--  StoreID  INT NOT NULL,
--  StoreName VarChar(255) NOT NULL,
--  StoreOrderDate DateTime DEFAULT GetDate()
--);


--CREATE TABLE SinglePKStoreProds
--(
--   StoreID INT PRIMARY KEY,
--   StoreName VARCHAR (40) NOT NULL,
--   ProductID INT NOT NULL
--);

--CREATE TABLE retail_StoreProdsabc
--( 
--   StoreID INT,
--   StoreName Varchar(40) NOT NULL,
--   ProdID INT NOT NULL,
--   Threshold SMALLINT,
--   PRIMARY KEY (StoreID,ProdID)
--);

--CREATE TABLE retail_StoreProdes
--(
--  StoreID INT,
--  StoreName Varchar (40) NOT NULL,
--  ProdID INT NOT NULL,
--  ThresHold SMALLINT,
--  CONSTRAINT PK_StoreProds PRIMARY KEY(StoreID,ProdID)
--);

--CREATE TABLE retail_ItemStatus
--(
--  ItemId INT IDENtITY Primary Key,
--  ItemQty INT NOT NULL,
--  ItemStatus BIT
--);

--CREATE TABLE retail_ProductDetails
--(
--  ProductId INT IDENTITY,
--  ProductName VARCHAR (40) NOT NULL,
--  ProductCode CHAR (10) NOT NULL,
--  ProductStdCost MONEY NOT NULL,
--  ProductDescription VARCHAR ,
--  ProductListPrice MONEY NOT NULL,
--  CONSTRAINT FK_ProductDetails_ItemStatus_ItemId  FOREIGN KEY(ProductId)
--  REFERENCES retail_ItemStatus(ItemId)

--);
--CREATE TABLE retail_ProductDetails1
--(
--  ProductId INT IDENTITY PRIMARY KEY,
--  ProductName VARCHAR (40) NOT NULL,
--  ProductCode CHAR (10) NOT NULL,
--  ProductStdCost MONEY NOT NULL,
--  ProductDescription VARCHAR ,
--  ProductListPrice MONEY NOT NULL,
--  CONSTRAINT FK_ProductDetails1_ItemStatus_ItemId  FOREIGN KEY(ProductId)
--  REFERENCES retail_ItemStatus(ItemId)

--);

--CREATE TABLE retail_StoreProdsuk
--(
--  StoreID INT,
--  StoreName VARCHAR (40) NOT NULL,
--  ProdID INT NOT NULL,
--  Threshold SMALLINT,
--  CONSTRAINT PK_StoreProdsuk PRIMARY KEY (StoreID,ProdID)
--);
--cREATE UNIQUE INDEX  IDX_StoreProdsuk_ProdID ON retail_StoreProdsuk(ProdID);

--CREATE TABLE retail_ProductDemandUK
--(
--ProductID INT IDENTITY,
--ProductName VARCHAR (40) NOT NULL,
--DemandQty INT,
--CONSTRAINT FK_ProductDemandUK_StoreProdsuk_ProdID FOREIGN KEY(ProductID)
--REFERENCES retail_StoreProdsuk(ProdID)
--);

--CREATE INDEX IDX_CheckItems_ItemName ON CheckItems(ItemName);
--CREATE INDEX UIDX_CheckItems_ItemID_ItemName ON CheckItems(ItemID,ItemName);

INSERT INTO retail_Strores
(
StoreNumber,
PhoneNumber,
Email,
Address,
City,
State,
ZipCode
)
VALUES
(
'I12345',
 '+91-8433768282',
 'PoojaZagare@gmail.com',
 'Dighi GAO',
 'Pune',
 'Maharastra',
  414603
);

SELECT * FROM retail_Strores;

INSERT INTO retail_Strores
(
StoreNumber,
Address,
City,
ZipCode
)
VALUES
(
'I12345',
 'Dighi GAO',
 'Pune',
  414603
);
SELECT * FROM retail_Strores;

INSERT INTO retail_Strores
VALUES
(
'I1234',
 '+91-8433768283',
 'Pooje@gmail.com',
 'WALDI GAO',
 'Mumbai',
 'Maharastra',
  414603
);
SELECT * FROM retail_Strores;

UPDATE retail_Strores
SET
StoreNumber = '2345'
WHERE StoreId = 2;

SELECT * FROM retail_Strores;

UPDATE retail_Strores
SET
StoreNumber = '23456',
Email = 'PoojaKale@gmail.com'
WHERE StoreId = 2;

INSERT INTO retail_StoreProdes(StoreId, StoreName, ProdId, Threshold)
VALUES (1253,'ABC Stores', 8676, 10);
 
SELECT * FROM retail_StoreProdes;
 
INSERT INTO retail_StoreProdes(StoreId, StoreName, ProdId)
VALUES (12453,'XYZ Stores', 86876);

INSERT INTO retail_ItemStatus(ItemQty, ItemStatus)
VALUES
(100,0);
 
SELECT * FROM retail_ItemStatus;
 
INSERT INTO retail_ProductDetails(ProductName, ProductCode,ProductStdCost,ProductDescription,ProductListPrice)
VALUES
('Product 1','P-001',100,'Product related to car',150);
 
SELECT * FROM retail_ProductDetails;

INSERT INTO retail_ItemStatus(ItemStatus,ItemQty)
VALUES
(1,900);
 
SELECT * FROM retail_ItemStatus;

SELECT * FROM retail_Strores;
 
UPDATE retail_Strores
SET
StoreNumber = 'I56700'
WHERE StoreID = 2;
 
UPDATE retail_Strores
SET
Email = 'test2@test.com', Address = 'Dummy Street XYZ'
WHERE StoreID = 2;
 
SELECT * FROM retail_ItemStatus;
 
UPDATE retail_ItemStatus
SET
ItemQty = 400
WHERE ItemID = 6;
 
UPDATE retail_ItemStatus
SET 
ItemQty = ItemQty + 1;

SELECT * FROM retail_ItemStatus;
use mydb;
SELECT  iss.itemId, iss.ItemQty, pd.ProductName, pd.ProductCode, pd.ProductListPrice
FROM retail_ItemStatus iss
   INNER JOIN
retail_ProductDetails pd
ON iss.ItemId=pd.ProductId;


UPDATE retail_ItemStatus
SET ItemStatus = NULL
WHERE ItemId =4;

SELECT  iss.itemId, iss.ItemQty, pd.ProductName, pd.ProductCode, pd.ProductListPrice
FROM retail_ItemStatus iss
   INNER JOIN
retail_ProductDetails pd
ON iss.ItemId=pd.ProductId;

SELECT * FROM retail_ItemStatus;

SELECT  iss.itemId, iss.ItemQty, pd.ProductName, pd.ProductCode, pd.ProductListPrice
FROM retail_ItemStatus iss
   INNER JOIN
retail_ProductDetails pd
ON iss.ItemId=pd.ProductId
WHERE iss.ItemStatus IS NULL;

SELECT ItemQty FROM retail_ItemStatus;
SELECT ItemId FROM retail_ItemStatus;
SELECT ProductName FROM retail_ProductDetails;

--SELECT iss.itemId, iss.ItemQty, pd.ProductName, pd.ProductCode, pd.ProductListPrice
--FROM retail.ItemStatus iss
--  INNER JOIN
--retail.ProductDetails pd
--ON iss.itemId = pd.ProductId;
 
--SELECT * FROM retail.ItemStatus;
 
--UPDATE retail.ItemStatus
--SET ItemStatus = NULL
--WHERE ItemID = 4;
 
--CREATE VIEW vwMissingItemDetails AS
--SELECT iss.itemId, iss.ItemQty, pd.ProductName, pd.ProductCode, pd.ProductListPrice
--FROM retail.ItemStatus iss
--  INNER JOIN
--retail.ProductDetails pd
--ON iss.itemId = pd.ProductId
--WHERE iss.ItemStatus IS NULL;
 
--SELECT itemId from vwMissingItemDetails;
--SELECT * from vwMissingItemDetails;
 
--SELECT itemid,productCode from vwMissingItemDetails;








 








	
   
   





