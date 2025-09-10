using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public enum ItemType { Novel, Magazine, TextBook }

    public abstract class LibraryItem
    {
        public int Id { get; }
        public string Title { get; }
        public ItemType Type { get; }

        protected LibraryItem(int id, string title, ItemType type)
        {
            Id = id;
            Title = title;
            Type = type;
        }

        public abstract string GetDetails();
    }

    public class Novel : LibraryItem
    {
        public string Author { get; }

        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novel)
        {
            Author = author;
        }

        public override string GetDetails() => $"Novel: {Title} by {Author}";
    }

    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; }

        public Magazine(int id, string title, int issue)
            : base(id, title, ItemType.Magazine)
        {
            IssueNumber = issue;
        }

        public override string GetDetails() => $"Magazine: {Title}, Issue #{IssueNumber}";
    }

    public class TextBook : LibraryItem
    {
        public string Publisher { get; }

        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook)
        {
            Publisher = publisher;
        }

        public override string GetDetails() => $"TextBook: {Title} published by {Publisher}";
    }

    public class Member
    {
        public string Name { get; }
        private readonly List<LibraryItem> borrowedItems = new();

        public Member(string name) => Name = name;

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
                return "You cannot borrow more than 3 items.";
            borrowedItems.Add(item);
            return $"{item.Title} has been added to {Name}'s list of borrowed books.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Remove(item))
                return $"{item.Title} has been successfully returned.";
            return $"{item.Title} was not in the list of borrowed items.";
        }

        public IReadOnlyList<LibraryItem> GetBorrowedItems() => borrowedItems.AsReadOnly();
    }

    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog = new();
        private readonly List<Member> members = new();

        public void AddItem(LibraryItem item) => catalog.Add(item);
        public void RegisterMember(Member member) => members.Add(member);

        public void ShowCatalog()
        {
            Console.WriteLine("\n--- Library Catalog ---");
            catalog.ForEach(i => Console.WriteLine(i.GetDetails()));
        }

        public LibraryItem? FindItemById(int id) => catalog.Find(i => i.Id == id);
        public Member? FindMemberByName(string name) => members.Find(m => m.Name == name);
    }

    internal class Program
    {
        static void Main()
        {
            LibraryManager library = new();

            library.AddItem(new Novel(1, "1984", "George Orwell"));
            library.AddItem(new Magazine(2, "National Geographic", 205));
            library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));

            Member alice = new("Alice");
            Member bob = new("Bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            library.ShowCatalog();

            for (int id = 1; id <= 3; id++)
            {
                var item = library.FindItemById(id);
                if (item != null) Console.WriteLine(alice.BorrowItem(item));
            }

            var novel4 = new Novel(4, "Animal Farm", "George Orwell");
            library.AddItem(novel4);
            Console.WriteLine(alice.BorrowItem(novel4));

            Console.WriteLine("\nAlice currently borrowed:");
            foreach (var bi in alice.GetBorrowedItems())
                Console.WriteLine(bi.GetDetails());
        }
    }
}