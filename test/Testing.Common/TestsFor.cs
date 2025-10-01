namespace Testing.Common;

public abstract class TestsFor<TTarget>
    where TTarget : class
{
    protected TestsFor()
    {
        Fixture = new Fixture();

        Fixture.Customize(new AutoNSubstituteCustomization
        {
            ConfigureMembers = true
        });
    }

    protected Fixture Fixture { get; }

    protected TTarget Target
    {
        get
        {
            foreach (var parameterInfo in typeof(TTarget).GetConstructors().First().GetParameters())
            {
                GetType().BaseType?
                    .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                    .First(methodInfo => methodInfo.Name == nameof(Arrange))
                    .MakeGenericMethod(parameterInfo.ParameterType)
                    .Invoke(this, null);
            }

            return Fixture.Freeze<TTarget>();
        }
    }

    protected T Arrange<T>()
        where T : class =>
        Fixture.Freeze<T>();

    protected T Arrange<T>(T dependency)
        where T : class
    {
        Fixture.Inject(dependency);
        return dependency;
    }

    protected T Arrange<T>(Func<ICustomizationComposer<T>, IPostprocessComposer<T>> action)
        where T : class
    {
        var customizationComposer = Fixture.Build<T>();
        var dependency = action(customizationComposer).Create();
        return Arrange(dependency);
    }

    protected T Assert<T>()
        where T : class =>
        Fixture.Freeze<T>();
}