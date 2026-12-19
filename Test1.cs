namespace TDDProject
{
    [TestClass]
    public class TestDeposit
    {
        // Снятие допустимой суммы со вклада
        [TestMethod]
        public void WithdrawValidTest()
        {
            Deposit d = new Deposit();
            d.Amount = 10000;
            d.MinBalance = 3000;
            d.Percent = 10;
            Assert.IsTrue(d.Withdraw(5000));
            Assert.AreEqual(5000, d.Amount);
        }

        // Снятие суммы ровно до неснижаемого остатка
        [TestMethod]
        public void WithdrawExactMinBalanceTest()
        {
            Deposit d = new Deposit();
            d.Amount = 10000;
            d.MinBalance = 3000;
            d.Percent = 10;
            Assert.IsTrue(d.Withdraw(7000));
            Assert.AreEqual(3000, d.Amount);
        }

        // Попытка снять сумму больше допустимой
        [TestMethod]
        public void WithdrawExceedsMinBalanceTest()
        {
            Deposit d = new Deposit();
            d.Amount = 10000;
            d.MinBalance = 3000;
            d.Percent = 10;
            Assert.IsFalse(d.Withdraw(8000));
            Assert.AreEqual(10000, d.Amount);
        }

        // Пополнение вклада
        [TestMethod]
        public void AddTest()
        {
            Deposit d = new Deposit();
            d.Amount = 10000;
            d.MinBalance = 3000;
            d.Percent = 10;
            d.Add(2000);
            Assert.AreEqual(12000, d.Amount);
        }

        // Начисление процента на вклад
        [TestMethod]
        public void AddPercentTest()
        {
            Deposit d = new Deposit();
            d.Amount = 10000;
            d.MinBalance = 3000;
            d.Percent = 10;
            d.AddPercent();
            Assert.AreEqual(11000, d.Amount);
        }
    }
}
