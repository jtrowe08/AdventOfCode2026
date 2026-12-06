namespace AdventDay3;

// Need isTree method to identify if spot is `#`
// Need a isValid grid marker to know if we go out of bounds and to help turn around as needed.
// Need a isSquare given 4 points. uses the above two helpers.
// Need a function to read in the data into an x,y array.

// Loop through all points in the grid

// FIND ALGO
// For each `#` I find, do a search as far as I can in every direction
// - Up, down, right, left until we hit an edge.
// Each time I find another `#` (two # making up a potential square)
// - Given two points, there are 2 possible types of squares that can be made, mirrors over differnt axis.
// Check if we can make a square with these two points in either direction, if yes, save the square. 
// - If share the same X, check offsets in the y direction, positive and negative the offset between the two points
// - If share the same Y, check offsets in the x direction, positive and negative the offset between the two points
// Continue on in each direction until all # pairs have been addressed.

// After finding a square, save points (ordered by lowest x, then lowest y, cords) to a set so we never have duplicate squares
// After looping through all points we should have a set of unique squares, the size of this is the answer.

class program
