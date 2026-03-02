namespace GraphicsViewTapGestureRecognizer;



#region CircularGraphicsView Class

/// <summary>
/// Class representing a circular symbol
/// </summary>
/// 
/// <remarks>
/// The symbol is dynamically drawn via the <see cref="IDrawable"/> interface and is intended to be
/// added to a <see cref="GraphicsView"/> control.
/// </remarks>
public partial class CircularGraphicsView : IDrawable
{
	#region IDrawable Implementation

	/// <summary>
	/// Draws the symbol.
	/// </summary>
	/// 
	/// <remarks>
	/// The drawing process is designed so that the symbol will scale appropriately
	/// if the canvas dimensions change.
	/// </remarks>
	/// 
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="rectangle">The dimensions of the canvas.</param>
	public void Draw(ICanvas canvas, RectF rectangle)
	{
		if(rectangle.Width <= 0 || rectangle.Height <= 0)
		{
			// #TODO The rectangle occasionally has zero dimensions, possibly only on Windows
			// (the width and height are set correctly in the Create method).
			return;
		}

		float size = Math.Min(rectangle.Width, rectangle.Height);
		float radius = size / 2;
		PointF centre = new(radius, radius);

		// Draw a filled circle
		canvas.FillColor = Colors.Purple;
		canvas.FillCircle(centre, radius);
	}

	#endregion
}

#endregion
