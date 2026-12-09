namespace TestHillerrødSejlklub;

[TestClass]
public class TestMemberRepository
{
    [TestMethod]
    public void TestAdd()
    {
        #region Arrange 
        MemberRepository repository = new MemberRepository();
        Member member1 = new Member("Fenja", 20, "12345678", "Fena@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        int lengthBefore = repository.GetAll().Count;
        #endregion

        #region Act 
        repository.Add(member1);
        int lengthAfter = repository.GetAll().Count;
        #endregion

        #region Assert
        Assert.AreEqual(lengthBefore + 1, lengthAfter);
        #endregion
    }

    [TestMethod]
    public void TestUpdate()
    {
        #region Arrange 
        MemberRepository repository = new MemberRepository();
        Member member1 = new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        Member newMember = new Member("Alberte", 21, "12345678", "Alberte@gmail.com", new Address("Mangovej", "1", "Mangoby", "1000", "FrugtKomune"), true, "Admin");
        #endregion

        #region Act 
        repository.Add(member1);
        Assert.AreSame(member1, repository.Get(1));
        Member result = repository.Update(1, newMember);
        #endregion

        #region Assert
        Assert.AreSame(newMember, result);
        Assert.AreSame(newMember, repository.Get(1));
        Assert.ThrowsExactly<ArgumentException>(() => repository.Update(5, newMember));

        #endregion

    }

    [TestMethod]
    public void TestGetAll()
    {
        #region Arrange 
        MemberRepository repository = new MemberRepository();
        Member member1 = new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        Member member2 = new Member("Alberte", 21, "12345678", "Alberte@gmail.com", new Address("Mangovej", "1", "Mangoby", "1000", "FrugtKomune"), true, "Admin");
        #endregion

        #region Act 
        repository.Add(member1);
        repository.Add(member2);
        #endregion

        #region Assert
        Assert.AreEqual(2, repository.GetAll().Count);
        #endregion 

    }

    [TestMethod]
    public void TestGet()
    {
        #region Arrange 
        MemberRepository repository = new MemberRepository();
        Member member1 = new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        #endregion

        #region Act 
        repository.Add(member1);
        #endregion

        #region Assert 
        Assert.AreSame(member1, repository.Get(1));
        Assert.ThrowsExactly<ArgumentException>(() => repository.Get(5));
        #endregion
    }

    [TestMethod]
    public void TestDelete()
    {
        #region Arrange 
        MemberRepository repository = new MemberRepository();
        Member member1 = new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        #endregion

        #region Act 
        repository.Add(member1);
        Assert.AreSame(member1, repository.Get(1));
        int lengthBefore = repository.GetAll().Count;

        repository.Delete(1);
        int lengthAfter = repository.GetAll().Count;
        #endregion

        #region Assert
        Assert.AreEqual(lengthBefore - 1, lengthAfter);
        Assert.ThrowsExactly<ArgumentException>(() => repository.Delete(5));
        #endregion
    }

}

