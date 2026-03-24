create database Student_Management;
use Student_Management;

select count(student_gender)as LID from ManageStudent where student_gender='male';
select count(student_gender)as LID from ManageStudent where student_gender='female';

create table ManageStudent
(student_id varchar(10) primary key, student_name varchar(30), student_gender varchar(30), Student_phone int, Student_address
varchar(30), student_department varchar(30));



insert into ManageStudent values
('A1', 'tharuvinda', 'male', 0764498472, 'colombo', 'management');
insert into ManageStudent values
('A2', 'Adithya', 'male', 0702161062, 'kandy', 'marketing');
insert into ManageStudent values
('A3', 'dilshan', 'male', 0783254652, 'galle', 'it');
insert into ManageStudent values
('A4', 'kavindi', 'female', 0712345689, 'galle', 'it');

update ManageStudent  set   student_department='it' where student_id='A5';

Select * from ManageStudent;

select count(student_id)as geeth from ManageStudent;

create table ManageDepartment
(department_id varchar(10) primary key, department_name varchar(30));


select count(department_id)as DID from ManageDepartment;

insert into ManageDepartment values
('D1', 'management');
insert into ManageDepartment values
('D2', 'marketing');
insert into ManageDepartment values
('D3', 'it');
insert into ManageDepartment values
('D4', 'accounting');

Select * from ManageDepartment;

select count(Lecturer_id)as LID from Lecturer;
create table Lecturer
(Lecturer_id varchar(10) primary key, Lecturer_name varchar(30), Lecturer_phone int, Lecturer_department varchar(30));

insert into Lecturer values
('L1','Kasun',0722543256,'management');
insert into Lecturer values
('L2','Manoj',0725894256,'it');
insert into Lecturer values
('L3','Hasaranga',0725894256,'marketing');
insert into Lecturer values
('L4','Wanindu',0725886546,'accounting');

Select * from Lecturer;
