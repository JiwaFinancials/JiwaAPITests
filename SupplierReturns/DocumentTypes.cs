using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Documents;
using NUnit.Framework;
using ServiceStack;
using System;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class DocumentTypes : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditDocumentTypes_CRUD()
        {
            string description = "Supplier Return Document Type " + RandomString(8);
            string updatedDescription = description + " Updated";
            string documentTypeID = null;
            bool deleted = false;

            // Create a document type
            var createRes = await Client.PostAsync(new SupplierReturnCreditDocumentTypePOSTRequest
            {
                Description = description,
                DefaultType = false
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(createRes.Description, Is.EqualTo(description));
            Assert.That(createRes.DocumentTypeID, Is.Not.Null.And.Not.Empty);
            documentTypeID = createRes.DocumentTypeID;

            try
            {
                // Read the document type list
                var getManyRes = await Client.GetAsync(new SupplierReturnCreditDocumentTypesGETManyRequest());
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(getManyRes.Exists(x => x.DocumentTypeID == documentTypeID), Is.True);

                // Read the created document type
                var getReq = new SupplierReturnCreditDocumentTypeGETRequest { DocumentTypeID = documentTypeID };
                var getRes = await Client.GetAsync(getReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(getRes.Description, Is.EqualTo(description));

                // Update the document type
                var patchRes = await Client.PatchAsync(new SupplierReturnCreditDocumentTypePATCHRequest
                {
                    DocumentTypeID = documentTypeID,
                    Description = updatedDescription
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(patchRes.Description, Is.EqualTo(updatedDescription));

                // Verify the update
                getRes = await Client.GetAsync(getReq);
                Assert.That(getRes.Description, Is.EqualTo(updatedDescription));

                // Delete the document type
                await Client.DeleteAsync(new SupplierReturnCreditDocumentTypeDELETERequest
                {
                    DocumentTypeID = documentTypeID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                deleted = true;

                // Verify deletion
                await AssertNotFound(() => Client.GetAsync(getReq));
            }
            finally
            {
                if (!deleted && !string.IsNullOrEmpty(documentTypeID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditDocumentTypeDELETERequest
                    {
                        DocumentTypeID = documentTypeID
                    });
                }
            }
        }
    }
}
