public interface IEffect
{
    void Affect(Entity entity);

    void Decorate(Entity entity);

    void CleanUp(Entity entity);

    bool IsValid();
}