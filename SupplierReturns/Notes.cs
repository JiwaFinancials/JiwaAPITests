using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Notes;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;
using SupplierReturnNoteDto = JiwaFinancials.Jiwa.JiwaServiceModel.Notes.Note;
using SupplierReturnNoteTypeDto = JiwaFinancials.Jiwa.JiwaServiceModel.Notes.NoteType;

namespace JiwaAPITests.SupplierReturns
{
    public class Notes : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditNote_CRUD()
        {
            string creditID = await CreateCreditAsync();

            // Read note types and use one to create the supplier return note
            var noteTypesGetManyRes = await Client.GetAsync(new SupplierReturnCreditNoteTypesGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(noteTypesGetManyRes.Count, Is.GreaterThan(0));

            // Append a note to the supplier return credit
            SupplierReturnCreditNotePOSTRequest noteCreateReq = new SupplierReturnCreditNotePOSTRequest()
            {
                CreditID = creditID,
                NoteText = "Supplier Return Note " + RandomString(12),
                NoteType = new SupplierReturnNoteTypeDto()
                {
                    NoteTypeID = noteTypesGetManyRes[0].NoteTypeID
                }
            };
            SupplierReturnNoteDto noteCreateRes = await Client.PostAsync(noteCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(noteCreateRes.NoteID, Is.Not.Null.And.Not.Empty);
            Assert.That(noteCreateRes.NoteText, Is.EqualTo(noteCreateReq.NoteText));

            // Read all supplier return notes and ensure the new note is present
            SupplierReturnCreditNotesGETManyRequest notesGetManyReq = new SupplierReturnCreditNotesGETManyRequest()
            {
                CreditID = creditID
            };
            var notesGetManyRes = await Client.GetAsync(notesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(notesGetManyRes.Any(x => x.NoteID == noteCreateRes.NoteID), Is.True);

            // Read the created supplier return note
            SupplierReturnCreditNoteGETRequest noteGetReq = new SupplierReturnCreditNoteGETRequest()
            {
                CreditID = creditID,
                NoteID = noteCreateRes.NoteID
            };
            SupplierReturnNoteDto noteGetRes = await Client.GetAsync(noteGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(noteGetRes.NoteID, Is.EqualTo(noteCreateRes.NoteID));
            Assert.That(noteGetRes.NoteText, Is.EqualTo(noteCreateReq.NoteText));

            // Update the supplier return note
            SupplierReturnCreditNotePATCHRequest notePatchReq = new SupplierReturnCreditNotePATCHRequest()
            {
                CreditID = creditID,
                NoteID = noteCreateRes.NoteID,
                NoteText = "Updated Supplier Return Note " + RandomString(8)
            };
            SupplierReturnNoteDto notePatchRes = await Client.PatchAsync(notePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(notePatchRes.NoteID, Is.EqualTo(noteCreateRes.NoteID));
            Assert.That(notePatchRes.NoteText, Is.EqualTo(notePatchReq.NoteText));

            // Verify the note update
            noteGetRes = await Client.GetAsync(noteGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(noteGetRes.NoteText, Is.EqualTo(notePatchReq.NoteText));

            // Remove the supplier return note
            await Client.DeleteAsync(new SupplierReturnCreditNoteDELETERequest()
            {
                CreditID = creditID,
                NoteID = noteCreateRes.NoteID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the deleted note can no longer be read or listed
            await AssertNotFound(() => Client.GetAsync(noteGetReq));
            notesGetManyRes = await Client.GetAsync(notesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(notesGetManyRes.Any(x => x.NoteID == noteCreateRes.NoteID), Is.False);
        }
    }
}
