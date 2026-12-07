using Plugin.Maui.Audio;

namespace TappyPlane
{
    public partial class MainPage : ContentPage
    {
        private const double BoardWidth = 350;
        private const double GroundTop = 529;

        private Plane plane;
        private RockPair rocks;
        private List<SingleRock> singleRocks;
        private IDispatcherTimer gameTimer;

        private int score = 0;
        private bool isGameRunning = false;
        private bool isGameOver = false;
        private double groundOffset = 0;  
        private double backgroundOffset = 0;

        private IAudioPlayer flapSound;
        private IAudioPlayer scoreSound;
        private IAudioPlayer hitSound;
        private int highScore = 0;
        private bool isSoundOn = true;
        private bool isRocksOn = true;
        private Random random = new Random();
        private int lastRockSpawnFrame = 0;

        public MainPage() {
            InitializeComponent();

            // Create the plane and rocks and put them on the board
            plane = new Plane(65, 250);
            rocks = new RockPair(BoardWidth);
            singleRocks = new List<SingleRock>();
            GameArea.Children.Add(rocks.TopVisual);
            GameArea.Children.Add(rocks.BottomVisual);
            GameArea.Children.Add(plane.Visual);
            UpdatePlaneVisual();
            UpdateRockVisuals();

            // Game loop timer (50 frames per second)
            gameTimer = Dispatcher.CreateTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameTimer_Tick;
            highScore = Preferences.Get("HighScore", 0);
            HighScoreLabel.Text = $"High Score: {highScore}";
            isSoundOn = Preferences.Get("IsSoundOn", true);
            SoundSwitch.IsChecked = isSoundOn;
            isRocksOn = Preferences.Get("IsRocksOn", true);
            RockSwitch.IsChecked = isRocksOn;
        }

        private void GameTimer_Tick(object sender, EventArgs e) {
            plane.Update();
            if(isRocksOn) {
                rocks.Update();
                if (rocks.IsOffScreen()) {
                    rocks.Reset(BoardWidth);
                }
                if (!rocks.Scored && rocks.X + rocks.Width < plane.X) {
                    rocks.Scored = true;
                    score++;
                    ScoreLabel.Text = $"Score: {score}";
                    PlaySound(scoreSound);

                    if (score % 5 == 0) {
                        rocks.SpeedUp();
                    }
                }
            }
            else {
                if(singleRocks.Count < 9 && random.NextDouble() < 0.02 && lastRockSpawnFrame > 10) {
                    var newRock = new SingleRock(BoardWidth, rocks.Speed);
                    singleRocks.Add(newRock);
                    GameArea.Children.Add(newRock.Visual);
                    lastRockSpawnFrame = 0;
                }
                lastRockSpawnFrame++;
                List<SingleRock> rocksToRemove = new List<SingleRock>();
                foreach (var rock in singleRocks) {
                    rock.Update();
                    if (rock.IsOffScreen()) {
                        rocksToRemove.Add(rock);
                    }
                    if (!rock.Scored && rock.X + rock.Width < plane.X) {
                        rock.Scored = true;
                        score++;
                        ScoreLabel.Text = $"Score: {score}";
                        PlaySound(scoreSound);
                        if (score % 5 == 0) {
                            rocks.SpeedUp();
                        }
                    }
                }
                foreach (var rock in rocksToRemove) {
                    GameArea.Children.Remove(rock.Visual);
                    singleRocks.Remove(rock);
                }
            }

            groundOffset -= rocks.Speed;
            if (groundOffset <= -BoardWidth) {
                groundOffset += BoardWidth;
            }
            Ground1.TranslationX = groundOffset;
            Ground2.TranslationX = groundOffset;
            backgroundOffset -= rocks.Speed / 2;
            if(backgroundOffset <= -BoardWidth) {
                backgroundOffset += BoardWidth;
            }
            BackGround1.TranslationX = backgroundOffset;
            BackGround2.TranslationX = backgroundOffset + BoardWidth-1;

           

            UpdatePlaneVisual();
            UpdateRockVisuals();

            // Check for collisions with the rocks and the ground
            bool hitRock;
            if(isRocksOn) {
                hitRock = plane.HitBox.IntersectsWith(rocks.TopHitBox)
                    || plane.HitBox.IntersectsWith(rocks.BottomHitBox);
            }
            else {
                hitRock = false;
                foreach (var rock in singleRocks) {
                    if (plane.HitBox.IntersectsWith(rock.HitBox)) {
                        hitRock = true;
                        break;
                    }
                }
            }
            bool hitGround = plane.Y + plane.Height - 8 >= GroundTop;

            if (hitRock || hitGround) {
                GameOver();
            }
        }

