namespace TappyPlane
{
    internal class SingleRock
    {
        public double X { get; private set; }
        public double GapTop { get; private set; } = 160;
        public double GapSize { get; private set; } = 60;
        public double Width { get; private set; } = 90;
        public double RockHeight { get; private set; } = 280;
        public bool Scored { get; set; } = false;
        public Image Visual { get; private set; }

        private const double GroundTop = 529;      // same as the ground's position in MainPage
        private const double GroundOverlap = 50;   // how far the bottom rock sinks into the ground

        private int MinGapTop
        {
            get { return (int)(GroundTop + GroundOverlap - GapSize - RockHeight); }
        }

        private int MaxGapTop
        {
            get { return (int)RockHeight; }
        }

        private double speed = 3;
        private bool isTopRock;

        // How fast the rocks are moving (the ground scrolls at the same speed).
        public double Speed
        {
            get { return speed; }
        }
        private Random random = new Random();

        public SingleRock(double x, double speed) {
            X = x;
            this.speed = speed;
            GapTop = random.Next(MinGapTop, MaxGapTop + 1);
            isTopRock = random.Next(0, 2) == 0;
            if (isTopRock) {
                Visual = new Image
                {
                    Source = "rock_down.png",
                    Aspect = Aspect.Fill,
                    WidthRequest = Width,
                    HeightRequest = RockHeight,
                    InputTransparent = true
                };
            }
            else {
                Visual = new Image
                {
                    Source = "rock.png",
                    Aspect = Aspect.Fill,
                    WidthRequest = Width,
                    HeightRequest = RockHeight,
                    InputTransparent = true
                };
            }
        }

        // The top rock hangs down from above the gap (it may start above the board).
        public Rect Bounds
        {
            get
            {
                if (isTopRock) {
                    return new Rect(X, GapTop - RockHeight, Width, RockHeight);
                }
                else {
                    return new Rect(X, GapTop + GapSize, Width, RockHeight);
                }
            }
        }

        // The rocks taper to a point, so the collision rectangles are narrower than the
        // images and are also cut back at the pointed end.
        public Rect HitBox
        {
            get { 
                if (isTopRock) {
                    return new Rect(X + 15, GapTop - RockHeight, Width - 30, RockHeight - 20);
                }
                else {
                    return new Rect(X + 15, GapTop + GapSize, Width - 30, RockHeight - 20);
                }
            }
        }

        // Moves the rocks to the left. Should be called every frame.
        public void Update() {
            X -= speed;
        }

        // Checks if the rocks have completely left the board on the left.
        public bool IsOffScreen() {
            return X + Width < 0;
        }

    }
}
