
Create table EMP ( E_ID int,E_Name varchar (20), E_Dep varchar (10))

insert into EMP values ( 101,'Dnyandeo', 'IT');
insert into EMP values ( 102,'Aditya', 'IT');
insert into EMP values ( 103,'Shrutika', 'IT');
insert into EMP values ( 104,'Shrutika', 'HR');
Select * from EMP
Create table EMP1 ( E_id int, E_Name varchar (20),E_Dep varchar (10))
insert into EMP1 values ( 101,'Dnyandeo', 'HR');
insert into EMP1 values ( 102,'Aditya', 'HR');
insert into EMP1 values ( 103,'Shrutika', 'HR');
insert into EMP1 values ( 104,'Shrutika', 'HR');

Select * from EMP1
Select * from EMP

select E_Name,E_Dep from EMP Union  select E_Name,E_Dep from EMP1;

select * from EMP where E_name like '_____deo%'
select * from EMP where E_name like '%a'
