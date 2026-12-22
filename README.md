# Knapsack Problems & Max-Flow Visualizers
---
## Summary

This REPO is for Coding Project 1 & 2 focusing on **visualizing** algorithms used to solve Knapsack Problems and Max-Flow/Min-Cut Problems.

1. **Fractional Knapsack** -- Solved with Greedy Algorithm and PriorityQueue
2. **0-1 Knapsack** -- Solved with Dynamic Programming with 2 Dimensional Matrix of Subproblems
3. **Max-Flow / Min-Cut** -- Solved with Dinic's Algorithm with BFS Level Graph and DFS Blocking Flow

Each of the solutions is built in **C#** with .NET Windows Forms and supporing randomized inputs, step-by-step resolutions with automatic stepping functions.

---

# Project Documentations & Design Progress Notes

## Disclaimer: I used the tutorial implementation of the .NET Windows Forms Applications example as reference code on [C# Windows Forms tutorial](https://zetcode.com/csharp/windowsforms/) in order to speed up the development of the visualizer programs.

## .NET Windows Form may look differently machine by machine.

All three visualizers share the same Windows Forms shell, with respective drawer layer to implement different style 3-card layouts for specific usages.

To maintain the code reuseability and readability, each visualizer is separated into model based files (objects, solver, UI front end).

The following tree shows the file hierarchy:

```text
Knapsack-Problems-and-Max-Flow-Problems/
    - Directory.Build.props                     # Disables weird checking for SHA-256
    - Knapsacks/
        - Fractional/
            - FractionalKnapsackVisualizer/     # Releases of the executable
            - Item.cs
            - KnapsackContainer.cs
            - FractionalKnapsackSolver.cs
            - VisualizerForm.cs
            - Program.cs
        - 0-1/
            - 0-1KnapsackVisualizer/            # Releases of the executable
            - Item.cs
            - KnapsackContainer.cs
            - ZeroOneKnapsackSolver.cs
            - VisualizerForm.cs
            - Program.cs
    - MaxFlow/
        - DinicMaxFlowVisualizer/               # Releases of the executable
        - Node.cs
        - Edge.cs
        - FlowGraph.cs
        - DinicSolver.cs
        - VisualizerForm.cs
        - Program.cs
```

---

# Development Log

## Part 1 - Fractional Knapsack

Date: 12/16/2026

I started with the algorithm discussed in one of the discussion problem sheets:
*Items with highest value/weight ratio will go into the sack.*

This is a greedy algorithm and it's proven to work in class. The problem becomes how do we arrange the sloting of the items such that it gives us a better runtime.

I created the Item object and KnapsackContainer object by following what we probably need in the solver.

Started with the *Priority Queue* since we want to simplifiy the process of taking items out from the Heap/putting items into the Heap one by one easier and achieve a better rumtime.

Since Priority Queue is already implemented in C# as a Collection.Generic library. We can directly use it in the code.

NOTE: By looking at the documentation in C# standard library, I find out that the Priority Queue in C# is minimal heap. So I will negate the value density in an object to flip the min heap to max heap.

Then I start to work on the solver. By following the idea and the previous found, I created the solver for the problem.

But it comes to a major problem how to put everything together in the visualizer window. I had to look into more references on the Internet and starting to arrange my own visualizer.
After an hour of trying I finally get something to work and display in the window based on an example code.

And I coded in more features in the visualizer window form like buttons and display texts for the knapsack list of items. Adding colors and backgrounds to it as well.

## Part 2 - 0/1 Knapsack

Date: 12/21/2026

With the previous Knapsack visualizer implemented, I can copy and paste most of the content and make minor adjustments and start making the 0-1 Knapsack solver.

The algoritm of how to solve the 0-1 Knapsack problem is also discussed in on of the discussion problem sheet --- Dynamic Programming

I follow the setup in the discussion sheet, look up on the Internet and come up with an idea of setting up a state machine DP solver.

The general idea is, building a matrix that for each column representing of all previous i items, the max value we can reach resides in j.

And we also need to build a dependency list to track the backtracking path in the visualizer.

Then I start to modify the solver and visualizer and fix some UI issues related from copying the previous code and make some minor adjustments.

## Part 3 - Dinic Max Flow Solver

Date: 12/21/2026

I reuse the visulizer window in the previous parts. But now it needs to be modified into showing nodes and edges in a graph. And the RNG generator needs to create a connected graph. So I revise the random number basis back in the last lecture and also some Internet resources to help me with the code.

The Dinic algorithm basically is:
1. Build the residual graph.
2. Build the level graph by BFS, recording the shortest distance of the nodes from the source.
3. We following BFS by a DFS to do a depth-incremental-only search to find extra paths until no more paths is found.

Compared to the method we discussed in the lecture, the Ford–Fulkerson method, we made it to where it may lock itself to the worst possible path by DFS, to a finite concise form with O(V^2 * E) time complexity.

Date: 12/22/2026

Example is added as per requested in the email.

Solver is completed as I go through the process of the algorithm and serval tries and errors.

And I successfully fix the visualizer module, and the code is running as what I think it should be. Some example graph with 6 Nodes should load in now.

# Documentation

