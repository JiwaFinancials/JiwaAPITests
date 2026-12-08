using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class CustomFieldValues : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCredit_CustomFieldValues_GETMany()
        {
            string creditID = await CreateCreditAsync();

            // Read all custom field values for the supplier return credit.
            SupplierReturnCreditCustomFieldValuesGETManyRequest valuesGetManyReq = new SupplierReturnCreditCustomFieldValuesGETManyRequest()
            {
                CreditID = creditID
            };
            List<CustomFieldValue> valuesGetManyRes = await Client.GetAsync(valuesGetManyReq);

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuesGetManyRes, Is.Not.Null);
        }

        [Test]
        public async Task SupplierReturnCredit_CustomFieldValue_GET_PATCH()
        {
            string creditID = await CreateCreditAsync();
            List<CustomFieldValue> values = await Client.GetAsync(new SupplierReturnCreditCustomFieldValuesGETManyRequest()
            {
                CreditID = creditID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                Assert.Ignore("No supplier return credit custom field values are configured, so the item routes cannot be exercised.");
            }

            CustomFieldValue value = values[0];
            SupplierReturnCreditCustomFieldValueGETRequest valueGetReq = new SupplierReturnCreditCustomFieldValueGETRequest()
            {
                CreditID = creditID,
                SettingID = value.SettingID
            };

            // Read the custom field value.
            CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

            // Update the custom field value without changing its existing contents.
            SupplierReturnCreditCustomFieldValuePATCHRequest valuePatchReq = new SupplierReturnCreditCustomFieldValuePATCHRequest()
            {
                CreditID = creditID,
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
    }
}
