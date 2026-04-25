using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.custom_exception_folder
{
 
    internal class Custom_exception:Exception
    {
        public Custom_exception()
        {
            
        }
        public Custom_exception(string meassge):base(meassge)
        {
        
            
        }
        public Custom_exception(string meassge,Exception innerexception):
            base(meassge, innerexception)
        {
            
        }
    }
}
