using GuessTheNumber;

namespace TestProject1
{
    [TestFixture]
    public class Tests
    {
        [Test]
        public void MakeGuess_ShouldReturnTooLow_WhenGuessIsLessThanSecretNumber()
        {
            var game = new GuessingGame(1, 100);
            game.SecretNumber = 50;

            var result = game.MakeGuess(25);

            Assert.That(result, Is.EqualTo(GuessResult.TooLow));
        }

        [Test]
        public void MakeGuess_ShouldReturnTooHigh_WhenGuessIsMoreThanSecretNumber()
        {
            var game = new GuessingGame(1, 100);
            game.SecretNumber = 50;

            var result = game.MakeGuess(266);

            Assert.That(result, Is.EqualTo(GuessResult.TooHigh));
        }

        [Test]
        public void MakeGuess_ShouldReturnCorrect_WhenGuessIsEqualSecretNumber()
        {
            var game = new GuessingGame(1, 100);
            game.SecretNumber = 50;

            var result = game.MakeGuess(50);

            Assert.That(result, Is.EqualTo(GuessResult.Correct));
        }
    }
}