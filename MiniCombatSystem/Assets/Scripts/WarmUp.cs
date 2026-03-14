using System.Collections.Generic;
using UnityEngine;

public class WarmUp : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(GetHighestValue(new List<int>(){100,20,15,45,50}));
        Debug.Log(ReverseWord("Kobra"));
    }

    private int GetHighestValue(List<int> numbers)
    {
        //Returns the highest number from list
        //Limitations: no built-in functions (min-max etc.)
        //Concept: Iteration of list and tracking of highest number at any moment
        int highest=int.MinValue;
        for(int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i]>highest)
            {
                highest = numbers[i];
            }
        }
                return highest;

    }

    private string ReverseWord(string input)
    {
        //Return the input backwards eg. kobra = arbok, snake = ekans
        //Limitation: No built-in reverse that string have 
        //Concept: Iteration of the string and Manipulate string (loop backwards)
        string drow = string.Empty;
        for(int i = input.Length-1; i >= 0 ; i--)
        {
            drow += input[i] ;
        }
        return drow;
    }
}
