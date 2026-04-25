using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    internal interface IAdd_Employee
    {
        public Task<int> Addemployee();
        public Task display();
        public Task<int> modifie();
        public Task delete();
        public void bulkinsert();

        public void bulkupdate();
        public Task insert_stored_proc();
    }
}
