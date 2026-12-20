using Cyvatar.src.GameScenes;


namespace Cyvatar.src.Utils
{
    public class Timer
    {
        public bool HasEnded { get => ElapsedTime >= WaitingTime; }
        public float WaitingTime { get; private set; }
        public float ElapsedTime { get; private set; }

        /// <summary>
        /// Value representing the percentage of time elapsed relative to the total Waiting time.
        /// 1: Timer has reached the end; 0 no time has passed since the start of the timer.
        /// The Percentage can reach more than 100% if the Timer is not Reset.
        /// </summary>
        public float CompletionPercentage { get => ElapsedTime / WaitingTime; }

        public Timer(float waitingTime)
        {
            WaitingTime = waitingTime;
        }

        /// <summary>
        /// Resets the Timer.
        /// </summary>
        public void Reset() { ElapsedTime = 0; }

        /// <summary>
        /// Resets the Timer and sets the waiting time to another value.
        /// </summary>
        /// <param name="newWainigTime"></param>
        public void Reset(float newWainigTime) 
        { 
            ElapsedTime = 0;
            WaitingTime = newWainigTime;
        }

        /// <summary>
        /// The Elapsed Time is increased by a unit of time (dt).
        /// </summary>
        public void Update() { ElapsedTime += GameScene.dt; }
    }
}