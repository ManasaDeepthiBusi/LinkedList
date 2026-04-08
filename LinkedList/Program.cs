using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Node
{
    public int data;
    public Node next;

    // Constructor to initialize the node

    public Node(int x)
    {
        data = x;
        next = null;
    }
}

class Program
{

    //Reverse a linked list
    //https://www.geeksforgeeks.org/problems/reverse-a-linked-list/1
    //Algorithm Summary: The "Sliding Window" Reversal
    //The algorithm uses a single pass approach, O(n) time with Space Complexity: O(1) (constant extra space O(1))
    //This algorithm works by traversing the list once and "flipping" the direction of each node's pointer.
    //Isolation: It uses a next pointer to "save" the rest of the list.
    //Reversal: It points the current node back to the prev(previous) node.
    //Shift: It moves the prev and curr markers one step forward to repeat the process until the end of the list is reached.
    static Node reverseList(Node head)
    {
        ////*** Method 1: Brute Force: Using  a Stack/Queue; Time Complexity: O(n); Space Complexity: O(n)

        //if (head == null) return null;

        //Stack<Node> stack = new Stack<Node>();
        //Node curr = head;

        //// Phase 1: Push all nodes onto the stack
        //while (curr != null)
        //{
        //    stack.Push(curr);
        //    curr = curr.next;
        //}

        //// Phase 2: The first node popped is the new head
        //Node newHead = stack.Pop();
        //Node temp = newHead;

        //// Phase 3: Pop the rest and link them
        //while (stack.Count > 0)
        //{
        //    temp.next = stack.Pop();
        //    temp = temp.next;
        //}

        //// Phase 4: Set the new tail's next to null
        //temp.next = null;

        //return newHead;

        ////*** Method 2: Efficient: The "Sliding Window" Reversal

        // Initialize 'prev' as null because the new tail must point to nothing

        Node curr = head;
        Node prev = null;
        Node next = null;

        // Iterate through the list until we fall off the end (curr becomes null)

        while (curr != null)
        {
            // 1. Bookmark or preserve the next node so we don't lose the rest of the list

            next = curr.next;

            // 2. Reverse the current node's pointer to point backwards
            curr.next = prev;

            // 3. Move 'prev' forward to the current node
            prev = curr;

            // 4. Move 'curr' forward to the bookmarked 'next' node
            curr = next;
        }

        // After the loop, 'prev' is sitting on the new head of the list
        head = prev;

        return head;

    }

    //Remove Duplicates from a Sorted Linked List
    //https://www.geeksforgeeks.org/problems/remove-duplicate-element-from-sorted-linked-list/1
    //Given a singly linked list. The task is to remove duplicates (nodes with duplicate values) from the given list (if it exists).
    //Note: Try not to use extra space.The nodes are arranged in a sorted way.
    //Algorithm Summary: The "Skip and Connect"
    //Compare: It looks at the current node's data and the next node's data.
    //Delete(Skip): If the data values are identical, it "deletes" the duplicate by pointing the current node's next pointer to the node after the duplicate (curr.next.next).
    //Advance: If the values are different, it simply moves the curr pointer forward to the next node.
    //Efficiency: It finishes in a single pass, O(n) time and uses no extra memory, O(1) space.

    static Node removeDuplicates(Node head)
    {
        // If the list is empty, there's nothing to do

        if (head == null) return null;

        // Use 'curr' as a moving cursor to traverse the list
        Node curr = head;

        // Continue as long as we have a current node and a next node to compare it to

        while (curr != null && curr.next != null)
        {
            // If the current node has the same value as the next one...

            if (curr.data == curr.next.data)
            {
                // ...skip the next node by linking directly to the one after it.
                // This effectively "unhooks" the duplicate from the train.

                curr.next = curr.next.next;

                // Note: We DON'T move 'curr' forward yet because the new 
                // curr.next might ALSO be a duplicate!
            }

            else
            {
                // If values are different, it's safe to move to the next car

                curr = curr.next;
            }
        }

        // Return the original head (the start of the now-unique train)
        return head;

    }

