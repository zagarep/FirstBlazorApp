Select * from EMP
Select * from Dept
Select E.E_ID,E.E_Name,E.E_salary, D.D_Name from EMP E inner join Dept D on E.E_ID = D.E_ID ;
Select E.E_ID,E.E_Name,E.E_salary, D.D_Name from EMP E Full outer join Dept D on E.E_ID = D.E_ID ;
Select E.E_ID,E.E_Name,E.E_salary, D.D_Name from EMP E left join Dept D on E.E_ID = D.E_ID ;
Select E.E_ID,E.E_Name,E.E_salary, D.D_Name from EMP E Right join Dept D on E.E_ID = D.E_ID ;


