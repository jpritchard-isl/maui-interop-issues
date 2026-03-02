using DemoIssueApp.Interfaces;

namespace DemoIssueApp;

public class MapForMaui : View
{
    #region MapRenderer Bindable Property
    public static readonly BindableProperty MapRendererProperty = BindableProperty.Create(
        propertyName: "MapRenderer",
        returnType: typeof(IMapRenderer),
        declaringType: typeof(MapForMaui),
        //defaultValue: new RoadPosition() {  }, //  initialise if required
        defaultBindingMode: BindingMode.TwoWay // i.e. 
        );
    public IMapRenderer MapRenderer
    {
        get { return (IMapRenderer)GetValue(MapRendererProperty); }
        set { SetValue(MapRendererProperty, value); }
    }
    #endregion


    public static readonly BindableProperty TestIntProperty = BindableProperty.Create(
        propertyName: nameof(TestInt),
        returnType: typeof(int),
        declaringType: typeof(MapForMaui),
        defaultValue: -1,
        defaultBindingMode: BindingMode.TwoWay // 
        );

    public int TestInt
    {
        get { return (int)GetValue(TestIntProperty); }
        set { SetValue(TestIntProperty, value); }
    }


}
