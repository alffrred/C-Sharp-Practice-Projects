using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeShifter
{
    internal class shapeShifter
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();//defining random function
            int shiftNumber = 0, aishift;

            #region getting inputs
            int notos = 0, nos = 0, shift = 0; // Defining input varaibles
            bool is_computer, valid_input = false;
            string input;

            Console.Write("Enter NOTOS value: ");
            //checking inputs
            while (!valid_input)
            {
                input = Console.ReadLine();
                if (int.TryParse(input, out notos) && notos >= 1 && notos <= 5)
                    valid_input = true;
                else
                    Console.Write("You must enter NOTOS value between 1-5: ");
            }

            valid_input = false;
            Console.Write("Enter NOS value: ");
            while (!valid_input)
            {
                input = Console.ReadLine();
                if (int.TryParse(input, out nos) && nos >= 1 && nos <= 6)
                    valid_input = true;
                else
                    Console.Write("You must enter NOS value between 1-6: ");
            }

            valid_input = false;
            Console.Write("Enter Shift value: ");
            while (!valid_input)
            {
                input = Console.ReadLine();
                if (int.TryParse(input, out shift) && shift >= 1 && shift <= 20)
                    valid_input = true;
                else
                    Console.Write("You must enter Shift value between 1-20: ");
            }

            Console.Write("Who is going to play? (Human: 0/Computer: 1): ");
            input = Console.ReadLine();
            while (input != "0" && input != "1")
            {
                Console.Write("Please enter valid input. Enter 0 for human or 1 for computer. ");
                input = Console.ReadLine();
            }

            if (input == "1")
                is_computer = true;
            else
                is_computer = false;
            #endregion

            #region generating boards (target and starting)
            char box1 = ' ', box2 = ' ', box3 = ' ';
            char box4 = ' ', box5 = ' ', box6 = ' ';
            char box7 = ' ', box8 = ' ', box9 = ' ';

            for (int counter = 0; counter < nos; counter++)
            {
                //Generating starting board first
                int randombox = rnd.Next(1, 10);//Setting box place randomly
                int randomsymbol = rnd.Next(1, notos + 1);//Setting random integer via using notos value
                char symbol = Convert.ToChar(64 + randomsymbol);//Converting random integer to character

                switch (randombox)
                {
                    case 1:
                        if (box1 == ' ') box1 = symbol; else counter--;
                        break;
                    case 2:
                        if (box2 == ' ') box2 = symbol; else counter--;
                        break;
                    case 3:
                        if (box3 == ' ') box3 = symbol; else counter--;
                        break;
                    case 4:
                        if (box4 == ' ') box4 = symbol; else counter--;
                        break;
                    case 5:
                        if (box5 == ' ') box5 = symbol; else counter--;
                        break;
                    case 6:
                        if (box6 == ' ') box6 = symbol; else counter--;
                        break;
                    case 7:
                        if (box7 == ' ') box7 = symbol; else counter--;
                        break;
                    case 8:
                        if (box8 == ' ') box8 = symbol; else counter--;
                        break;
                    case 9:
                        if (box9 == ' ') box9 = symbol; else counter--;
                        break;
                }
            }

            char tbox1 = box1; char tbox2 = box2; char tbox3 = box3;
            char tbox4 = box4; char tbox5 = box5; char tbox6 = box6;
            char tbox7 = box7; char tbox8 = box8; char tbox9 = box9;

            char ibox1 = box1, ibox2 = box2, ibox3 = box3;
            char ibox4 = box4, ibox5 = box5, ibox6 = box6;
            char ibox7 = box7, ibox8 = box8, ibox9 = box9;

            //ibox = max value, şu an için ibox = gamebox


            for (int shiftcounter = 0; shiftcounter < shift; shiftcounter++)
            {
                shiftNumber = rnd.Next(1, 13);

                #region x ekseni target shiftleri :

                switch (shiftNumber)
                {
                    case 1:
                        if (tbox3 == ' ' && tbox2 == ' ')
                        {
                            tbox3 = tbox1;
                            tbox1 = ' ';
                        }
                        else if (tbox3 == ' ' && tbox2 != ' ')
                        {
                            tbox3 = tbox2;
                            tbox2 = tbox1;
                            tbox1 = ' ';
                        }
                        else if (tbox2 == ' ' && tbox3 != ' ')
                        {
                            tbox2 = tbox1;
                            tbox1 = ' ';

                        }
                        break;

                    case 2:
                        if (tbox6 == ' ' && tbox5 == ' ')
                        {
                            tbox6 = tbox4;
                            tbox4 = ' ';
                        }
                        else if (tbox6 == ' ' && tbox5 != ' ')
                        {
                            tbox6 = tbox5;
                            tbox5 = tbox4;
                            tbox4 = ' ';
                        }
                        else if (tbox5 == ' ' && tbox6 != ' ')
                        {
                            tbox5 = tbox4;
                            tbox4 = ' ';

                        }
                        break;

                    case 3:
                        if (tbox9 == ' ' && tbox8 == ' ')
                        {
                            tbox9 = tbox7;
                            tbox7 = ' ';
                        }
                        else if (tbox9 == ' ' && tbox8 != ' ')
                        {
                            tbox9 = tbox8;
                            tbox8 = tbox7;
                            tbox7 = ' ';
                        }
                        else if (tbox8 == ' ' && tbox9 != ' ')
                        {
                            tbox8 = tbox7;
                            tbox7 = ' ';

                        }
                        break;

                    case 4:
                        if (tbox1 == ' ' && tbox2 == ' ')
                        {
                            tbox1 = tbox3;
                            tbox3 = ' ';
                        }
                        else if (tbox1 == ' ' && tbox2 != ' ')
                        {
                            tbox1 = tbox2;
                            tbox2 = tbox3;
                            tbox3 = ' ';
                        }
                        else if (tbox2 == ' ' && tbox1 != ' ')
                        {
                            tbox2 = tbox3;
                            tbox3 = ' ';

                        }
                        break;


                    case 5:
                        if (tbox4 == ' ' && tbox5 == ' ')
                        {
                            tbox4 = tbox6;
                            tbox6 = ' ';
                        }
                        else if (tbox4 == ' ' && tbox5 != ' ')
                        {
                            tbox4 = tbox5;
                            tbox5 = tbox6;
                            tbox6 = ' ';
                        }
                        else if (tbox5 == ' ' && tbox4 != ' ')
                        {
                            tbox5 = tbox6;
                            tbox6 = ' ';

                        }
                        break;

                    case 6:
                        if (tbox7 == ' ' && tbox8 == ' ')
                        {
                            tbox7 = tbox9;
                            tbox9 = ' ';
                        }
                        else if (tbox7 == ' ' && tbox8 != ' ')
                        {
                            tbox7 = tbox8;
                            tbox8 = tbox9;
                            tbox9 = ' ';
                        }
                        else if (tbox8 == ' ' && tbox7 != ' ')
                        {
                            tbox8 = tbox9;
                            tbox9 = ' ';

                        }
                        break;

                #endregion
                    #region y ekseni target shiftleri :
                    case 7:
                        if (tbox7 == ' ' && tbox4 == ' ')
                        {
                            tbox7 = tbox1;
                            tbox1 = ' ';
                        }
                        else if (tbox7 == ' ' && tbox4 != ' ')
                        {
                            tbox7 = tbox4;
                            tbox4 = tbox1;
                            tbox1 = ' ';
                        }
                        else if (tbox4 == ' ' && tbox7 != ' ')
                        {
                            tbox4 = tbox1;
                            tbox1 = ' ';

                        }
                        break;

                    case 8:
                        if (tbox8 == ' ' && tbox5 == ' ')
                        {
                            tbox8 = tbox2;
                            tbox2 = ' ';
                        }
                        else if (tbox8 == ' ' && tbox5 != ' ')
                        {
                            tbox8 = tbox5;
                            tbox5 = tbox2;
                            tbox2 = ' ';
                        }
                        else if (tbox5 == ' ' && tbox8 != ' ')
                        {
                            tbox5 = tbox2;
                            tbox2 = ' ';

                        }
                        break;

                    case 9:
                        if (tbox9 == ' ' && tbox6 == ' ')
                        {
                            tbox9 = tbox3;
                            tbox3 = ' ';
                        }
                        else if (tbox9 == ' ' && tbox6 != ' ')
                        {
                            tbox9 = tbox6;
                            tbox6 = tbox3;
                            tbox3 = ' ';
                        }
                        else if (tbox6 == ' ' && tbox9 != ' ')
                        {
                            tbox6 = tbox3;
                            tbox3 = ' ';

                        }
                        break;

                    case 10:
                        if (tbox1 == ' ' && tbox4 == ' ')
                        {
                            tbox1 = tbox7;
                            tbox7 = ' ';
                        }
                        else if (tbox1 == ' ' && tbox4 != ' ')
                        {
                            tbox1 = tbox4;
                            tbox4 = tbox7;
                            tbox7 = ' ';
                        }
                        else if (tbox4 == ' ' && tbox1 != ' ')
                        {
                            tbox4 = tbox7;
                            tbox7 = ' ';

                        }
                        break;

                    case 11:
                        if (tbox2 == ' ' && tbox5 == ' ')
                        {
                            tbox2 = tbox8;
                            tbox8 = ' ';
                        }
                        else if (tbox2 == ' ' && tbox5 != ' ')
                        {
                            tbox2 = tbox5;
                            tbox5 = tbox8;
                            tbox8 = ' ';
                        }
                        else if (tbox5 == ' ' && tbox2 != ' ')
                        {
                            tbox5 = tbox8;
                            tbox8 = ' ';

                        }
                        break;

                    case 12:
                        if (tbox3 == ' ' && tbox6 == ' ')
                        {
                            tbox3 = tbox9;
                            tbox9 = ' ';
                        }
                        else if (tbox3 == ' ' && tbox6 != ' ')
                        {
                            tbox3 = tbox6;
                            tbox6 = tbox9;
                            tbox9 = ' ';
                        }
                        else if (tbox6 == ' ' && tbox3 != ' ')
                        {
                            tbox6 = tbox9;
                            tbox9 = ' ';

                        }
                        break;
                }
                    #endregion
            
            }
            #endregion

            int boardScore = 0, gameScore = 0, actualshift, maxScore, maxShift;

            bool checkallboxes = false, stop = false, invalid_input = false;

            bool checkb1 = box1 == tbox1;
            bool checkb2 = box2 == tbox2;
            bool checkb3 = box3 == tbox3;
            bool checkb4 = box4 == tbox4;
            bool checkb5 = box5 == tbox5;
            bool checkb6 = box6 == tbox6;
            bool checkb7 = box7 == tbox7;
            bool checkb8 = box8 == tbox8;
            bool checkb9 = box9 == tbox9;

            for (actualshift = 0; !stop; actualshift++)
            {
                Console.WriteLine("   Game Board\n   7   8   9       Target Board");
                Console.WriteLine(" -------------    -------------");
                Console.WriteLine($"1| {box1} | {box2} | {box3} |4   | {tbox1} | {tbox2} | {tbox3} |");
                Console.WriteLine($"2| {box4} | {box5} | {box6} |5   | {tbox4} | {tbox5} | {tbox6} |");
                Console.WriteLine($"3| {box7} | {box8} | {box9} |6   | {tbox7} | {tbox8} | {tbox9} |");
                Console.WriteLine(" -------------    -------------");
                Console.WriteLine("   10  11  12");

                if (checkallboxes)
                {
                    Console.WriteLine("All boxes have been matched!");
                    break;
                }

                maxScore = 0; maxShift = 0;

                if (!is_computer)
                {
                    Console.WriteLine("Enter shift number:");
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out shiftNumber))
                    {
                        Console.WriteLine("You have entered invalid value. Please enter integer value.");
                        invalid_input = true;
                    }
                    else
                        invalid_input = false;
                }
                else
                {
                    Console.ReadLine();
                    ibox1 = box1; ibox2 = box2; ibox3 = box3;
                    ibox4 = box4; ibox5 = box5; ibox6 = box6;
                    ibox7 = box7; ibox8 = box8; ibox9 = box9;
                }
                for (aishift = 0; aishift <= 13; aishift++)
                {
                    if (is_computer)
                    {
                        shiftNumber = (aishift == 13) ? maxShift : aishift;
                        box1 = ibox1; box2 = ibox2; box3 = ibox3;
                        box4 = ibox4; box5 = ibox5; box6 = ibox6;
                        box7 = ibox7; box8 = ibox8; box9 = ibox9;
                    }
                    else
                        aishift = 13;

                    #region Game Proccess
                    #region x ekseni kullanıcı shiftleri :
                    switch (shiftNumber)
                    {
                        case 1:
                            if (box3 == ' ' && box2 == ' ')
                            {
                                box3 = box1;
                                box1 = ' ';
                            }
                            else if (box3 == ' ' && box2 != ' ')
                            {
                                box3 = box2;
                                box2 = box1;
                                box1 = ' ';
                            }
                            else if (box2 == ' ' && box3 != ' ')
                            {
                                box2 = box1;
                                box1 = ' ';

                            }
                            break;

                        case 2:
                            if (box6 == ' ' && box5 == ' ')
                            {
                                box6 = box4;
                                box4 = ' ';
                            }
                            else if (box6 == ' ' && box5 != ' ')
                            {
                                box6 = box5;
                                box5 = box4;
                                box4 = ' ';
                            }
                            else if (box5 == ' ' && box6 != ' ')
                            {
                                box5 = box4;
                                box4 = ' ';

                            }
                            break;

                        case 3:
                            if (box9 == ' ' && box8 == ' ')
                            {
                                box9 = box7;
                                box7 = ' ';
                            }
                            else if (box9 == ' ' && box8 != ' ')
                            {
                                box9 = box8;
                                box8 = box7;
                                box7 = ' ';
                            }
                            else if (box8 == ' ' && box9 != ' ')
                            {
                                box8 = box7;
                                box7 = ' ';

                            }
                            break;

                        case 4:
                            if (box1 == ' ' && box2 == ' ')
                            {
                                box1 = box3;
                                box3 = ' ';
                            }
                            else if (box1 == ' ' && box2 != ' ')
                            {
                                box1 = box2;
                                box2 = box3;
                                box3 = ' ';
                            }
                            else if (box2 == ' ' && box1 != ' ')
                            {
                                box2 = box3;
                                box3 = ' ';

                            }
                            break;


                        case 5:
                            if (box4 == ' ' && box5 == ' ')
                            {
                                box4 = box6;
                                box6 = ' ';
                            }
                            else if (box4 == ' ' && box5 != ' ')
                            {
                                box4 = box5;
                                box5 = box6;
                                box6 = ' ';
                            }
                            else if (box5 == ' ' && box4 != ' ')
                            {
                                box5 = box6;
                                box6 = ' ';

                            }
                            break;

                        case 6:
                            if (box7 == ' ' && box8 == ' ')
                            {
                                box7 = box9;
                                box9 = ' ';
                            }
                            else if (box7 == ' ' && box8 != ' ')
                            {
                                box7 = box8;
                                box8 = box9;
                                box9 = ' ';
                            }
                            else if (box8 == ' ' && box7 != ' ')
                            {
                                box8 = box9;
                                box9 = ' ';

                            }
                            break;

                    #endregion
                        #region y ekseni kullanıcı shiftleri :
                        case 7:
                            if (box7 == ' ' && box4 == ' ')
                            {
                                box7 = box1;
                                box1 = ' ';
                            }
                            else if (box7 == ' ' && box4 != ' ')
                            {
                                box7 = box4;
                                box4 = box1;
                                box1 = ' ';
                            }
                            else if (box4 == ' ' && box7 != ' ')
                            {
                                box4 = box1;
                                box1 = ' ';

                            }
                            break;

                        case 8:
                            if (box8 == ' ' && box5 == ' ')
                            {
                                box8 = box2;
                                box2 = ' ';
                            }
                            else if (box8 == ' ' && box5 != ' ')
                            {
                                box8 = box5;
                                box5 = box2;
                                box2 = ' ';
                            }
                            else if (box5 == ' ' && box8 != ' ')
                            {
                                box5 = box2;
                                box2 = ' ';

                            }
                            break;

                        case 9:
                            if (box9 == ' ' && box6 == ' ')
                            {
                                box9 = box3;
                                box3 = ' ';
                            }
                            else if (box9 == ' ' && box6 != ' ')
                            {
                                box9 = box6;
                                box6 = box3;
                                box3 = ' ';
                            }
                            else if (box6 == ' ' && box9 != ' ')
                            {
                                box6 = box3;
                                box3 = ' ';

                            }
                            break;

                        case 10:
                            if (box1 == ' ' && box4 == ' ')
                            {
                                box1 = box7;
                                box7 = ' ';
                            }
                            else if (box1 == ' ' && box4 != ' ')
                            {
                                box1 = box4;
                                box4 = box7;
                                box7 = ' ';
                            }
                            else if (box4 == ' ' && box1 != ' ')
                            {
                                box4 = box7;
                                box7 = ' ';

                            }
                            break;

                        case 11:
                            if (box2 == ' ' && box5 == ' ')
                            {
                                box2 = box8;
                                box8 = ' ';
                            }
                            else if (box2 == ' ' && box5 != ' ')
                            {
                                box2 = box5;
                                box5 = box8;
                                box8 = ' ';
                            }
                            else if (box5 == ' ' && box2 != ' ')
                            {
                                box5 = box8;
                                box8 = ' ';

                            }
                            break;

                        case 12:
                            if (box3 == ' ' && box6 == ' ')
                            {
                                box3 = box9;
                                box9 = ' ';
                            }
                            else if (box3 == ' ' && box6 != ' ')
                            {
                                box3 = box6;
                                box6 = box9;
                                box9 = ' ';
                            }
                            else if (box6 == ' ' && box3 != ' ')
                            {
                                box6 = box9;
                                box9 = ' ';

                            }
                            break;
                    }
                        #endregion

                    #region Calculating Game Score
                    checkb1 = box1 == tbox1;
                    checkb2 = box2 == tbox2;
                    checkb3 = box3 == tbox3;
                    checkb4 = box4 == tbox4;
                    checkb5 = box5 == tbox5;
                    checkb6 = box6 == tbox6;
                    checkb7 = box7 == tbox7;
                    checkb8 = box8 == tbox8;
                    checkb9 = box9 == tbox9;

                    checkallboxes = checkb1 && checkb2 && checkb3 && checkb4 && checkb5 && checkb6 && checkb7 && checkb8 && checkb9;

                    boardScore = 0;

                    if (checkb1 && box1 != ' ')
                        boardScore = boardScore + 1 * (Convert.ToInt32(box1) - 64);
                    if (checkb2 && box2 != ' ')
                        boardScore = boardScore + 2 * (Convert.ToInt32(box2) - 64);
                    if (checkb3 && box3 != ' ')
                        boardScore = boardScore + 1 * (Convert.ToInt32(box3) - 64);
                    if (checkb4 && box4 != ' ')
                        boardScore = boardScore + 2 * (Convert.ToInt32(box4) - 64);
                    if (checkb5 && box5 != ' ')
                        boardScore = boardScore + 4 * (Convert.ToInt32(box5) - 64);
                    if (checkb6 && box6 != ' ')
                        boardScore = boardScore + 2 * (Convert.ToInt32(box6) - 64);
                    if (checkb7 && box7 != ' ')
                        boardScore = boardScore + 1 * (Convert.ToInt32(box7) - 64);
                    if (checkb8 && box8 != ' ')
                        boardScore = boardScore + 2 * (Convert.ToInt32(box8) - 64);
                    if (checkb9 && box9 != ' ')
                        boardScore = boardScore + 1 * (Convert.ToInt32(box9) - 64);

                    gameScore = (10 * boardScore) + (notos * nos * (shift - actualshift));

                    if (shiftNumber == 0 || gameScore > maxScore)
                    {
                        maxScore = gameScore;
                        maxShift = shiftNumber;
                    }
                    if (aishift == 13 && maxShift == 0 && is_computer)
                    {
                        Console.WriteLine("Computer could not find any better shift.");
                        actualshift--;
                        stop = true;
                    }
                    if ((shiftNumber <= 0 || shiftNumber > 12) && !is_computer && !invalid_input)
                        stop = true;

                    #endregion
                    #endregion
                }
            }

            System.Console.WriteLine($"Game has been finished! Game score: {gameScore} Shift count: {actualshift}");
            Console.ReadLine();
        }
    }
}