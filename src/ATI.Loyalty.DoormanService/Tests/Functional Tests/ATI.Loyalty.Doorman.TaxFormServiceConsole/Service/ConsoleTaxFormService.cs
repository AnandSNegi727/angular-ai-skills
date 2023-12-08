using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TaxFormServiceConsole.Service
{
    public class ConsoleTaxFormService : TaxFormService
    {
        public getWinLossTaxFormsResponse getWinLossTaxForms(getWinLossTaxForms request)
        {
            return new getWinLossTaxFormsResponse();
        }

        public System.Threading.Tasks.Task<getWinLossTaxFormsResponse> getWinLossTaxFormsAsync(getWinLossTaxForms request)
        {
            return null;
        }

        public validateTaxFormResponse validateRequest(validateTaxFormRequest validateRequest1)
        {
            return new validateTaxFormResponse();
        }

        public System.Threading.Tasks.Task<validateTaxFormResponse> validateRequestAsync(validateTaxFormRequest validateRequest)
        {
            return null;
        }

        public getW2GTaxFormsResponse getW2GTaxForms(getW2GTaxForms request)
        {
            return new getW2GTaxFormsResponse();
        }

        public System.Threading.Tasks.Task<getW2GTaxFormsResponse> getW2GTaxFormsAsync(getW2GTaxForms request)
        {
            return null;
        }
    }
}