    //Palindrome Linked List
    //You are given the head of a singly linked list of positive integers. You have to check if the given linked list is palindrome or not.

    //public bool isPalindrome(Node head)
    //{
    //    // code here

    //}

    //Add Number Linked Lists
    //You are given the head of two singly linked lists head1 and head2 representing two non-negative integers.
    //You have to return the head of the linked list representing the sum of these two numbers.
    //https://www.geeksforgeeks.org/problems/add-two-numbers-represented-by-linked-lists/1
    //Note: There can be leading zeros in the input lists, but there should not be any leading zeros in the output list.

    static Node removeLeadingZeroes(Node head)
    {
        //keep moving head until you encounter an actual number and keep skipping leading zeroes

        while (head != null && head.data == 0)
        {
            head = head.next;
        }

        return head;
    }

    static int findLen(Node head)
    {
        int count = 0;

        Node curr = head;

        //In this case; we could have moved head also instead creating curr because you are changing the local copy of head
        //But Readability: when someone sees curr, they immediately know, "This is a pointer that is going to move." When they see head, they think, "This is the anchor of my list." 
        //Also, Safety: If you accidentally move head in a larger function where you actually needed the original head later on, you've just "lost" the start of your list.
        //By always using a curr or temp variable, you build a habit that prevents you from accidentally losing your data.

        while (curr != null)
        {
            count++;
            curr = curr.next;
        }

        return count;
    }

    // Reverses the list so we can add from least significant digit (ones place)
    static Node reverse(Node head)
    {
        Node prev = null, next = null;

        Node curr = head;

        while (curr != null)
        {
            next = curr.next;

            curr.next = prev;

            prev = curr;
            curr = next;
        }

        head = prev; // prev is the new head

        return head;
    }

    // In-place addition: adds h2 into h1. h1 MUST be the longer list.
    static Node add(Node h1, Node h2)
    {
        //Think of c1 and c2 as your fingers pointing at the specific "columns" of the addition problem.

        Node c1 = h1; Node c2 = h2;

        int sum = 0; int carry = 0;

        while (c1 != null)
        {
            // Calculate sum of digits + carry from previous column
            // Using ternary to handle cases where c2 is shorter than c1
            sum = c1.data + ((c2 != null) ? c2.data : 0) + carry;

            // Update current node with the digit and calculate new carry

            c1.data = sum % 10;
            carry = sum / 10;

            // Edge Case: If we are at the last node of the long list but still have a carry

            if (c1.next == null && carry != 0)
            {
                c1.next = new Node(carry); // Create a new node for the final carry
                carry = 0; // Carry is now handled
                c1 = c1.next;              // we move C1 to the newly created node, we need this extra move since we added a new node
            }

            c1 = c1.next;

            if (c2 != null) c2 = c2.next;
        }

        return h1;
    }
    static Node addTwoLists(Node head1, Node head2)
    {


        // 1. Clean inputs by stripping leading zeros

        head1 = removeLeadingZeroes(head1);
        head2 = removeLeadingZeroes(head2);

        // 2. Handle cases where one or both numbers are zero/null

        if (head1 == null && head2 == null) return new Node(0); // If both were 000
        if (head1 == null) return head2;
        if (head2 == null) return head1;

        // 3. Find lengths to determine which list is longer

        int n = findLen(head1);
        int m = findLen(head2);

        // 4. Reverse both lists to align the ones, tens, and hundreds places

        head1 = reverse(head1);
        head2 = reverse(head2);

        Node ans = null;

        // 5. Always add the shorter list INTO the longer list (optimizes memory)
        if (n >= m)
        {
            ans = add(head1, head2);
        }

        else
        {
            ans = add(head2, head1);
        }

        // 6. Reverse the result back to the original big-endian format

        ans = reverse(ans);

        return ans;
    }

