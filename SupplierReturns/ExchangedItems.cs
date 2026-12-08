using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;
using SupplierReturnCodeDto = JiwaFinancials.Jiwa.JiwaServiceModel.SupplierReturns.ReturnCode;

namespace JiwaAPITests.SupplierReturns
{
    public class ExchangeLines : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditExchangeLine_CRUD()
        {
            string creditID = await CreateCreditAsync();
            string inventoryID = null;
            string lineID = null;
            string exchangeLineID = null;
            bool exchangeLineDeleted = false;

            try
            {
                // Create inventory for the supplier return Exchange line and exchange line
                InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest
                {
                    PartNo = RandomString(8),
                    Description = "Supplier Return Exchange Line",
                    DefaultPrice = 25.50M
                };
                InventoryItem itemCreateRes = await Client.PostAsync(itemCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(itemCreateRes.InventoryID, Is.Not.Null.And.Not.Empty);
                inventoryID = itemCreateRes.InventoryID;

                // Add an Exchange line to the supplier return credit
                SupplierReturnCreditLinePOSTRequest lineCreateReq = new SupplierReturnCreditLinePOSTRequest
                {
                    CreditID = creditID,
                    InventoryID = inventoryID,
                    ReturnCode = new SupplierReturnCodeDto
                    {
                        Code = "EX",
                        Description = "Exchange",
                        ReturnType = SupplierReturnCodeDto.ReturnTypes.Exchange
                    },
                    Remark = "Supplier Return Exchange Line " + RandomString(6)
                };
                var lineCreateRes = await Client.PostAsync(lineCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(lineCreateRes.SupplierReturnCreditLineID, Is.Not.Null.And.Not.Empty);
                Assert.That(lineCreateRes.ReturnCode.Code, Is.EqualTo("EX"));
                lineID = lineCreateRes.SupplierReturnCreditLineID;

                // Append an exchange line to the Exchange line
                SupplierReturnCreditExchangeLinePOSTRequest exchangeLineCreateReq = new SupplierReturnCreditExchangeLinePOSTRequest
                {
                    CreditID = creditID,
                    InventoryID = inventoryID,
                    SupplierReturnCreditLineID = lineID,
                    Quantity = 1,
                    Remark = "Supplier Return Exchange Line " + RandomString(6)
                };
                var exchangeLineCreateRes = await Client.PostAsync(exchangeLineCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(exchangeLineCreateRes.SupplierReturnCreditExchangeLineID, Is.Not.Null.And.Not.Empty);
                Assert.That(exchangeLineCreateRes.InventoryID, Is.EqualTo(inventoryID));
                Assert.That(exchangeLineCreateRes.SupplierReturnCreditLineID, Is.EqualTo(lineID));
                Assert.That(exchangeLineCreateRes.Quantity, Is.EqualTo(exchangeLineCreateReq.Quantity));
                Assert.That(exchangeLineCreateRes.Remark, Is.EqualTo(exchangeLineCreateReq.Remark));
                exchangeLineID = exchangeLineCreateRes.SupplierReturnCreditExchangeLineID;

                // Read all supplier return exchange lines and ensure the new item is present
                SupplierReturnCreditExchangeLinesGETManyRequest exchangeLinesGetManyReq = new SupplierReturnCreditExchangeLinesGETManyRequest
                {
                    CreditID = creditID
                };
                var exchangeLinesGetManyRes = await Client.GetAsync(exchangeLinesGetManyReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangeLinesGetManyRes.Any(x => x.SupplierReturnCreditExchangeLineID == exchangeLineID), Is.True);

                // Read the created supplier return exchange line
                SupplierReturnCreditExchangeLineGETRequest exchangeLineGetReq = new SupplierReturnCreditExchangeLineGETRequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangeLineID = exchangeLineID
                };
                var exchangeLineGetRes = await Client.GetAsync(exchangeLineGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangeLineGetRes.SupplierReturnCreditExchangeLineID, Is.EqualTo(exchangeLineID));
                Assert.That(exchangeLineGetRes.InventoryID, Is.EqualTo(inventoryID));
                Assert.That(exchangeLineGetRes.SupplierReturnCreditLineID, Is.EqualTo(lineID));
                Assert.That(exchangeLineGetRes.Quantity, Is.EqualTo(exchangeLineCreateReq.Quantity));
                Assert.That(exchangeLineGetRes.Remark, Is.EqualTo(exchangeLineCreateReq.Remark));

                // Update the exchange line with PATCH
                SupplierReturnCreditExchangeLinePATCHRequest exchangeLinePatchReq = new SupplierReturnCreditExchangeLinePATCHRequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangeLineID = exchangeLineID,
                    Remark = "Updated Supplier Return Exchange Line " + RandomString(6)
                };
                var exchangeLinePatchRes = await Client.PatchAsync(exchangeLinePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangeLinePatchRes.SupplierReturnCreditExchangeLineID, Is.EqualTo(exchangeLineID));
                Assert.That(exchangeLinePatchRes.Remark, Is.EqualTo(exchangeLinePatchReq.Remark));

                // Verify the PATCH update
                exchangeLineGetRes = await Client.GetAsync(exchangeLineGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangeLineGetRes.Remark, Is.EqualTo(exchangeLinePatchReq.Remark));

                // Remove the supplier return exchange line
                await Client.DeleteAsync(new SupplierReturnCreditExchangeLineDELETERequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangeLineID = exchangeLineID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                exchangeLineDeleted = true;

                // Verify the deleted exchange line is not available by ID or in the collection
                await AssertNotFound(() => Client.GetAsync(exchangeLineGetReq));
                exchangeLinesGetManyRes = await Client.GetAsync(exchangeLinesGetManyReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangeLinesGetManyRes.Any(x => x.SupplierReturnCreditExchangeLineID == exchangeLineID), Is.False);
            }
            finally
            {
                if (!exchangeLineDeleted && !string.IsNullOrEmpty(exchangeLineID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditExchangeLineDELETERequest
                    {
                        CreditID = creditID,
                        SupplierReturnCreditExchangeLineID = exchangeLineID
                    });
                }

                if (!string.IsNullOrEmpty(lineID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditLineDELETERequest
                    {
                        CreditID = creditID,
                        SupplierReturnCreditLineID = lineID
                    });
                }

                if (!string.IsNullOrEmpty(inventoryID))
                {
                    await Client.DeleteAsync(new InventoryDELETERequest { InventoryID = inventoryID });
                }
            }
        }
    }
}
