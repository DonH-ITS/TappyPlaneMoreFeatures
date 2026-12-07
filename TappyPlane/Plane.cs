namespace TappyPlane
{
    public class Plane
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 60;
        public double Height { get; private set; } = 50;
        public double Velocity { get; private set; } = 0;
        public Image Visual { get; private set; }

        private double startY;
        private double gravity = 0.6;
        private double flapStrength = -9;

        public Plane(double x, double y) {
            X = x;
            Y = y;
            startY = y;

            Visual = new Image
            {
                Source = "plane.png",
                WidthRequest = Width,
                HeightRequest = Height,
                ZIndex = 3,
                InputTransparent = true
            };
        }

        // The area the plane covers on the board.
        public Rect Bounds
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        // A slightly smaller rectangle used for collisions, so near misses feel fair.
        public Rect HitBox
        {
            get { return new Rect(X + 10, Y + 10, Width - 20, Height - 20); }
        }

        // Makes the plane jump upwards.
        public void Flap() {
            Velocity = flapStrength;
        }

        // Applies gravity and moves the plane. Should be called every frame.
        public void Update() {
            Velocity += gravity;
            Y += Velocity;

            // Stop the plane leaving through the top of the board
            if (Y < 0) {
                Y = 0;
                Velocity = 0;
            }

            // EXTRA: tilt the nose up when rising and down when falling
            Visual.Rotation = Math.Clamp(Velocity * 4, -25, 60);
        }

        // Puts the plane back at its starting position.
        public void Reset() {
            Y = startY;
            Velocity = 0;
            Visual.Rotation = 0;
        }
    }
}