    //Detect Loop in linked list: Floyd’s Cycle-Finding Algorithm!  
    //https://www.geeksforgeeks.org/problems/detect-loop-in-linked-list/1
    //You are given the head of a singly linked list. You have to determine whether the given linked list contains a loop or not.
    //A loop exists in a linked list if the next pointer of the last node points to any other node in the list (including itself), rather than being null.
    //Note: Internally, pos(1 based index) is used to denote the position of the node that tail's next pointer is connected to.
    //If pos = 0, it means the last node points to null. Note that pos is not passed as a parameter.
    static bool detectLoop(Node head)
    {
        //***Method 1: Brute Force: Store all the addresses in a HashTable and if while traversing through LL, if we find any, that is existing, loop exists.

        //***Method 2: Use fast and slow pointers, move fast 2 steps and slow 1 step.
        //If they are equal at some point, loop exists

        Node fast = head; Node slow = head;

        while (fast != null && fast.next != null)
        {
            fast = fast.next.next;
            slow = slow.next;

            if (fast == slow)
            {
                break;  //we can also return true here
            }
        }

        //This condition is written to handle single node scenarios
        //Below condition is needed for "loop does not exist" condition
        //This is also needed for single node LL's scenario, when there is no loop

        if (fast == null || fast.next == null)
            return false;

        return true;

    }

    //Remove loop in Linked List
    //https://www.geeksforgeeks.org/problems/remove-loop-in-linked-list/1
    //go through: Floyd's Cycle-Finding Proof
    //Given the head of a singly linked list, the task is to remove a cycle if present. A cycle exists when a node's next pointer points back to a previous node, forming a loop. Internally, a variable pos denotes the index of the node where the cycle starts, but it is not passed as a parameter.
    //The terminal will print true if a cycle is removed otherwise, it will print false.

    //Algorithm Summary:
    //Detection: Use a slow pointer(1 step) and a fast pointer(2 steps). if they meet, a loop exists.
    //Validation: If the fast pointer reaches the end of the list (null), there is no loop, so we exit.
    //Finding the Entry Point: Reset the slow pointer to the head.Move both slow and fast one step at a time. The node where they meet again is the start of the loop.
    //Breaking the Loop: Traverse the loop one last time using the fast pointer until you find the node whose .next is the entry point (where slow pointer is at the start of the loop).
    //Set that node's .next to null.

    static void removeLoop(Node head)
    {
        // Phase 1: Detect the loop

        Node slow = head; Node fast = head;

        while (fast != null && fast.next != null)
        {
            fast = fast.next.next; //// Moves 2 steps
            slow = slow.next; // Moves 1 step

            if (fast == slow) // Pointers met! Loop detected
            {
                break; //we can also return true here
            }
        }

        // Phase 2: Check if we actually found a loop or just hit the end of the list

        if (fast == null || fast.next == null)
        {
            return; // No loop to remove
        }

        // Phase 3: Find the starting node of the loop
        // Reset slow to head; keep fast at the meeting point

        slow = head;

        // Move both 1 step at a time; they will meet at the loop start

        while (slow != fast)
        {
            slow = slow.next;
            fast = fast.next;
        }

        // Now both slow and fast are at the 'Entry Point' of the loop.

        // Phase 4: Find the last node in the loop and break the connection
        // We move 'fast' until its next pointer points back to the entry point

        while (fast.next != slow)
        {
            fast = fast.next;
        }

        // Break the loop by pointing the tail's next to null
        fast.next = null;

    }

    //Merge two sorted linked lists
    //Given the head of two sorted linked lists consisting of nodes respectively. Merge both lists and return the head of the sorted merged list.

