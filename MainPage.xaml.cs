namespace GraphicsViewTapGestureRecognizer;



public partial class MainPage : ContentPage
{
	#region Public Properties

	public CircularGraphicsView CircularGraphicsView {get; init;}

	#endregion



	#region Construction

	public MainPage()
	{
		InitializeComponent();

		CircularGraphicsView = new();

		BindingContext = this;
	}

	#endregion



	#region UI Event Handlers

	private async void CircularGraphicsView_Tapped(object? sender, TappedEventArgs e)
	{
		System.Diagnostics.Debug.WriteLine("^^^^ CircularGraphicsView tapped!");

		if(sender is GraphicsView graphicsView)
		{
			if(graphicsView.Drawable is CircularGraphicsView circularGraphicsView)
			{
				await DisplayAlertAsync("GraphicsViewTapGestureRecognizer", "CircularGraphicsView tapped!", "OK");
			}
		}
	}

	#endregion
}