        private void GameArea_Tapped(object sender, TappedEventArgs e) {
            if (!isGameRunning) {
                StartGame();
            }
            else if(!isGameOver) {
                PlaySound(flapSound);
                plane.Flap();                
            }
        }

        private void StartGame() {
            RestartGame();
            RockSwitch.IsEnabled = false;
            isGameRunning = true;
            isGameOver = false;
            MessageLabel.IsVisible = false;
            plane.Flap();
            PlaySound(flapSound);
            gameTimer?.Start();
        }

        private async Task GameOver() {
            
            isGameOver = true;
            RockSwitch.IsEnabled = true;
            gameTimer.Stop();
            PlaySound(hitSound);

            if (score > highScore) {
                highScore = score;
                Preferences.Set("HighScore", highScore);
                HighScoreLabel.Text = $"High Score: {highScore}";
            }

            MessageLabel.Text = $"Game over!\nScore: {score}   Best: {highScore}\nTap to play again";
            MessageLabel.IsVisible = true;
            await Task.Delay(1000);  // wait a second before allowing restart
            isGameRunning = false;
        }

        private void RestartGame() {
            score = 0;
            ScoreLabel.Text = "Score: 0";
            isGameRunning = false;
            isGameOver = false;
            lastRockSpawnFrame = 30;

            plane.Reset();
            rocks.Reset(BoardWidth);
            rocks.ResetSpeed();

            groundOffset = 0;
            Ground1.TranslationX = 0;
            Ground2.TranslationX = 0;
            for(int i=singleRocks.Count - 1; i >= 0; i--) {
                GameArea.Children.Remove(singleRocks[i].Visual);
                singleRocks.RemoveAt(i);
            }
            UpdatePlaneVisual();
            UpdateRockVisuals(true);
        }

        // Moves the plane's image to where the plane is.
        private void UpdatePlaneVisual() {
            AbsoluteLayout.SetLayoutBounds(plane.Visual, plane.Bounds);
        }

        // Moves the rock images to where the rocks are.
        private void UpdateRockVisuals(bool both=false) {
            if(isRocksOn || both) {
                AbsoluteLayout.SetLayoutBounds(rocks.TopVisual, rocks.TopBounds);
                AbsoluteLayout.SetLayoutBounds(rocks.BottomVisual, rocks.BottomBounds);
            }
            else {
                foreach (var rock in singleRocks) {
                    AbsoluteLayout.SetLayoutBounds(rock.Visual, rock.Bounds);
                }
            }
        }

        protected override async void OnAppearing() {
            base.OnAppearing();
            await Task.Delay(50);
            if (flapSound == null) {
                flapSound = await LoadSound("flap.mp3");
                scoreSound = await LoadSound("score.mp3");
                hitSound = await LoadSound("hit.mp3");
            }
        }

        private async Task<IAudioPlayer> LoadSound(string fileName) {
            return AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync(fileName));
        }

        private void PlaySound(IAudioPlayer sound) {
            if (isSoundOn) {
                sound?.Play();
            }
        }

        protected override void OnDisappearing() {
            base.OnDisappearing();
            gameTimer?.Stop();

            flapSound?.Dispose();
            scoreSound?.Dispose();
            hitSound?.Dispose();
            flapSound = null;
            scoreSound = null;
            hitSound = null;
        }

        private void SoundSwitch_Toggled(object sender, CheckedChangedEventArgs e) {
            isSoundOn = e.Value;
            Preferences.Set("IsSoundOn", isSoundOn);
            if (!isSoundOn) {
                flapSound?.Stop();
                scoreSound?.Stop();
                hitSound?.Stop();
            }
        }


        private void RockCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e) {
            isRocksOn = e.Value;
            Preferences.Set("IsRocksOn", isRocksOn);
        }
    }
}
