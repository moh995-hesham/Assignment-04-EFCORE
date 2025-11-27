using Assignment_04_EFCORE.AirlineDBcontext;
using Microsoft.EntityFrameworkCore;

namespace Assignment_04_EFCORE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AirDbcontext dbcontext = new AirDbcontext();
            #region LOAD

            #region Q-1
            //var emp = dbcontext.Aircrafts.Include(e => e.Routes_Airctaft).ThenInclude(p=>p.Route_l);
            //foreach (var i in emp)
            //{
            //    Console.WriteLine(i.ID_AL);
            //    Console.WriteLine(i.Capacity);
            //    foreach (var ic in i.Routes_Airctaft)
            //    {
            //        Console.WriteLine(ic.Route_l.Id);
            //        Console.WriteLine(ic.Route_l.Origin);
            //        Console.WriteLine(ic.Route_l.Distance);
            //        Console.WriteLine(ic.Route_l.Distination);



            //    }  
            #endregion

            #region Q-2

            //var emp = dbcontext.AirLines.Include(e => e.EmployeesBYAIRLIn).ThenInclude(l => l.Emp_Qualification_i);
            //foreach (var i in emp)
            //{
            //    Console.WriteLine(i.Name);
            //    Console.WriteLine(i.Address);
            //    Console.WriteLine(i.CONT_Person);
            //    foreach (var ic in i.EmployeesBYAIRLIn)
            //    {
            //        Console.WriteLine(ic.Id);

            //        Console.WriteLine(ic.AirLine_id);

            //        Console.WriteLine(ic.Emp_Qualification_i.Qualification);

            //    }



            //}





            #endregion

            #region Q-3
            //var air = dbcontext.AirLines.Include(e => e.Transactions_WORk.Where(e => e.Amount > 10000));
            //foreach (var item in air)
            //{
            //    Console.WriteLine(item.Name);
            //    Console.WriteLine(item.Address);
            //    foreach (var item1 in item.Transactions_WORk)
            //    {
            //        Console.WriteLine(item1.Amount);
            //        Console.WriteLine(item1.Description);
            //    }
            //}






            #endregion

            #region Q-4

            //var ro = dbcontext.Route.Include(r => r.Aircraft_ROute).ThenInclude(t=>t.AIR_l);

            //foreach (var i in ro)
            //{
            //    Console.WriteLine(i.Distance);
            //    Console.WriteLine(i.Classification);
            //    foreach (var r in i.Aircraft_ROute) {

            //        Console.WriteLine(r.AIR_l.MODEL);
            //    }

            //}





            #endregion

            #region Q-5
            //var all = dbcontext.AirLines.Include(r => r.AirLine_Phone_o);
            //foreach (var i in all)
            //{
            //    Console.WriteLine(i.Id_AIRLine);
            //    Console.WriteLine(i.Address);
            //    Console.WriteLine(i.Name);

            //    foreach (var it in i.AirLine_Phone_o)
            //    {
            //        Console.WriteLine(it.MODEL);
            //        Console.WriteLine(it.Capacity);


            //    }

            //}

            //// في جزء فون مش عايز يربط بينهم

            #endregion






            #endregion



            #region joinOperator
            #region Q-1
            //var empAir = dbcontext.AirLines.GroupJoin(dbcontext.Employees, d => d.Id_AIRLine, e => e.AirLine_id
            //    , (p, l) => new
            //    {
            //        p.Name,
            //        p.Address,
            //        Employees = l

            //    });
            //foreach (var i in empAir)
            //{
            //    Console.WriteLine(i.Name);
            //    Console.WriteLine(i.Address);
            //    foreach (var it in i.Employees)
            //    {
            //        Console.WriteLine(it.Name);
            //        Console.WriteLine(it.AirLine_id);
            //        Console.WriteLine(it.Gender);
            //    }

            //} 
            #endregion

            #region Q-2


            //var rou = from i in dbcontext.Aircrafts
            //    join o in dbcontext.Aircraft_Routes
            //    on i.Id equals o.Route_id
            //    from r in dbcontext.Route
            //    join w in dbcontext.Aircraft_Routes
            //    on r.Id equals w.Route_id

            //    select new
            //    {
            //        i.Id,
            //        i.Capacity,
            //        i.Name,
            //        i.MODEL,
            //        r.Distance,
            //        r.Origin,
            //        w.price


            //    };

            //foreach (var i in rou)
            //{
            //    Console.WriteLine($"{i.Name}{i.Id}{i.MODEL}\n {i.Distance}{i.Capacity}{i.Origin}");


            //}

            #endregion

            #region Q-3
            //var air = dbcontext.AirLines.GroupJoin(dbcontext.Aircrafts, e => e.Id_AIRLine, a => a.ID_AL, (k, f) => new
            //{
            //    k.Name,
            //    k.Address
            //, k.Id_AIRLine
            //, Model = f


            //});
            //foreach (var e in air) 
            //{
            //    Console.WriteLine(e.Id_AIRLine);
            //    Console.WriteLine(e.Name);
            //    Console.WriteLine(e.Address);
            //    foreach (var i in e.Model)
            //    {
            //        Console.WriteLine(i.MODEL);
            //    }


            //}


            #endregion

            #region Q-4

            //var tra = dbcontext.AirLines.GroupJoin(dbcontext.Transactions, e => e.Id_AIRLine, u => u.AIrLine_Id,
            //    (w,n)=>new 
            //    {
                
            //    w.Id_AIRLine,
            //    w.Name,
            //    Transactions=n
                
                
            //    });
            //foreach (var tr in tra) 
            //{
            //    Console.WriteLine(tr.Name);
            //    foreach (var i in tr.Transactions) 
            //    {
            //      if (i.Amount > 20000)
            //        {
            //            Console.WriteLine(i.Amount);
            //            Console.WriteLine(i.Description);
            //            Console.WriteLine(i.Date);
            //        }
            //    }
            
            
            //}



          #endregion




                #endregion






            ////// الباقي في (project)التاني

























        }
    }
}
