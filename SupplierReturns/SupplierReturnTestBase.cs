using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Creditors;
using NUnit.Framework;
using ServiceStack;
using System;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class SupplierReturnTestBase : JiwaAPITest
    {
        protected async Task<string> CreateCreditAsync()
        {
            // Create a creditor for the supplier return credit
            CreditorPOSTRequest creditorCreateReq = new CreditorPOSTRequest()
            {
                AccountNo = "SR" + RandomString(8),
                Name = "Supplier Return Test " + RandomString(8)
            };

            var creditorCreateRes = await Client.PostAsync(creditorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(creditorCreateRes.CreditorID, Is.Not.Null.And.Not.Empty);

            // Create a supplier return credit
            SupplierReturnCreditPOSTRequest creditCreateReq = new SupplierReturnCreditPOSTRequest()
            {
                CreditorID = creditorCreateRes.CreditorID,
                CreditDate = DateTime.Today,
                CreditorRef = "SR" + RandomString(8)
            };

            var creditCreateRes = await Client.PostAsync(creditCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(creditCreateRes.RecID, Is.Not.Null.And.Not.Empty);
            return creditCreateRes.RecID;
        }

        protected Task AssertNotFound(Func<Task> request)
        {
            return AssertStatusCode(request, 404);
        }

        protected Task AssertStatusCode(Func<Task> request, int expectedStatusCode)
        {
            WebServiceException exception = Assert.ThrowsAsync<WebServiceException>(async () => await request());
            Assert.That(exception.StatusCode, Is.EqualTo(expectedStatusCode));
            return Task.CompletedTask;
        }
    }
}
