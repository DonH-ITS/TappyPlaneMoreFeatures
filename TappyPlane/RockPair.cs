namespace TappyPlane
{
    public class RockPair
    {
        public double X { get; private set; }
        public double GapTop { get; private set; } = 160;   // Y where the gap between the rocks starts
        public double GapSize { get; private set; } = 210;
        public double Width { get; private set; } = 90;
        public double RockHeight { get; private set; } = 280;
        public bool Scored { get; set; } = false;
        public Image TopVisual { get; private set; }
        public Image BottomVisual { get; private set; }

        // The rocks must always reach the ceiling at the top and sink into the ground at
        // the bottom, so GapTop can't be just anywhere:
        //   top rock reaches the ceiling:    GapTop <= RockHeight
        //   bottom rock sinks into the ground by GroundOverlap pixels:
        //                                    GapTop + GapSize + RockHeight >= GroundTop + GroundOverlap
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
        private double startSpeed = 3;

        // How fast the rocks are moving (the ground scrolls at the same speed).
        public double Speed
        {
            get { return speed; }
        }
        private Random random = new Random();

        public RockPair(double x) {
            X = x;

            TopVisual = new Image
            {
                Source = "rock_down.png",
                Aspect = Aspect.Fill,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };
            BottomVisual = new Image
            {
                Source = "rock.png",
                Aspect = Aspect.Fill,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };
        }

        // The top rock hangs down from above the gap (it may start above the board).
        public Rect TopBounds
        {
            get { return new Rect(X, GapTop - RockHeight, Width, RockHeight); }
        }

        // The bottom rock starts where the gap ends.
        public Rect BottomBounds
        {
            get { return new Rect(X, GapTop + GapSize, Width, RockHeight); }
        }

        // The rocks taper to a point, so the collision rectangles are narrower than the
        // images and are also cut back at the pointed end.
        public Rect TopHitBox
        {
            get { return new Rect(X + 15, GapTop - RockHeight, Width - 30, RockHeight - 20); }
        }

        public Rect BottomHitBox
        {
            get { return new Rect(X + 15, GapTop + GapSize + 20, Width - 30, RockHeight - 20); }
        }

        // Moves the rocks to the left. Should be called every frame.
        public void Update() {
            X -= speed;
        }

        // Moves the rocks back to the right hand side at position x, picks a new
        // random height for the gap, and marks them as not yet scored.
        public void Reset(double x) {
            X = x;
            GapTop = random.Next(MinGapTop, MaxGapTop + 1);
            Scored = false;
        }

        // Checks if the rocks have completely left the board on the left.
        public bool IsOffScreen() {
            return X + Width < 0;
        }

        // EXTRA: makes the rocks move faster (up to a maximum speed).
        public void SpeedUp() {
            speed = Math.Min(speed + 0.9, 9);
        }

        public void ResetSpeed() {
            speed = startSpeed;
        }
    }
}
