using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Documents;
using NUnit.Framework;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SupplierReturnDocumentDto = JiwaFinancials.Jiwa.JiwaServiceModel.Documents.Document;
using SupplierReturnDocumentTypeDto = JiwaFinancials.Jiwa.JiwaServiceModel.Documents.DocumentType;

namespace JiwaAPITests.SupplierReturns
{
    public class Documents : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditDocument_CRUD()
        {
            string creditID = await CreateCreditAsync();

            // Create a document type for the supplier return document
            SupplierReturnCreditDocumentTypePOSTRequest documentTypeCreateReq = new SupplierReturnCreditDocumentTypePOSTRequest()
            {
                Description = "Supplier Return Document Type " + RandomString(8),
                DefaultType = false
            };
            SupplierReturnDocumentTypeDto documentTypeCreateRes = await Client.PostAsync(documentTypeCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(documentTypeCreateRes.DocumentTypeID, Is.Not.Null.And.Not.Empty);

            // Append a document to the supplier return credit
            SupplierReturnCreditDocumentPOSTRequest documentCreateReq = new SupplierReturnCreditDocumentPOSTRequest()
            {
                CreditID = creditID,
                Description = "Supplier Return Document " + RandomString(8),
                PhysicalFileName = "SupplierReturnDocument.txt",
                FileBinary = Encoding.UTF8.GetBytes("Supplier return document content"),
                DocumentType = new SupplierReturnDocumentTypeDto()
                {
                    DocumentTypeID = documentTypeCreateRes.DocumentTypeID
                }
            };
            SupplierReturnDocumentDto documentCreateRes = await Client.PostAsync(documentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(documentCreateRes.DocumentID, Is.Not.Null.And.Not.Empty);
            Assert.That(documentCreateRes.Description, Is.EqualTo(documentCreateReq.Description));

            // Read all supplier return documents and ensure the new document is present
            SupplierReturnCreditDocumentsGETManyRequest documentsGetManyReq = new SupplierReturnCreditDocumentsGETManyRequest()
            {
                CreditID = creditID
            };
            var documentsGetManyRes = await Client.GetAsync(documentsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(documentsGetManyRes.Any(x => x.DocumentID == documentCreateRes.DocumentID), Is.True);

            // Read the created supplier return document
            SupplierReturnCreditDocumentGETRequest documentGetReq = new SupplierReturnCreditDocumentGETRequest()
            {
                CreditID = creditID,
                DocumentID = documentCreateRes.DocumentID
            };
            SupplierReturnDocumentDto documentGetRes = await Client.GetAsync(documentGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(documentGetRes.DocumentID, Is.EqualTo(documentCreateRes.DocumentID));
            Assert.That(documentGetRes.Description, Is.EqualTo(documentCreateReq.Description));

            // Update the supplier return document
            SupplierReturnCreditDocumentPATCHRequest documentPatchReq = new SupplierReturnCreditDocumentPATCHRequest()
            {
                CreditID = creditID,
                DocumentID = documentCreateRes.DocumentID,
                Description = "Updated Supplier Return Document " + RandomString(6)
            };
            SupplierReturnDocumentDto documentPatchRes = await Client.PatchAsync(documentPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(documentPatchRes.DocumentID, Is.EqualTo(documentCreateRes.DocumentID));
            Assert.That(documentPatchRes.Description, Is.EqualTo(documentPatchReq.Description));

            // Verify the document update
            documentGetRes = await Client.GetAsync(documentGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(documentGetRes.Description, Is.EqualTo(documentPatchReq.Description));

            // Remove the supplier return document
            await Client.DeleteAsync(new SupplierReturnCreditDocumentDELETERequest()
            {
                CreditID = creditID,
                DocumentID = documentCreateRes.DocumentID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the deleted document can no longer be read or listed
            await AssertNotFound(() => Client.GetAsync(documentGetReq));
            documentsGetManyRes = await Client.GetAsync(documentsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(documentsGetManyRes.Any(x => x.DocumentID == documentCreateRes.DocumentID), Is.False);

            // Remove the document type created for this test
            await Client.DeleteAsync(new SupplierReturnCreditDocumentTypeDELETERequest()
            {
                DocumentTypeID = documentTypeCreateRes.DocumentTypeID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }
    }
}
