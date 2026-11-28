using DVLD_Buisness;
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    internal class clsTestAppointment
    {



        static public DataTable GetAllAppointmentWithApplicationIDAndTestType(int LDApplicationID,clsTestType.enTestType TestType)
        {
            return clsTestAppointmentData.GetAllAppointmentWithApplicationIDAndTestType(LDApplicationID, (int)TestType);
        }
    }
}
