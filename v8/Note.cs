public class Node
{
    public Data Val { get; set; }
    public Node Prev { get; set; }
    public Node Next { get; set; }

    public Node(Data v) => Val = v;
}