    static Node sortedMerge(Node head1, Node head2)
    {

        Node c1 = head1;
        Node c2 = head2;

        Node dummy = new Node(-1);

        Node tail = dummy;

        while (c1 != null && c2 != null)
        {
            if (c1.data <= c2.data)
            {
                tail.next = c1;
                c1 = c1.next;
            }

            else
            {
                tail.next = c2;
                c2 = c2.next;
            }

            tail = tail.next;
        }

        if (c1 != null)
        {
            tail.next = c1;
        }

        else
            tail.next = c2;

        return dummy.next;
    }

    static Node CreateLoop(int[] arr, int pos)
    {
        if (arr.Length == 0) return null;

        Node head = new Node(arr[0]);
        Node curr = head;
        Node loopEntry = null;

        // Track the first node if pos is 1
        if (pos == 1) loopEntry = head;

        for (int i = 1; i < arr.Length; i++)
        {
            curr.next = new Node(arr[i]);
            curr = curr.next;

            // Save the reference to the node at the 'pos' index
            if (i + 1 == pos)
            {
                loopEntry = curr;
            }
        }

        // Link the end back to the saved node
        if (loopEntry != null)
        {
            curr.next = loopEntry;
        }

        return head;
    }

    //Merge K sorted linked lists
    //https://www.geeksforgeeks.org/problems/merge-k-sorted-linked-lists/1
    //Given an array arr[] of n sorted linked lists of different sizes.
    //Your task is to merge all these lists into a single sorted linked list and return the head of the merged list.

    //static Node mergeKLists(Node[] arr)
    //{

    //}
    static void Main(string[] args)
    {
        // Create a linked list 2->3->4->5

        //Node node1 = new Node(2);
        //node1.next = new Node(3);
        //node1.next.next = new Node(4);
        //node1.next.next.next = new Node(5);

        //Node head = node1;

        ////***Original Linked List:***

        //Console.WriteLine("\"Original Linked List: \"");
        //printList(head);
        //Console.WriteLine("\r\n");

        ////***LinkedList after insert at the beginning:***

        //Console.WriteLine("LinkedList after insert at the beginning:");

        //head = insertAtBegin(head, 1);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after insert after a specific position:***

        //Console.WriteLine("LinkedList after insert after a specific position:");

        //head = insertAfterGivenNode(head, 3, 6);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after insert before a specific position:***

        //Console.WriteLine("LinkedList after insert before a specific position:");

        //head = insertBeforeGivenNode(head, 6, 7);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after insert at a specific position:***

        //Console.WriteLine("LinkedList after insert at a specific position:");

        //head = insertPos(head, 6, 8);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after insert at end position:***

        //Console.WriteLine("LinkedList after insert at end:");

        //head = insertAtEnd(head, 9);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after delete at begin position:***

        //Console.WriteLine("LinkedList after delete at beginning:");

        //head = deleteAtBegin(head);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after delete at end position:***

        //Console.WriteLine("LinkedList after delete at end:");

        //head = deleteAtEnd(head);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////***LinkedList after delete at specific position:***

        //Console.WriteLine("LinkedList after delete at specific position:");

        //head = deleteAtPos(head, 3);

        //printList(head);

        //Console.WriteLine("\r\n");

        ////****Reverse LinkedList****////

        // Create a linked list 1 -> 2 -> 3 -> 4 -> 5

        //Node node1 = new Node(1);
        //node1.next = new Node(2);
        //node1.next.next = new Node(3);
        //node1.next.next.next = new Node(4);
        //node1.next.next.next.next = new Node(5);

        //Node head = node1;

        //printList(head);

        //Node newhead = reverseList(node1);

        //printList(newhead);

        ////****Remove Duplicates from a Sorted Linked List****////

        //Create a linked list: 1 -> 1 -> 2 -> 2 -> 2 -> 3 -> 3 -> 3 -> 3

        //Node head = null;

        //head = insertAtBegin(head, 3);
        //head = insertAtBegin(head, 3);
        //head = insertAtBegin(head, 3);
        //head = insertAtBegin(head, 3);
        //head = insertAtBegin(head, 2);
        //head = insertAtBegin(head, 2);
        //head = insertAtBegin(head, 2);
        //head = insertAtBegin(head, 1);
        //head = insertAtBegin(head, 1);

        //printList(head);
        //Console.WriteLine("\r\n");
        //Node newHead = removeDuplicates(head);
        //printList(newHead);
        //Console.WriteLine("\r\n");

        //addTwoLists: Create 2 linked lists 978, 23

        //Node head1 = null;

        //head1 = insertAtBegin(head1, 8);
        //head1 = insertAtBegin(head1, 7);
        //head1 = insertAtBegin(head1, 9);

        //Node head2 = null;

        //head2 = insertAtBegin(head2, 3);
        //head2 = insertAtBegin(head2, 2);

        //addTwoLists(head1, head2);

        //detectLoop: //Create a linked list: 1 -> 2 -> 3 -> 4

        //Node head = CreateLoop(new int[] { 1, 2, 3, 4 }, 2); // 4 points back to 2

        //detectLoop: //Create a linked list with only 1 node without a loop

        //Node head = CreateLoop(new int[] { 1 }, 0); // 1 node without a loop

        //detectLoop: //Create a linked list with only 1 node and also with a loop

        //Node head = CreateLoop(new int[] { 1 }, 1); // 1 node with a loop

        //detectLoop(head);

        //Node head = CreateLoop(new int[] { 1, 2, 3, 4 }, 2); // 4 points back to 2

        //removeLoop(head);

        //printList(head);

        Node head1 = CreateLoop(new int[] { 5, 10, 15, 40 }, 0); //Create a LL without a loop
        Node head2 = CreateLoop(new int[] { 2, 3, 20 }, 0); //Create a LL without a loop

        Node mergedHead = sortedMerge(head1, head2);

        printList(mergedHead);

    }

