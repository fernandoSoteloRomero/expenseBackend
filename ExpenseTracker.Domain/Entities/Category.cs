namespace ExpenseTracker.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private Category() { }

    public Category(string userId, string name, string? description = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
        Description = description;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}