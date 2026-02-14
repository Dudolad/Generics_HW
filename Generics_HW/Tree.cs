using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics_HW
{
    public class Tree<T> where T : IComparable<T>
    {
        private class Node
        {
            public T Data;
            public Node Left;
            public Node Right;
            public Node Parent;

            public Node(T data, Node parent = null)
            {
                Data = data;
                Parent = parent;
            }
        }

        private Node root;

        public void AddRecursive(T value)
        {
            root = AddRecursive(root, value, null);
        }

        private Node AddRecursive(Node node, T value, Node parent)
        {
            if (node == null)
                return new Node(value, parent);

            if (value.CompareTo(node.Data) <= 0)
                node.Left = AddRecursive(node.Left, value, node);
            else
                node.Right = AddRecursive(node.Right, value, node);

            return node;
        }


        public void AddIterative(T value)
        {
            if (root == null)
            {
                root = new Node(value);
                return;
            }

            Node current = root;
            Node parent = null;

            while (current != null)
            {
                parent = current;

                if (value.CompareTo(current.Data) <= 0)
                    current = current.Left;
                else
                    current = current.Right;
            }

            Node newNode = new Node(value, parent);

            if (value.CompareTo(parent.Data) <= 0)
                parent.Left = newNode;
            else
                parent.Right = newNode;
        }

    
        public bool ContainsRecursive(T value)
        {
            return FindRecursive(root, value) != null;
        }

        private Node FindRecursive(Node node, T value)
        {
            if (node == null)
                return null;

            int compare = value.CompareTo(node.Data);

            if (compare == 0)
                return node;
            else if (compare < 0)
                return FindRecursive(node.Left, value);
            else
                return FindRecursive(node.Right, value);
        }

        
        public bool ContainsIterative(T value)
        {
            Node current = root;

            while (current != null)
            {
                int compare = value.CompareTo(current.Data);

                if (compare == 0)
                    return true;
                else if (compare < 0)
                    current = current.Left;
                else
                    current = current.Right;
            }

            return false;
        }

    
        public void InOrder()
        {
            InOrder(root);
            Console.WriteLine();
        }

        private void InOrder(Node node)
        {
            if (node == null)
                return;

            InOrder(node.Left);
            Console.Write(node.Data + " ");
            InOrder(node.Right);
        }
    }
}
