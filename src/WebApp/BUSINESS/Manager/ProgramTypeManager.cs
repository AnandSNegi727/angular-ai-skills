using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Manager
{
    public class ProgramTypeManager
    {
        //public DataSet GetOfferTypeListData(string ProgramTypeName, bool? active)
        //{
        //    return ProgramTypeDAL.GetProgramTypeListData(ProgramTypeName, active);
        //}

        public long InsertProgramType(ProgramType offerType)
        {
            return ProgramTypeDAL.InsertProgramType(offerType);
        }

        public long UpdateProgramType(ProgramType offerType)
        {
            return ProgramTypeDAL.UpdateProgramType(offerType);
        }

        public List<ProgramType> GetProgramType(ProgramType objEntity)
        {
            return ProgramTypeDAL.GetProgramType(objEntity);
        }

        public List<ProgramSubType> GetProgramSubType(ProgramSubType objEntity)
        {
            return ProgramTypeDAL.GetProgramSubType(objEntity);
        }

        public long InsertProgramSubType(ProgramSubType objEntity)
        {
            return ProgramTypeDAL.InsertProgramSubType(objEntity);
        }

        public long UpdateOfferSubType(ProgramSubType objEntity)
        {
            return ProgramTypeDAL.UpdateProgramSubType(objEntity);
        }
    }
}
