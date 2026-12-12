namespace Shared.Mapper
{
    public delegate TOutput Mapper<TInput, TOutput>(TInput input)
        where TInput : class
        where TOutput : class;
}
