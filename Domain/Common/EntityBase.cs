using System.ComponentModel.DataAnnotations;
namespace Domain;

/// <summary>
/// Provides a base class for all entities with a unique identifier and equality logic.
/// </summary>

public abstract class EntityBase : IEquatable<EntityBase>
{
    /// <summary>
    /// Gets the unique identifier for the entity.
    /// </summary>
    [Key]
    public Guid Id { get; protected set; }

	/// <summary>
	/// Initializes a new instance of the <see cref="EntityBase"/> class with a new unique identifier.
	/// </summary>
	protected EntityBase() => Id = Guid.NewGuid();

	/// <summary>
	/// Initializes a new instance of the <see cref="EntityBase"/> class with the specified identifier.
	/// </summary>
	/// <param name="id">The unique identifier to assign to the entity.</param>
	protected EntityBase(Guid id)
    {
        Id = id;
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
            return false;

        return obj is EntityBase entity && entity.Id == Id;
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        return Id.GetHashCode() * 41;
    }

    /// <summary>
    /// Determines whether the specified <see cref="EntityBase"/> is equal to the current entity.
    /// </summary>
    /// <param name="other">The entity to compare with the current entity.</param>
    /// <returns><c>true</c> if the specified entity is equal to the current entity; otherwise, <c>false</c>.</returns>
    public bool Equals(EntityBase? other)
    {
        return other is not null && other.GetType() == GetType() && other.Id == Id;
    }

    /// <summary>
    /// Determines whether two entities are equal.
    /// </summary>
    /// <param name="left">The first entity to compare.</param>
    /// <param name="right">The second entity to compare.</param>
    /// <returns><c>true</c> if the entities are equal; otherwise, <c>false</c>.</returns>
    public static bool operator ==(EntityBase? left, EntityBase? right)
    {
        return left is null ? right is null : left.Equals(right);
    }

    /// <summary>
    /// Determines whether two entities are not equal.
    /// </summary>
    /// <param name="left">The first entity to compare.</param>
    /// <param name="right">The second entity to compare.</param>
    /// <returns><c>true</c> if the entities are not equal; otherwise, <c>false</c>.</returns>
    public static bool operator !=(EntityBase? left, EntityBase? right)
    {
        return !(left == right);
    }
}
