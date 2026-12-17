class Originator
    {
        public string Content { get; set; }

        public Memento CreateState()
        {
            return new Memento(Content);
        }

        public void Restore(Memento state)
        {
            Content = state.Content;
        }

        public string GetContent()
        {
            return Content;
        }
    }

public class Memento
    {
        public readonly string Content;

        public Memento(string content)
        {
            Content = content;
        }


    }

class Caretaker
    {
        private List<Memento> mementoes = new List<Memento>();

        public void Push(Memento state)
        {
            mementoes.Add(state);
        }

        public Memento Pop()
        {
            var lastIndex = mementoes.Count - 1;
            var lastState = mementoes[lastIndex];
            mementoes.Remove(lastState);
            return lastState;
        }
    }

class Program
    {
        static void Main(string[] args)
        {
            var editor = new Originator();
            var history = new Caretaker();

            editor.Content = "a";
            history.Push(editor.CreateState());

            editor.Content = "b";
            history.Push(editor.CreateState());

            editor.Content = "c";
            editor.Restore(history.Pop());

            Console.WriteLine(editor.Content);
        }
    }
