namespace JokesWebApplication.Models
{
    public class Joke
    {
        public int Id { get; set; }

        public String JokeQuestion { get; set; }

        public String JokeAnswer { get; set; }

        //constructors by typing actor double tabs(ctor) and then press tab twice

        public Joke()
        {
            Id = 0;
            JokeQuestion = "";
            JokeAnswer = "";
        }
    }
}
