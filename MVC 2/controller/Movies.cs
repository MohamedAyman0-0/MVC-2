using Microsoft.AspNetCore.Mvc;

namespace MVC_2.controller
{
    public class Movies :Controller
    {  
        //Movies/Index
         public string Index() 
        {
            return "halow from index ";

        }  
        //Movies/GetMovie
        public  void  GetMovie( int? id,string name)
        {

        }
      
       
    }
}
