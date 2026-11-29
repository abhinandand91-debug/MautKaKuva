namespace MautKaKuva.Simulation
{
    public sealed class CarBallSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            BallState ball = context.Football.Ball;
            ball.TouchCooldown.Tick(deltaTime);

            for (int i = 0; i < context.Cars.Count; i++)
            {
                TouchBall(context, context.Cars[i], ball);
            }
        }

        private void TouchBall(MatchContext context, CarState car, BallState ball)
        {
            bool hit = CarBallPhysics.Resolve(car, ball, context.Football.Data, context.Config.CarRadius, out float speed);

            if (!hit)
            {
                return;
            }

            ball.LastTouchCarId = car.Id;

            if (!ball.TouchCooldown.IsRunning)
            {
                ball.TouchCooldown.Start(0.12f);
                context.Events.RaiseBallHit(car, speed);
            }
        }
    }
}
