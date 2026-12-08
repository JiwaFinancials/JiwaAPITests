using JiwaFinancials.Jiwa.JiwaServiceModel;
using NUnit.Framework;
using ServiceStack;
using System;
using System.Threading.Tasks;
using static ServiceStack.Diagnostics.Events;

namespace JiwaAPITests.SupplierReturns
{
    public class Credit : SupplierReturnTestBase
    {
        #region "{Main}"
        [Test]
        public async Task SupplierReturnCredit_CRUD()
        {
            string creditID = await CreateCreditAsync();

            // Read the created supplier return credit
            SupplierReturnCreditGETRequest creditGetReq = new SupplierReturnCreditGETRequest()
            {
                CreditID = creditID
            };
            var creditGetRes = await Client.GetAsync(creditGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(creditGetRes.RecID, Is.EqualTo(creditID));
            Assert.That(creditGetRes.CreditorID, Is.Not.Null.And.Not.Empty);

            // Update the supplier return credit
            SupplierReturnCreditPATCHRequest creditPatchReq = new SupplierReturnCreditPATCHRequest()
            {
                CreditID = creditID,
                CreditorRef = "Updated SR" + RandomString(6)
            };
            var creditPatchRes = await Client.PatchAsync(creditPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(creditPatchRes.RecID, Is.EqualTo(creditID));
            Assert.That(creditPatchRes.CreditorRef, Is.EqualTo(creditPatchReq.CreditorRef));

            // Verify the update
            creditGetRes = await Client.GetAsync(creditGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(creditGetRes.CreditorRef, Is.EqualTo(creditPatchReq.CreditorRef));

            // Delete the supplier return credit
            await Client.DeleteAsync(new SupplierReturnCreditDELETERequest()
            {
                CreditID = creditID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the deleted credit can no longer be read
            await AssertNotFound(() => Client.GetAsync(creditGetReq));
        }

        [Test]
        public async Task SupplierReturnCredit_FromShipments_NotFound_ForInvalidShipment()
        {
            // Attempt to create a supplier return credit from a non-existent shipment.
            SupplierReturnCreditCreateFromShipmentsRequest creditCreateReq = new SupplierReturnCreditCreateFromShipmentsRequest()
            {
                ShipmentIDs = new[] { Guid.NewGuid().ToString() }
            };

            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.PostAsync(creditCreateReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task SupplierReturnCredit_GET_NotFound_ForInvalidCreditID()
        {
            // Attempt to read a supplier return credit that does not exist.
            SupplierReturnCreditGETRequest creditGetReq = new SupplierReturnCreditGETRequest()
            {
                CreditID = Guid.NewGuid().ToString()
            };

            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(creditGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task SupplierReturnCredit_Activate_NotFound_ForInvalidCreditID()
        {
            // Attempt to activate a supplier return credit that does not exist.
            SupplierReturnCreditACTIVATERequest creditActivateReq = new SupplierReturnCreditACTIVATERequest()
            {
                CreditID = Guid.NewGuid().ToString()
            };

            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.PostAsync(creditActivateReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task SupplierReturnCredit_POST_NotFound_ForInvalidCreditorID()
        {
            // Attempt to create a supplier return credit for a creditor that does not exist.
            SupplierReturnCreditPOSTRequest creditCreateReq = new SupplierReturnCreditPOSTRequest()
            {
                CreditorID = Guid.NewGuid().ToString()
            };

            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.PostAsync(creditCreateReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task SupplierReturnCredit_PATCH_NotFound_ForInvalidCreditID()
        {
            // Attempt to update a supplier return credit that does not exist.
            SupplierReturnCreditPATCHRequest creditPatchReq = new SupplierReturnCreditPATCHRequest()
            {
                CreditID = Guid.NewGuid().ToString()
            };

            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.PatchAsync(creditPatchReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }
        #endregion
    }
}
