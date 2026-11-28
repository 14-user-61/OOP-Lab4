using System;
using System.Text;

namespace Task_4_2
{
    struct Comment
    {
        public string AuthorNickname;
        public string Text;
        public DateTime CreatedAt;

        public Comment(string authorNickname, string text)
        {
            AuthorNickname = authorNickname;
            Text = text;
            CreatedAt = DateTime.Now;
        }
    }

    class Post
    {
        public DateTime CreatedAt { get; }
        public string Text { get; }
        public int LikesCount { get; private set; }
        private Comment[] comments = new Comment[0];

        public Post(string text, DateTime? date = null)
        {
            Text = text;
            CreatedAt = date ?? DateTime.Now;
            LikesCount = 0;
        }

        public void AddLike() => LikesCount++;

        public void AddComment(string authorNickname, string text)
        {
            Array.Resize(ref comments, comments.Length + 1);
            comments[comments.Length - 1] = new Comment(authorNickname, text);
        }

        public void Print(int number)
        {
            Console.WriteLine($"  Пост #{number} ({CreatedAt:dd.MM.yyyy HH:mm}) \"{Text}\"  Лайків: {LikesCount}");
            foreach (Comment c in comments)
            {
                Console.WriteLine($"     - {c.AuthorNickname} ({c.CreatedAt:HH:mm}) {c.Text}");
            }
        }
    }

    class User
    {
        public string Name { get; }
        public string Email { get; }
        public string Nickname { get; }
        private Post[] posts = new Post[0];

        public User(string name, string email, string nickname)
        {
            Name = name;
            Email = email;
            Nickname = nickname;
        }

        public void CreatePost(string text, DateTime? date = null)
        {
            Array.Resize(ref posts, posts.Length + 1);
            posts[posts.Length - 1] = new Post(text, date);
        }

        public void DeletePost(int index)
        {
            if (index < 0 || index >= posts.Length) return;

            Post[] updated = new Post[posts.Length - 1];
            for (int i = 0, j = 0; i < posts.Length; i++)
            {
                if (i != index) updated[j++] = posts[i];
            }
            posts = updated;
        }

        public void ShowLastFivePostsOf(User other)
        {
            Console.WriteLine($"\n  Останні 5 постів {other.Name} ({other.Nickname}) ");
            int start = Math.Max(0, other.posts.Length - 5);
            for (int i = start; i < other.posts.Length; i++)
            {
                other.posts[i].Print(i + 1);
            }
        }

        public void LikePost(User other, int postIndex)
        {
            if (other != this && postIndex >= 0 && postIndex < other.posts.Length)
                other.posts[postIndex].AddLike();
        }

        public void CommentPost(User other, int postIndex, string text)
        {
            if (other != this && postIndex >= 0 && postIndex < other.posts.Length)
                other.posts[postIndex].AddComment(Nickname, text);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            User alex = new User("Олександр", "alex@gmail.com", "@alex_dev");
            User maria = new User("Марія", "maria@ukr.net", "@masha_design");

            for (int i = 1; i <= 6; i++)
            {
                maria.CreatePost($"Дизайн-пост №{i}", DateTime.Now.AddHours(-6 + i));
            }

            alex.LikePost(maria, 5);
            alex.LikePost(maria, 3);
            alex.LikePost(maria, 1);
            alex.CommentPost(maria, 5, "Коментарій");
            alex.CommentPost(maria, 3, "Коментарій");

            alex.ShowLastFivePostsOf(maria);

            maria.DeletePost(1);
            maria.DeletePost(3);
            maria.DeletePost(2);
            Console.WriteLine("\n (Після видалення Марією поста #2)");
            alex.ShowLastFivePostsOf(maria);

            Console.ReadKey();
        }
    }
}
