using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WasteManagment
{
    [TestClass]

    public class RecyclingCenterTests
    {
        WasteManagement.RecyclingCenter _center;
        [TestInitialize]
        public void Init() 
        {
            _center = new WasteManagement.RecyclingCenter();
        }
        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero() 
        {
            Assert.AreEqual(0, _center.DeliveryCount());

        }
    }
    
}
