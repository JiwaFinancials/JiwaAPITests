using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Notes;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class NoteTypes : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditNoteTypes_CRUD()
        {
            string description = "Supplier Return Note Type " + RandomString(8);
            string updatedDescription = description + " Updated";
            string noteTypeID = null;
            bool deleted = false;

            // Create a note type
            var createRes = await Client.PostAsync(new SupplierReturnCreditNoteTypePOSTRequest
            {
                Description = description,
                DefaultType = false
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(createRes.Description, Is.EqualTo(description));
            Assert.That(createRes.NoteTypeID, Is.Not.Null.And.Not.Empty);
            noteTypeID = createRes.NoteTypeID;

            try
            {
                // Read the note type list
                var getManyRes = await Client.GetAsync(new SupplierReturnCreditNoteTypesGETManyRequest());
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(getManyRes.Exists(x => x.NoteTypeID == noteTypeID), Is.True);

                // Read the created note type
                var getReq = new SupplierReturnCreditNoteTypeGETRequest { NoteTypeID = noteTypeID };
                var getRes = await Client.GetAsync(getReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(getRes.Description, Is.EqualTo(description));

                // Update the note type
                var patchRes = await Client.PatchAsync(new SupplierReturnCreditNoteTypePATCHRequest
                {
                    NoteTypeID = noteTypeID,
                    Description = updatedDescription
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(patchRes.Description, Is.EqualTo(updatedDescription));

                // Verify the update
                getRes = await Client.GetAsync(getReq);
                Assert.That(getRes.Description, Is.EqualTo(updatedDescription));

                // Delete the note type
                await Client.DeleteAsync(new SupplierReturnCreditNoteTypeDELETERequest
                {
                    NoteTypeID = noteTypeID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                deleted = true;

                // Verify deletion
                await AssertNotFound(() => Client.GetAsync(getReq));
            }
            finally
            {
                if (!deleted && !string.IsNullOrEmpty(noteTypeID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditNoteTypeDELETERequest
                    {
                        NoteTypeID = noteTypeID
                    });
                }
            }
        }
    }
}
