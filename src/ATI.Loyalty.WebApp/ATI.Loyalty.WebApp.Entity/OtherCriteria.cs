using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class OtherCriteria
    {
        public long EnrollmentOtherCriteriaID { get; set; }
        public bool EnableContactPreference { get; set; }
        public bool EnablePrintCard { get; set; }
        public bool PromptDefault { get; set; }
        public int DefaultCount { get; set; }
        public bool PromptUserDefined { get; set; }
        public bool DisplaySSN { get; set; }
        public bool EnableDuplicateCheck { get; set; }
        public bool DisablePOBoxFor { get; set; }
        public long? DefaultEnrollmentCountry { get; set; }
        public bool EnableTempAddress { get; set; }
        public int MinEnrollmentAge { get; set; }
        public int? ExceptionCount { get; set; }
        public string POBox { get; set; }
        public string CreatedBy { get; set; }
        public bool DefaultOptIn { get; set; }
        public int MaxActiveCards { get; set; }
        public long MenuId { get; set; }
        public int UserId { get; set; }
        public List<EnrollmentException> enrollmentException { get; set; }
    }

    [Serializable]
    public class EnrollmentException
    {
        public long EnrollmentExceptionID { get; set; }
        public long PropertyID { get; set; }
        public int Age { get; set; }
        public string CreatedBy { get; set; }
    }

    [Serializable]
    public class ExceptionProperty
    {
        public string PropertyName { get; set; }
        public long PropertyID { get; set; }
    }
}
