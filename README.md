
# GCO Event – Stack Smashers
# Team Member (Siddharth Shah , Naresh & Ajit)

## Team Information

*   **Team Name:** Stack Smashers
*   **Representative:** Siddharth Shah
*   **Event:** Global Coding Odyssey (GCO)

This repository contains solutions for all **four problems** discussed during the GCO live event. Each problem is solved with full consideration of the constraints specified during the session.

## Problem 1 – Encrypted Coordinates

### Problem Statement

You are given a string of ASCII values separated by hyphens (`-`).  
Each value represents a character.

**Input:**

    72-101-108-108-111

### Task

*   Convert each ASCII value to its corresponding character
*   Combine the characters to form the final string

### Output

    Hello

### Approach

*   Split the input string using `-`
*   Convert each numeric value using ASCII character mapping
*   Append characters sequentially to form the result

## Problem 2 – Telemetry Stream Validator & GCD Sum

### Problem Statement

You receive multiple telemetry lines.  
Each line **may or may not** be valid.

### Valid Line Rules

A line is valid **only if**:

*   It contains **exactly three integers**
*   Integers may be separated by:
    *   Single space
    *   Multiple spaces
    *   Comma
    *   Comma followed by space
*   No extra characters are allowed

### Task

1.  Parse **only valid lines**
2.  Compute the **GCD of the three numbers** for each valid line
3.  **Sum all GCD values**

### Sample Input

    18 24 30
    7,14,21
    9, 27, 81
    100 200 300
    5 10
    8,16,24,32
    -12 -18 -24
    11, 22, abc
    0 0 5

### Output

    133

### Stack Smashers Result

**Final GCD Sum = 133**

## Problem 3 – Security Grid (Connected Clusters)

### Problem Statement

Given a **5×5 grid** representing a security map:

    1 1 0 0 1
    0 1 1 0 0
    0 0 1 0 1
    1 0 0 1 1
    0 0 1 0 0

### Rules

*   Movement allowed: **Up, Down, Left, Right**
*   Diagonal movement is **not allowed**

### Task

*   Count the number of **connected clusters of 1s**

### Output

    5

### Stack Smashers Result

**Number of clusters = 5**

## Problem 4 – String Transformation Paths

### Problem Statement

Transform a **starting string** into a **target string** using valid transformations.

**Start:** `CBAB`  
**End:** `ABCB`

### Allowed Operations

*   Change **exactly one character per step**
*   Characters allowed: `A`, `B`, `C`

### Constraints

*   Only one character may change per step
*   Resulting string:
    *   Must contain only `A`, `B`, `C`
    *   Must **NOT** contain the substring `"CC"`
*   No string may be revisited in the same path

### Task

Return:

*   **Length** → Minimum number of steps
*   **Paths** → Number of distinct shortest transformation paths

### Output

    Length: 2
    Paths: 2

### Stack Smashers Result

**Shortest Length = 2**  
**Number of Shortest Paths = 2**

## Summary of Results

| Problem | Description                           | Result |
| ------- | ------------------------------------- | ------ |
| 1       | ASCII to String Conversion            | Hello  |
| 2       | Telemetry GCD Sum                     | 133    |
| 3       | Security Grid Clusters                | 5      |
| 4       | String Transformation (Length, Paths) | 2, 2   |

## Notes

*   All problems strictly adhere to **event constraints**
*   Logic was validated against edge cases discussed during the GCO session
*   Source code for all solutions is included in this repository as required


