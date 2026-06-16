namespace NumberOflikes
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             When you post a message on Facebook, depending on the number of people who like your post, Facebook displays different information.

            If no one likes your post, it doesn't display anything.
            If only one person likes your post, it displays: [Friend's Name] likes your post.
            If two people like your post, it displays: [Friend 1] and [Friend 2] like your post.
            If more than two people like your post, it displays: [Friend 1],
            [Friend 2] and [Number of Other People] others like your post.

             Write a program and continuously ask the user to enter different names,
            until the user presses Enter (without supplying a name).
            Depending on the number of names provided, display a message based on the above pattern.


             */

            Console.WriteLine("Enter the number of people who likes your post:");
            if (int.TryParse(Console.ReadLine(), out int likesCount) && likesCount >= 0) 

            {
                List<string> friendsName = new List<string>();

                for (int i = 1; i < likesCount; i++)
                {
                    Console.WriteLine($"Enter the name of friend: {i} ");
                    friendsName.Add(Console.ReadLine()!);
                }
                if (likesCount == 0)
                {
                    Console.WriteLine($"No one liked your post");
                }
                else if (likesCount == 1)
                {
                    Console.WriteLine($"{friendsName[0]} likes your post:");
                }
                else if (likesCount == 2)
                {
                    Console.WriteLine($"{friendsName[0]} and {friendsName[1]} likes your post");
                }
                else
                {   
                    int otherCount = likesCount - 2;
                    Console.WriteLine($"{friendsName[0]}, {friendsName[1]} and {otherCount} others likes your post");
                }

          
            }
            else
            {
                Console.WriteLine(" please enter a valid non-negative integer for the numbers of likes");
            }

            Console.ReadLine();
        }
    }
}
