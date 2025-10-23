namespace TestAccount
{
    [TestClass]
    public sealed class TestAccount
    {
        [TestMethod]
        public void CreateAccountNoArg()
        {
        }

        [TestMethod]
        public void CreateAccount()
        {
            Account account2 = new Account(name: "E", balance: 100m, accountNumber: "0000001");
        }
    }
}
