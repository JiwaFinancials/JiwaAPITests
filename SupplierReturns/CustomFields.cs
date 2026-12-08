using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests.SupplierReturns
{
    public class CustomFields : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCredit_CustomFields_GET()
        {
            // Read supplier return credit custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SupplierReturnCreditCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SupplierReturnCredit_CustomField_GET()
        {
            // Find a configured supplier return credit custom field.
            List<CustomField> customFields = await Client.GetAsync(new SupplierReturnCreditCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                Assert.Ignore("No supplier return credit custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SupplierReturns/Credit/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }

        [Test]
        public async Task SupplierReturnCreditLines_CustomFields_GET()
        {
            // Read supplier return credit line custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SupplierReturnCreditLineCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SupplierReturnCreditLines_CustomField_GET()
        {
            // Find a configured supplier return credit line custom field.
            List<CustomField> customFields = await Client.GetAsync(new SupplierReturnCreditLineCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                Assert.Ignore("No supplier return credit line custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SupplierReturns/Credit/Lines/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }
    }
}