    //Delete At Pos
    //Think of it like a chain: if you want to remove the 3rd link, you take the 2nd link and hook it directly to the 4th link.

    static Node deleteAtPos(Node head, int pos)
    {
        if (pos == 1)
        {
            return deleteAtBegin(head);
        }

        Node curr = head;

        for (int i = 1; i <= pos - 2; i++)
        {
            //The if(curr.next == null) check is a safety net so the code doesn't crash if the list is shorter than the position requested.
            if (curr.next == null)
                break;
            curr = curr.next;
        }

        if (curr.next == null)
        {
            Console.WriteLine("Invalid position to delete");
            return head;
        }

        //curr.next is the node you want to die.
        //curr.next.next is the node after the one you want to delete.
        //By setting the current node's "next" pointer to the "grandchild" node, the target node is dropped out of the chain.

        curr.next = curr.next.next;
        return head;

    }


    ////Delete at the end
    ////To perform the deletion operation at the end of linked list, we need to traverse the list to find the second last node, then set its next pointer to null. 
    ////If the list is empty then there is no node to delete or has only one node then point head to null.

    static Node deleteAtEnd(Node head)
    {
        Node curr = head;

        if (head == null)
        {
            return head;
        }
        else if (head.next == null)
        {
            return null;
        }

        while (curr.next.next != null)
        {
            curr = curr.next;
        }

        curr.next = null;
        return head;

    }

    ////Delete at the beginning
    ////To remove the first node of a linked list, store the current head in a temporary variable (temp), 
    ////move the head pointer to the next node, delete the temporary head node and finally , return the new head of the linked list.
    static Node deleteAtBegin(Node head)
    {
        if (head == null) return head;

        head = head.next;

        return head;
    }

    // Insert a Node at the End of Linked List
    //***Algorithm:***
    //Go to the last node of the Linked List
    //Change the next pointer of last node from NULL to the new node
    //Make the next pointer of new node as NULL to show the end of Linked List

