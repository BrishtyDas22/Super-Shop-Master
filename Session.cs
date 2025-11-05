using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace supershop
{
    public static class Session
    {
       
        public static string Username { get; set; }
 
       

        // Method to clear the session
        public static void ClearSession()
        {
           
            Username = null;
          
      
        }

        // Method to check if the user is logged in
        
        
    }
}
