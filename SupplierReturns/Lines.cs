using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class Lines : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditLine_CRUD()
        {
            string creditID = await CreateCreditAsync();

            // Create an inventory item for the supplier return line
            InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(8),
                Description = "Supplier Return Line Item",
                DefaultPrice = 25.50M
            };
            InventoryItem itemCreateRes = await Client.PostAsync(itemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(itemCreateRes.InventoryID, Is.Not.Null.And.Not.Empty);

            // Add a line to the supplier return credit
            SupplierReturnCreditLinePOSTRequest lineCreateReq = new SupplierReturnCreditLinePOSTRequest()
            {
                CreditID = creditID,
                InventoryID = itemCreateRes.InventoryID,
                Remark = "Supplier Return Line " + RandomString(6)
            };
            var lineCreateRes = await Client.PostAsync(lineCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(lineCreateRes.SupplierReturnCreditLineID, Is.Not.Null.And.Not.Empty);
            Assert.That(lineCreateRes.InventoryID, Is.EqualTo(itemCreateRes.InventoryID));
            Assert.That(lineCreateRes.PartNo, Is.EqualTo(itemCreateRes.PartNo));

            // Read all supplier return lines and ensure the new line is present
            SupplierReturnCreditLinesGETManyRequest linesGetManyReq = new SupplierReturnCreditLinesGETManyRequest()
            {
                CreditID = creditID
            };
            var linesGetManyRes = await Client.GetAsync(linesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(linesGetManyRes.Any(x => x.SupplierReturnCreditLineID == lineCreateRes.SupplierReturnCreditLineID), Is.True);

            // Read the created supplier return line
            SupplierReturnCreditLineGETRequest lineGetReq = new SupplierReturnCreditLineGETRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineCreateRes.SupplierReturnCreditLineID
            };
            var lineGetRes = await Client.GetAsync(lineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineGetRes.SupplierReturnCreditLineID, Is.EqualTo(lineCreateRes.SupplierReturnCreditLineID));
            Assert.That(lineGetRes.PartNo, Is.EqualTo(itemCreateRes.PartNo));

            // Update the supplier return line
            SupplierReturnCreditLinePATCHRequest linePatchReq = new SupplierReturnCreditLinePATCHRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineCreateRes.SupplierReturnCreditLineID,
                Remark = "Updated Supplier Return Line " + RandomString(6)
            };
            var linePatchRes = await Client.PatchAsync(linePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(linePatchRes.SupplierReturnCreditLineID, Is.EqualTo(lineCreateRes.SupplierReturnCreditLineID));
            Assert.That(linePatchRes.Remark, Is.EqualTo(linePatchReq.Remark));

            // Verify the line update
            lineGetRes = await Client.GetAsync(lineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineGetRes.Remark, Is.EqualTo(linePatchReq.Remark));

            // Remove the supplier return line
            await Client.DeleteAsync(new SupplierReturnCreditLineDELETERequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineCreateRes.SupplierReturnCreditLineID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the deleted line can no longer be read or listed
            await AssertNotFound(() => Client.GetAsync(lineGetReq));
            linesGetManyRes = await Client.GetAsync(linesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(linesGetManyRes.Any(x => x.SupplierReturnCreditLineID == lineCreateRes.SupplierReturnCreditLineID), Is.False);

            // Remove the inventory item created for this test
            await Client.DeleteAsync(new InventoryDELETERequest()
            {
                InventoryID = itemCreateRes.InventoryID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }
    }
}
