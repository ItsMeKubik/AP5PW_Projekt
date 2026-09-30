using Microsoft.AspNetCore.Identity;

namespace Utulek.Infrastructure
{
    public class Role : IdentityRole<int>
    {  
        public Role(string role) : base(role)
        {
            
        }
        public Role() : base()
        {
            
        }
    }
    
}