    static Node insertAtEnd(Node head, int x)
    {
        //Create a new node with given value

        Node node = new Node(x);

        // Store the head reference in a temporary variable

        Node temp = head;

        // Traverse till the last node

        while (temp.next != null)
        {
            temp = temp.next;
        }

        //Once it reaches to the end
        //Change the next pointer of the last node to point to the new node

        temp.next = node;

        return head;

    }

    //Insert a Node At a Specific Position in Linked List
    //***Algorithm:***
    //Traverse the Linked list upto position-1 nodes.
    //Once all the position-1 nodes are traversed, allocate memory and the given data to the new node.
    //Point the next pointer of the new node to the next of current node.
    //Point the next pointer of current node to the new node.

    static Node insertPos(Node head, int pos, int val)
    {
        if (pos < 1)
        {
            return head;
        }

        //insert at the beginning

        if (pos == 1)
        {
            Node newNode = new Node(val);
            newNode.next = head;
            head = newNode;
            return head;
        }

        Node curr = head;

        // Traverse to the node just before the new node

        for (int i = 1; i < pos - 1 && curr != null; i++)
        //for (int i = 1; i <= pos - 2 && curr != null; i++)
        {
            curr = curr.next;
        }

        // If position is greater than number of nodes
        if (curr == null)
            return head;

        //After getting out of for loop, your curr is at pos-1
        //Start creating a new node with given value

        Node newNode2 = new Node(val);

        // update the next pointers

        newNode2.next = curr.next;
        curr.next = newNode2;

        return head;

    }

    //Insert a Node before a Given Node in Linked List
    //***Algorithm:***
    //Traverse the linked list while keeping track of the previous node until given node is reached.
    //Once node is found, allocate memory for a new node and set according to given data.
    //Point the next pointer of the new node to node given node.
    //Point the next pointer of the previous node to the new node.
    //If given key is the head, update the head to point to the new node.
    static Node insertBeforeGivenNode(Node head, int key, int data)
    {
        // Base case: if the list is empty

        if (head == null)
        {
            Console.WriteLine("Node not found");

            // Return the head of the original linked list
            return head;
        }

        // If head's data matches the key, insert new node, similar to how we did insert at the beginning

        if (head.data == key)
        {
            Node newNode = new Node(data);
            newNode.next = head;
            head = newNode;
            return newNode;
        }

        // Recursively call InsertBeforeKey for the next node

        head.next = insertBeforeGivenNode(head.next, key, data);

        return head;
    }

    //Insert a Node after a Given Node in Linked List
    //***Algorithm:***
    //Traverse the linked list to find the given node.
    //If the given node is not found, print "Node not found".
    //Else if the given node is found, create a new node, say new_node initialized with the given data.
    //Make the next pointer of new_node as next of given node.
    //Update the next pointer of given node point to the new_node.

    //key is the value of the given node
    static Node insertAfterGivenNode(Node head, int key, int data)
    {
        Node curr = head;

        //Traverse through the LL to find key
        while (head != null)
        {
            //Found the give node

            if (curr.data == key)
            {
                break;
            }

            curr = curr.next;

        }

        // if curr becomes null means, given key is not found in linked list

        if (curr == null)
        {
            Console.WriteLine("Node not found");

            // Return the head of the original linked list
            return head;
        }

        // Allocate new node and make the element to be inserted as a new node
        Node addedNode = new Node(data);

        //Set the next pointer of new node to the next pointer of given node(key)
        addedNode.next = curr.next;

        // Change the next pointer of given node to the new node
        curr.next = addedNode;

        // Return the head of the modified linked list
        return head;
    }

    //Insert a Node at Front of a Linked List
    static Node insertAtBegin(Node head, int x)
    {
        Node newNode = new Node(x);
        newNode.next = head;
        head = newNode;
        return head;
    }


    //Traverse through the LinkedList
    static void printList(Node head)
    {
        Node curr = head;

        while (curr != null)
        {
            Console.Write(curr.data + "->");
            curr = curr.next;
        }

        Console.Write("null");
    }

    // Create a linked list 2->3->4->5

}



