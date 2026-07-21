using Golabgiri.Domain.Entities.Transactions;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.Exceptions;
using Golabgiri.Domain.SharedKernels.BaseValids;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.ValueAbjects;

namespace Golabgiri.Domain.Entities.Customers;

public class Customer:BaseEntity
{
    private readonly List<Transaction> _transactions = [];
    
    public string Family { get;private set; } = null!;
    public CustomerType CustomerType { get;private set; }
    public string PhoneNumber { get;private set; } = null!;
    public string? Address { get;private set; }
    public decimal Debit { get;private set; }
    public decimal Credit { get;private set; }

    #region Relations

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    #endregion

    #region Constractors

    private Customer()
    {
        
    }

    public Customer(string name,CustomerType customerType ,string family, string phoneNumber, string? address)
    {
        Guard.AgainstNullOrEmpty(name);
        Guard.AgainstNullOrEmpty(family);
        SetPhoneNumber(phoneNumber);
        Name = name;
        Family = family;
        CustomerType = customerType;
        Address = address;
        Debit = 0;
        Credit = 0;
    }

    #endregion

    #region Functions

    public void Update(string name,string family ,CustomerType customerType, string? address)
    {
        Guard.AgainstNullOrEmpty(name);
        Name=name;
        Guard.AgainstNullOrEmpty(family);
        Family=family;
        Address=address;
        CustomerType=customerType;
    }
    
    public void AddTransaction(TransactionType transactionType, string description)
    {
        var transaction=new Transaction(Id,transactionType,description);
        _transactions.Add(transaction);
    }
    
    private void SetPhoneNumber(string phoneNumber)
    {
        Guard.AgainstNullOrEmpty(phoneNumber);
        if (phoneNumber.Length == 11)
            throw new InValidPhoneNumberException();
        PhoneNumber = phoneNumber;
    }
    public void IncreaseDebit(decimal debit)
    {
        Guard.AgainstNegativeAmount(debit);
        Debit += debit;
    }

    public void DecreaseCredit(decimal credit)
    {
        Guard.AgainstNegativeAmount(credit);
        Credit-= credit;
    }

    #endregion
    
}