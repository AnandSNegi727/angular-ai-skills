using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class DuplicateCriteria
    {
        public long EnrollmentDuplicateID { get; set; }
        public bool IsFirstName { get; set; }
        public bool IsLastName { get; set; }
        public bool IsBirthday { get; set; }
        public bool IsGender { get; set; }
        public bool IsCity { get; set; }
        public bool IsState { get; set; }
        public bool IsAddress { get; set; }
        public bool IsArchived { get; set; }
        public string MenuId { get; set; }
        public int UserId { get; set; }
        public string CreatedBy { get; set; }
    }
}
