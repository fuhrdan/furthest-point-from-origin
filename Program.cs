//*****************************************************************************
//** 2833. Furthest Point From Origin                               leetcode **
//*****************************************************************************

int furthestDistanceFromOrigin(char* moves) {
    int len = strlen(moves);
    int countL = 0;
    int countR = 0;
    int countUnderscore = 0;

    for(int i = 0; i < len; i++)
    {
        if(moves[i] == 'L')
        {
            countL++;
        }
        else if(moves[i] == 'R')
        {
            countR++;
        }
        else
        {
            countUnderscore++;
        }
    }

    int diff = abs(countL - countR);

    return diff + countUnderscore;
}