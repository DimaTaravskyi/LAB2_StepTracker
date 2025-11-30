using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StepTracker;

namespace StepTracker.Tests
{
    [TestClass]
    public class StepTrackerTests
    {
        [TestMethod]
        public void AddSteps_ShouldIncreaseTotalSteps()
        {
            // Arrange
            var tracker = new StepTracker();

            // Act
            tracker.AddSteps(100);

            // Assert
            Assert.AreEqual(100, tracker.GetTotalSteps());
        }
    }
}


