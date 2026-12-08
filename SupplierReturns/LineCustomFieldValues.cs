using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class LineCustomFieldValues : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditLine_CustomFieldValues_GETMany()
        {
            (string creditID, string lineID) = await CreateCreditLineAsync();

            // Read all custom field values for the supplier return credit line.
            SupplierReturnCreditLineCustomFieldValuesGETManyRequest valuesGetManyReq = new SupplierReturnCreditLineCustomFieldValuesGETManyRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineID
            };
            List<CustomFieldValue> valuesGetManyRes = await Client.GetAsync(valuesGetManyReq);

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuesGetManyRes, Is.Not.Null);
        }

        [Test]
        public async Task SupplierReturnCreditLine_CustomFieldValue_GET_PATCH()
        {
            (string creditID, string lineID) = await CreateCreditLineAsync();
            List<CustomFieldValue> values = await Client.GetAsync(new SupplierReturnCreditLineCustomFieldValuesGETManyRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                Assert.Ignore("No supplier return credit line custom field values are configured, so the item routes cannot be exercised.");
            }

            CustomFieldValue value = values[0];
            SupplierReturnCreditLineCustomFieldValueGETRequest valueGetReq = new SupplierReturnCreditLineCustomFieldValueGETRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineID,
                SettingID = value.SettingID
            };

            // Read the custom field value.
            CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

            // Update the custom field value without changing its existing contents.
            SupplierReturnCreditLineCustomFieldValuePATCHRequest valuePatchReq = new SupplierReturnCreditLineCustomFieldValuePATCHRequest()
            {
                CreditID = creditID,
                SupplierReturnCreditLineID = lineID,
                SettingID = value.SettingID,
                Contents = valueGetRes.Contents ?? string.Empty
            };
            CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));
            Assert.That(valuePatchRes.Contents, Is.EqualTo(valuePatchReq.Contents));

            // Verify the custom field value can still be read after PATCH.
            valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
        }

        private async Task<(string CreditID, string LineID)> CreateCreditLineAsync()
        {
            string creditID = await CreateCreditAsync();

            // Create an inventory item for the supplier return line.
            InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(8),
                Description = "Supplier Return Custom Field Test Item",
                DefaultPrice = 10.00M
            };
            InventoryItem itemCreateRes = await Client.PostAsync(itemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(itemCreateRes.InventoryID, Is.Not.Null.And.Not.Empty);

            // Create a supplier return line.
            SupplierReturnCreditLinePOSTRequest lineCreateReq = new SupplierReturnCreditLinePOSTRequest()
            {
                CreditID = creditID,
                InventoryID = itemCreateRes.InventoryID,
                Remark = "Supplier Return Custom Field Test Line"
            };
            var lineCreateRes = await Client.PostAsync(lineCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(lineCreateRes.SupplierReturnCreditLineID, Is.Not.Null.And.Not.Empty);

            return (creditID, lineCreateRes.SupplierReturnCreditLineID);
        }
    }
}
