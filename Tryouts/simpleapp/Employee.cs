using System.Data.SqlTypes;
using System.Dynamic;

namespace EmployeeManagementSystem
{
    class Employee
    {
        public int Id {get ; set;}
        public string name{get ; set;}
        public double salary{get ; set;}
    
        public Employee()
        {
            Id = 0;
            name = "sumit";
            salary = 50000;
        }
        public Employee(int Id, string name, float salary)
        {
            this.Id = Id;
            this.name = name;
            this.salary = salary;
        }
        public void Display()
        {
            Console.WriteLine("Id : "+ Id +"\nName :"+name+"\nSalary"+ salary);
        }

        public double ComputePay(double HRA)
        {
            double TotalSalary= this.salary+ HRA ;
            return TotalSalary ;
        }
       
    //     int GetId()
    //     {
    //         return Id;
    //     }
    //     string GetName()
    //     {
    //         return name;
    //     }

    //     float GetSalary()
    //     {
    //         return salary;
    //     }


    //     void SetId(int Id)
    //     {
    //         this.Id = Id;
    //     }
    //     void SetName(string name)
    //     {
    //         this.name = name;
    //     }

    //     void SetSalary(float salary)
    //     {
    //         this.salary = salary;
    //     }
    }
}