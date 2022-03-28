using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Manager
{
    public class BCOProgramManager
    {
        public List<BCOProgramType> GetProgramType(BCOProgramType objEntity)
        {
            return BCOProgramDAL.GetProgramType(objEntity);
        }
        public long InsertProgramType(BCOProgramType objEntity)
        {
            return BCOProgramDAL.InsertBCOProgram(objEntity);
        }
        public long UpdateProgramType(BCOProgramType objEntity)
        {
            return BCOProgramDAL.UpdateProgramType(objEntity);
        }
    }
}
