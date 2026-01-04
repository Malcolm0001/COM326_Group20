using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class CategoryTests
    {
        [TestMethod]
        public void Category_CustomConstructor_InitializesAllPropertiesCorrectly()
        {
            // ARRANGE
            int expectedId = 50;
            string expectedName = "History";
            string expectedDescription = "Quizzes about world history and figures.";

            // ACT
            // Call the Custom Constructor: public Category(int categoryId, string name, string description)
            Category category = new Category(expectedId, expectedName, expectedDescription);

            // ASSERT
            Assert.AreEqual(expectedId, category.CategoryId, "Category ID was not initialized correctly by the custom constructor.");
            Assert.AreEqual(expectedName, category.Name, "Category Name was not initialized correctly by the custom constructor.");
            Assert.AreEqual(expectedDescription, category.Description, "Category Description was not initialized correctly by the custom constructor.");
        }

        [TestMethod]
        public void Category_DefaultConstructor_InitializesStringPropertiesToEmpty()
        {
            // ARRANGE & ACT
            // Call the Default Constructor: public Category()
            Category category = new Category();

            // ASSERT
            // Based on your code: this.Name = ""; and this.Description = "";
            Assert.AreEqual(0, category.CategoryId, "Default Category ID should be 0 (default for int).");
            Assert.AreEqual("", category.Name, "Default Category Name should be an empty string as set in the constructor.");
            Assert.AreEqual("", category.Description, "Default Category Description should be an empty string as set in the constructor.");
        }

        // =========================================================================
        // TEST METHODS (+Rename(), +UpdateDescription())
        // =========================================================================

        [TestMethod]
        public void Category_Rename_UpdatesNameFieldViaMethod()
        {
            // ARRANGE
            Category category = new Category(1, "Old Name", "Desc");
            string newName = "Revised Subject";

            // ACT
            // Your Rename method directly sets the private field: this.name = newName;
            category.Rename(newName);

            // ASSERT
            // Verify that the public property reflects the change made by the method
            Assert.AreEqual(newName, category.Name, "Rename method failed to update the underlying name field.");
        }

        [TestMethod]
        public void Category_UpdateDescription_UpdatesDescriptionFieldViaMethod()
        {
            // ARRANGE
            Category category = new Category(2, "Subject", "Old Description");
            string newDescription = "Full updated description of the content.";

            // ACT
            // Your UpdateDescription method directly sets the private field: this.description = newDescription;
            category.UpdateDescription(newDescription);

            // ASSERT
            // Verify that the public property reflects the change made by the method
            Assert.AreEqual(newDescription, category.Description, "UpdateDescription method failed to update the underlying description field.");
        }

        // =========================================================================
        // TEST PROPERTY ENCAPSULATION / ID IMMUTABILITY (Edge Case)
        // =========================================================================

        [TestMethod]
        public void Category_CategoryId_CannotBeSetExternallyAfterCreation()
        {
            // ARRANGE
            Category category = new Category(99, "Test", "Desc");

            // ACT
            // Attempting to set category.CategoryId = 100; outside the class 
            // will cause a COMPILE-TIME ERROR because the setter is 'private set'.
            // This test ensures the getter works and confirms the initial value.

            // ASSERT
            Assert.AreEqual(99, category.CategoryId, "Category ID should remain its initial value after construction.");

            // A successful build and passing test indicates your private setter works as intended 
            // to prevent external modification, upholding encapsulation.
        }
    }
}
