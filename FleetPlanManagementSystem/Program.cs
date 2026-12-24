using System.Data;
using System.Diagnostics.Tracing;
using System.Net.Security;
using System.Reflection.Metadata;
using System.Runtime.ExceptionServices;

class Fleet_Plan_Management_System
{
    static private string[,] name = new string[10, 8];
    static private int[,] weights = new int[10, 8];
    static private bool[,] is_encrypted = new bool[10, 8];
    static private string filePath = "fleetPlan.txt", message = "";
    static private int trainCount = 5;
    static private int wagonCount = 6;
    static void check_plan_file()
    {
        if (File.Exists(filePath))
        {
            Console.Write("Do you want to load the plan file? (Y/N) ");
            string input = Console.ReadLine();
            if (input == "Y" || input == "y")
            {
                load_plan_file();
                return;
            }
        }
        File.Create(filePath).Close();
        File.WriteAllText(filePath, "#####\n#####\n#####\n#####\n#####");
    }
    static void load_plan_file()
    {
        string[] planFile = File.ReadAllLines(filePath);
        if (planFile.Length < 1 || planFile.Length > 10)
        {
            message = "Out of the bounds exeption!";
            return;
        }
        wagonCount = planFile[0].Split('#').Length;
        if (wagonCount > 8)
        {
            wagonCount = 6;
            message = "Out of the bounds exeption!";
            return;
        }
        trainCount = planFile.Length;
        for (int i = 0; i < trainCount; i++)
        {
            string[] wagonData = planFile[i].Split('#');
            if (wagonData.Length != wagonCount)
            {
                message = "Wrong plan file format.";
                return;
            }
            for (int j = 0; j < wagonCount; j++)
            {
                if (!string.IsNullOrEmpty(wagonData[j]))
                {
                    if (wagonData[j].Split(';').Length != 2 || !int.TryParse(wagonData[j].Split(';')[1], out weights[i, j]))
                    {
                        message = "Wrong plan file format.";
                        return;
                    }
                    name[i, j] = wagonData[j].Split(';')[0];
                    is_encrypted[i, j] = false;
                }
            }
        }
        message = "Plan file loaded successfully.";
    }
    static void update_plan_file()
    {
        string[] planFile = new string[trainCount];
        for (int i = 0; i < trainCount; i++)
        {
            for (int j = 0; j < wagonCount; j++)
            {
                if (!string.IsNullOrEmpty(name[i, j])) planFile[i] += name[i, j] + ";" + weights[i, j];
                if (j != wagonCount - 1) planFile[i] += "#";
            }
        }
        File.WriteAllLines(filePath, planFile);
    }
    static (int, int) wagonPos(string wagon_pos)
    {
        int train = Convert.ToInt32(wagon_pos.Substring(1)) - 1;
        int wagon = Convert.ToInt32(wagon_pos.ToUpperInvariant()[0]) - 65;
        return (train, wagon);
    }
    static (string, string, int, int) splitData(string data)
    {
        string[] splittedData = data.Split(new[] { '+', '_' });
        string firstMaterial = splittedData[0], secondMaterial = splittedData[2];
        int firstWeight = Convert.ToInt32(splittedData[1]), secondWeight = Convert.ToInt32(splittedData[3]);
        return (firstMaterial, secondMaterial, firstWeight, secondWeight);
    }
    static void writeAt(string text, int x, int y)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(text);
    }
    static string capitilize(string text)
    {
        text = text.Trim();
        if (string.IsNullOrEmpty(text)) return "";
        int lettervalue = Convert.ToInt32(text[0]);
        string uppername;
        if (lettervalue > 96 && lettervalue < 123) uppername = Convert.ToChar(lettervalue - 32) + text.Substring(1);
        else uppername = text;
        return uppername;
    }
    static void display_menu()
    {
        for (int i = 0; i < trainCount; i++)
        {
            int line = 3 + 2 * i;
            writeAt($"<[{i + 1}]|", 3, line);
            for (int j = 0; j < wagonCount; j++)
            {
                writeAt(Convert.ToString(Convert.ToChar(65 + j)), 17 + j * 18, 0);
                writeAt("-", 17 + j * 18, 1);
                if (string.IsNullOrEmpty(name[i, j])) continue;
                string firstname, secondname = "", text;
                if (name[i, j].Contains("+")) (firstname, secondname, int firstnum, int secondnum) = splitData(name[i, j]);
                else firstname = name[i, j];
                firstname = firstname.Length > 4 ? firstname.Substring(0, 3) + "." : firstname;
                if (string.IsNullOrEmpty(secondname)) text = $"{firstname}({weights[i, j]})|";
                else
                {
                    secondname = secondname.Length > 4 ? secondname.Substring(0, 3) + "." : secondname;
                    text = $"{firstname}+{secondname}({weights[i, j]})|";
                }
                writeAt(text, 27 + j * 17 - text.Length, line);
            }
        }
    }
    static void seeDetails(string wagon_pos)
    {
        (int train, int wagon) = wagonPos(wagon_pos);
        if (string.IsNullOrEmpty(name[train, wagon])) message = "Selected wagon is empty!";
        else if (name[train, wagon].Contains("+"))
        {
            (string firstMaterial, string secondMaterial, int firstWeight, int secondWeight) = splitData(name[train, wagon]);
            message = $"This wagon has combined materials.\nNames of the materials: {firstMaterial}, {secondMaterial}\nWeights of the materials: {firstWeight} + {secondWeight} = {weights[train, wagon]} ton(s)";
        }
        else
        {
            message = $"Name of the material: {name[train, wagon]}\nWeight of the material: {weights[train, wagon]} ton(s)";
        }
    }
    static void loadWagon(string wagon_pos, string material_name = "Unknown", int weight = 10)
    {
        if(weight > 40)
        {
            message = "Load is too heavy!";
            return;
        }
        else if(weight <= 0)
        {
            message = "Invalid weight!";
            return;
        }
        (int train, int wagon) = wagonPos(wagon_pos);
        if (!string.IsNullOrEmpty(name[train, wagon]))
        {
            message = "Selected wagon is already occupied!";
            return;
        }
        if (string.IsNullOrWhiteSpace(material_name)) material_name = "Unknown";
        string capitilized_name = capitilize(material_name);
        name[train, wagon] = capitilized_name;
        weights[train, wagon] = weight;
        is_encrypted[train, wagon] = false;
        message = $"Successfully loaded {weight} tons of {capitilized_name} to wagon {wagon_pos}.";
    }
    static void unloadWagon(string wagon_pos)
    {
        (int train, int wagon) = wagonPos(wagon_pos);
        if (string.IsNullOrEmpty(name[train, wagon]))
        {
            message = "Selected wagon is already empty!";
            return;
        }
        message = $"Successfully unloaded {weights[train, wagon]} tons of {name[train, wagon]} from wagon {wagon_pos}.";
        name[train, wagon] = "";
        weights[train, wagon] = 0;
        is_encrypted[train, wagon] = false;
    }
    static void unloadAll()
    {
        int counter = 0;
        for (int train = 0; train < trainCount; train++)
        {
            for (int wagon = 0; wagon < wagonCount; wagon++)
            {
                if (string.IsNullOrEmpty(name[train, wagon])) counter++;
                else
                {
                    name[train, wagon] = "";
                    weights[train, wagon] = 0;
                    is_encrypted[train, wagon] = false;
                }
            }
        }
        if (counter == trainCount * wagonCount) message = "All wagons are already empty!";
        else message = "Successfully unloaded all wagons in the system.";
    }
    static bool copy_wagon(string source_pos, string dest_pos)
    {
        (int fromtrain, int fromwagon) = wagonPos(source_pos);
        (int totrain, int towagon) = wagonPos(dest_pos);
        if (string.IsNullOrEmpty(name[fromtrain, fromwagon]))
        {
            message = "Source wagon is empty!";
            return false;
        }
        if (!string.IsNullOrEmpty(name[totrain, towagon])) return true;
        name[totrain, towagon] = name[fromtrain, fromwagon];
        weights[totrain, towagon] = weights[fromtrain, fromwagon];
        is_encrypted[totrain, towagon] = is_encrypted[fromtrain, fromwagon];
        message = $"Successfully copied {weights[fromtrain, fromwagon]} tons of {name[fromtrain, fromwagon]} from wagon {source_pos} to wagon {dest_pos}.";
        return false;
    }
    static bool move_wagon(string source_pos, string dest_pos)
    {
        if (copy_wagon(source_pos, dest_pos)) return true;
        if (message == "Source wagon is empty!") return false;
        (int train, int wagon) = wagonPos(source_pos);
        name[train, wagon] = "";
        weights[train, wagon] = 0;
        is_encrypted[train, wagon] = false;
        message = $"Successfully moved material from wagon {source_pos} to wagon {dest_pos}.";
        return false;
    }
    static bool copy_train(int source_pos, int dest_pos)
    {
        if (source_pos < 1 || source_pos > trainCount || dest_pos < 1 || dest_pos > trainCount)
        {
            message = "Out of bounds exeption!";
            return true;
        }
        if (source_pos == dest_pos)
        {
            message = "Destination train is already occupied!";
            return true;
        }
        int occupied_count = 0;
        for (int i = 0; i < wagonCount; i++)
        {
            if (!string.IsNullOrEmpty(name[dest_pos - 1, i])) occupied_count++;
        }
        if (occupied_count != 0)
        {
            message = $"{occupied_count} wagon(s) is/are occupied in the destination train!";
            return true;
        }
        for (int i = 0; i < wagonCount; i++)
        {
            if (!string.IsNullOrEmpty(name[source_pos - 1, i])) occupied_count++;
        }
        if (occupied_count == 0)
        {
            message = "Source train is empty!";
            return true;
        }
        for (int i = 0; i < wagonCount; i++)
        {
            name[dest_pos - 1, i] = name[source_pos - 1, i];
            weights[dest_pos - 1, i] = weights[source_pos - 1, i];
            is_encrypted[dest_pos - 1, i] = is_encrypted[source_pos - 1, i];
        }
        message = $"Successfully copied train {source_pos} to train {dest_pos}.";
        return false;
    }
    static void move_train(int source_pos, int dest_pos)
    {
        if (copy_train(source_pos, dest_pos)) return;
        for (int i = 0; i < wagonCount; i++)
        {
            name[source_pos - 1, i] = "";
            weights[source_pos - 1, i] = 0;
            is_encrypted[source_pos - 1, i] = false;
        }
        message = $"Successfully moved train {source_pos} to train {dest_pos}.";
    }
    static void add_train(int train_no, string direction)
    {
        if (train_no < 1 || train_no > trainCount || trainCount >= 10 || (direction != "up" && direction != "down"))
        {
            message = "Out of the bounds exeption!";
            return;
        }
        trainCount++;
        int no = direction == "down" ? train_no : train_no - 1;
        for (int i = trainCount - 1; i > no; i--)
        {
            for (int j = 0; j < wagonCount; j++)
            {
                name[i, j] = name[i - 1, j];
                weights[i, j] = weights[i - 1, j];
                is_encrypted[i, j] = is_encrypted[i - 1, j];
            }
        }
        for (int i = 0; i < wagonCount; i++)
        {
            name[no, i] = "";
            weights[no, i] = 0;
            is_encrypted[no, i] = false;
        }
        message = direction == "down" ? $"Successfully added a train after the train {train_no}." : $"Successfully added a train before the train {train_no}.";
    }
    static void add_wagons(char wagon, string direction)
    {
        int wagon_pos = Convert.ToInt32(wagon) - 65;
        if (wagon_pos < 0 || wagon_pos >= wagonCount || wagonCount >= 8 || (direction != "right" && direction != "left"))
        {
            message = "Out of the bounds exeption!";
            return;
        }
        wagon_pos = direction == "right" ? wagon_pos + 1 : wagon_pos;
        wagonCount++;
        for (int j = 0; j < trainCount; j++)
        {
            for (int i = wagonCount - 1; i > wagon_pos; i--)
            {
                name[j, i] = name[j, i - 1];
                weights[j, i] = weights[j, i - 1];
                is_encrypted[j, i] = is_encrypted[j, i - 1];
            }
        }
        for (int i = 0; i < trainCount; i++)
        {
            name[i, wagon_pos] = "";
            weights[i, wagon_pos] = 0;
            is_encrypted[i, wagon_pos] = false;
        }
        message = direction == "right" ? $"Successfully added wagons after the {Convert.ToChar(65 + wagon_pos - 1)} wagons." : $"Successfully added wagons before the {Convert.ToChar(65 + wagon_pos)} wagons.";
    }
    static void remove_train(int train_no)
    {
        if (train_no < 1 || train_no > trainCount)
        {
            message = "Out of the bounds exeption!";
            return;
        }
        else if (trainCount <= 1)
        {
            message = "Only one train in the fleet plan!";
            return;
        }
        int occupied_count = 0;
        for (int i = 0; i < wagonCount; i++)
        {
            if (!string.IsNullOrEmpty(name[train_no - 1, i])) occupied_count++;
        }
        if (occupied_count > 0)
        {
            message = $"{occupied_count} wagon(s) is/are occupied in the train {train_no}!";
            return;
        }
        trainCount--;
        for (int i = train_no - 1; i < trainCount; i++)
        {
            for (int j = 0; j < wagonCount; j++)
            {
                name[i, j] = name[i + 1, j];
                weights[i, j] = weights[i + 1, j];
                is_encrypted[i, j] = is_encrypted[i + 1, j];
            }
        }
        for (int i = 0; i < wagonCount; i++)
        {
            name[trainCount, i] = "";
            weights[trainCount, i] = 0;
            is_encrypted[trainCount, i] = false;
        }
        message = $"Successfully removed train {train_no} from the fleet plan.";
    }
    static void remove_wagons(char wagon)
    {
        int wagon_pos = Convert.ToInt32(wagon) - 65;
        if (wagon_pos < 0 || wagon_pos >= wagonCount)
        {
            message = "Out of the bounds exeption!";
            return;
        }
        else if (wagonCount <= 1)
        {
            message = "Only one wagon letter in the fleet plan!";
            return;
        }
        int occupied_count = 0;
        for (int train = 0; train < trainCount; train++)
        {
            if (!string.IsNullOrEmpty(name[train, wagon_pos])) occupied_count++;
        }
        if (occupied_count > 0)
        {
            message = $"{occupied_count} wagon(s) is/are occupied in the {wagon} wagons!";
            return;
        }
        for (int train = 0; train < trainCount; train++)
        {
            for (int dest = wagon_pos; dest < wagonCount - 1; dest++)
            {
                name[train, dest] = name[train, dest + 1];
                weights[train, dest] = weights[train, dest + 1];
                is_encrypted[train, dest] = is_encrypted[train, dest + 1];
            }
            name[train, wagonCount - 1] = "";
            weights[train, wagonCount - 1] = 0;
            is_encrypted[train, wagonCount - 1] = false;
        }
        wagonCount--;
        message = $"Successfully removed {wagon} wagons from the fleet plan.";
    }
    static void combine_materials(string wagon_pos1, string wagon_pos2, string dest_pos)
    {
        (int train1, int wagon1) = wagonPos(wagon_pos1);
        (int train2, int wagon2) = wagonPos(wagon_pos2);
        (int dest_train, int dest_wagon) = wagonPos(dest_pos);
        if (train1 == train2 && wagon1 == wagon2)
        {
            message = "Same source wagons!";
            return;
        }
        if (string.IsNullOrEmpty(name[train1, wagon1]) || string.IsNullOrEmpty(name[train2, wagon2]))
        {
            message = "At least one source wagon is empty!";
            return;
        }
        if (name[train1, wagon1].Contains("+"))
        {
            (string firstMaterial, string secondMaterial, int firstWeight, int secondWeight) = splitData(name[train1, wagon1]);
            message = $"Cannot combine more than 2 materials! Wagon {wagon_pos1} has {firstMaterial}+{secondMaterial} in it.";
            return;
        }
        if (name[train2, wagon2].Contains("+"))
        {
            (string firstMaterial, string secondMaterial, int firstWeight, int secondWeight) = splitData(name[train2, wagon2]);
            message = $"Cannot combine more than 2 materials! Wagon {wagon_pos2} has {firstMaterial}+{secondMaterial} in it.";
            return;
        }
        if (weights[train1, wagon1] + weights[train2, wagon2] > 40)
        {
            message = "Combined materials are too heavy!";
            return;
        }
        if ((dest_train != train1 || dest_wagon != wagon1) && (dest_train != train2 || dest_wagon != wagon2) && !string.IsNullOrEmpty(name[dest_train, dest_wagon]))
        {
            message = "Destination wagon is already occupied!";
            return;
        }
        string answer = "";
        if (is_encrypted[train1, wagon1] || is_encrypted[train2, wagon2])
        {
            if (is_encrypted[train1, wagon1] != is_encrypted[train2, wagon2])
            {
                Console.Write("One source material is encrypted. Encrypt both materials and continue? (Y/N): ");
                answer = Console.ReadLine();
                if (answer == null || answer.Trim().ToLowerInvariant() != "y")
                {
                    message = "Combine operation cancelled.";
                    return;
                }
            }
            if (!is_encrypted[train1, wagon1]) encrypt(wagon_pos1, false);
            if (!is_encrypted[train2, wagon2]) encrypt(wagon_pos2, false);
            answer = "y";
            decrypt(wagon_pos1);
            decrypt(wagon_pos2);
        }
        if (name[train1, wagon1] == name[train2, wagon2])
        {
            name[dest_train, dest_wagon] = name[train1, wagon1];
            weights[dest_train, dest_wagon] = weights[train1, wagon1] + weights[train2, wagon2];
        }
        else
        {
            name[dest_train, dest_wagon] = $"{name[train1, wagon1]}_{weights[train1, wagon1]}+{name[train2, wagon2]}_{weights[train2, wagon2]}";
            weights[dest_train, dest_wagon] = weights[train1, wagon1] + weights[train2, wagon2];
        }
        is_encrypted[dest_train, dest_wagon] = is_encrypted[train1, wagon1] || is_encrypted[train2, wagon2];
        if (dest_train != train1 || dest_wagon != wagon1)
        {
            name[train1, wagon1] = "";
            weights[train1, wagon1] = 0;
            is_encrypted[train1, wagon1] = false;
        }
        if (dest_train != train2 || dest_wagon != wagon2)
        {
            name[train2, wagon2] = "";
            weights[train2, wagon2] = 0;
            is_encrypted[train2, wagon2] = false;
        }
        if (answer == "y") encrypt(dest_pos, false);
        message = $"Successfully combined materials from wagon {wagon_pos1} and wagon {wagon_pos2} into wagon {dest_pos} (Total: {weights[dest_train, dest_wagon]} tons).";
    }
    static void split_materials(string source_pos, string wagon_pos1, string wagon_pos2)
    {
        if (wagon_pos1 == wagon_pos2)
        {
            message = "Same destination wagons!";
            return;
        }
        (int source_train, int source_wagon) = wagonPos(source_pos);
        (int train1, int wagon1) = wagonPos(wagon_pos1);
        (int train2, int wagon2) = wagonPos(wagon_pos2);
        if (string.IsNullOrEmpty(name[source_train, source_wagon]))
        {
            message = "Source wagon is empty!";
            return;
        }
        if ((train1 != source_train || wagon1 != source_wagon) && !string.IsNullOrEmpty(name[train1, wagon1]) ||
            (train2 != source_train || wagon2 != source_wagon) && !string.IsNullOrEmpty(name[train2, wagon2]))
        {
            message = "Destination wagon is already occupied!";
            return;
        }
        if (weights[source_train, source_wagon] == 1)
        {
            message = "Material is not heavy enough to split!";
            return;
        }
        if (is_encrypted[source_train, source_wagon]) decrypt(source_pos);
        string firstMaterial, secondMaterial;
        int firstWeight, secondWeight;
        if (name[source_train, source_wagon].Contains("+"))
            (firstMaterial, secondMaterial, firstWeight, secondWeight) = splitData(name[source_train, source_wagon]);
        else
        {
            firstMaterial = name[source_train, source_wagon];
            secondMaterial = name[source_train, source_wagon];
            firstWeight = weights[source_train, source_wagon] / 2;
            secondWeight = weights[source_train, source_wagon] - firstWeight;
        }
        name[train1, wagon1] = firstMaterial;
        name[train2, wagon2] = secondMaterial;
        weights[train1, wagon1] = firstWeight;
        weights[train2, wagon2] = secondWeight;
        is_encrypted[train1, wagon1] = false;
        is_encrypted[train2, wagon2] = false;
        if ((train1 != source_train || wagon1 != source_wagon) && (train2 != source_train || wagon2 != source_wagon))
        {
            name[source_train, source_wagon] = "";
            weights[source_train, source_wagon] = 0;
            is_encrypted[source_train, source_wagon] = false;
        }
        message = $"Successfully split materials from wagon {source_pos} into wagon {wagon_pos1} ({firstWeight} tons) and wagon {wagon_pos2} ({secondWeight} tons).";
    }
    static void encrypt(string wagon_pos, bool is_decryption)
    {
        (int train, int wagon) = wagonPos(wagon_pos);
        if (string.IsNullOrEmpty(name[train, wagon]))
        {
            message = "Selected wagon is empty!";
            return;
        }
        if (is_encrypted[train, wagon] && !is_decryption)
        {
            message = "Material is already encrypted!";
            return;
        }
        string firstMaterial = name[train, wagon], secondMaterial = "", encrypted1 = "", encrypted2 = "";
        int firstWeight = weights[train, wagon], secondWeight = 0;
        if (name[train, wagon].Contains("+"))
            (firstMaterial, secondMaterial, firstWeight, secondWeight) = splitData(name[train, wagon]);
        int shift = (int)Math.Ceiling(firstWeight / 10.0);
        if (is_decryption) shift = -shift;
        for (int i = 0; i < firstMaterial.Length; i++)
        {
            if (firstMaterial[i] == '_' || firstMaterial[i] == '+' || char.IsDigit(firstMaterial[i]) || firstMaterial[i] == ' ')
                encrypted1 += firstMaterial[i];
            else
                encrypted1 += (char)(firstMaterial[i] + shift);
        }
        firstMaterial = encrypted1;
        if (secondWeight != 0)
        {
            shift = (int)Math.Ceiling(secondWeight / 10.0);
            if (is_decryption) shift = -shift;
            for (int i = 0; i < secondMaterial.Length; i++)
            {
                if (secondMaterial[i] == '_' || secondMaterial[i] == '+' || char.IsDigit(secondMaterial[i]) || secondMaterial[i] == ' ')
                    encrypted2 += secondMaterial[i];
                else
                    encrypted2 += (char)(secondMaterial[i] + shift);
            }
            firstMaterial = encrypted1 + "_" + firstWeight;
            secondMaterial = "+" + encrypted2 + "_" + secondWeight;
        }
        string function = is_decryption ? "decrypted" : "encrypted";
        message = $"Successfully {function} material in wagon {wagon_pos} from {name[train, wagon]} to {firstMaterial + secondMaterial}.";
        name[train, wagon] = firstMaterial + secondMaterial;
        is_encrypted[train, wagon] = !is_decryption;
    }
    static void decrypt(string wagon_pos)
    {
        (int train, int wagon) = wagonPos(wagon_pos);
        if (string.IsNullOrEmpty(name[train, wagon]))
        {
            message = "Selected wagon is empty!";
            return;
        }
        if (!is_encrypted[train, wagon])
        {
            message = "Material is not encrypted!";
            return;
        }
        encrypt(wagon_pos, true);
    }
    static void total_weight_material(string material_name)
    {
        string capitilized_name = capitilize(material_name);
        if (string.IsNullOrWhiteSpace(material_name))
        {
            message = "Missing input!";
            return;
        }
        int total = 0;
        for (int i = 0; i < trainCount; i++)
        {
            for (int j = 0; j < wagonCount; j++)
            {
                if (string.IsNullOrEmpty(name[i, j])) continue;
                if (is_encrypted[i, j])
                {
                    decrypt($"{Convert.ToChar(65 + j)}{i + 1}");
                    if (name[i, j] == capitilized_name) total += weights[i, j];
                    else if (name[i, j].Contains("+"))
                    {
                        int start = name[i, j].IndexOf(capitilized_name);
                        int end = start + capitilized_name.Length;
                        int plus = name[i, j].IndexOf('+');
                        if (start == 0 && end == name[i, j].IndexOf('_')) total += Convert.ToInt32(name[i, j].Substring(end + 1, plus - end - 1));
                        else if (start == plus + 1 && end == name[i, j].IndexOf('_', plus + 1)) total += Convert.ToInt32(name[i, j].Substring(end + 1));
                    }
                    encrypt($"{Convert.ToChar(65 + j)}{i + 1}", false);
                }
                else if (name[i, j] == capitilized_name) total += weights[i, j];
                else if (name[i, j].Contains("+"))
                {
                    int start = name[i, j].IndexOf(capitilized_name);
                    int end = start + capitilized_name.Length;
                    int plus = name[i, j].IndexOf('+');
                    if (start == 0 && end == name[i, j].IndexOf('_')) total += Convert.ToInt32(name[i, j].Substring(end + 1, plus - end - 1));
                    else if (start == plus + 1 && end == name[i, j].IndexOf('_', plus + 1)) total += Convert.ToInt32(name[i, j].Substring(end + 1));
                }
            }
        }
        if (total == 0) message = $"Material {capitilized_name} was not found in the fleet plan (Total weight: 0 tons).";
        else message = $"Total weight of {capitilized_name} in the fleet plan is {total} tons.";
    }
    static void replace_names(string oldname, string newname)
    {
        if (string.IsNullOrWhiteSpace(oldname) || string.IsNullOrWhiteSpace(newname))
        {
            message = "Missing input!";
            return;
        }
        string cap_old_name = capitilize(oldname), cap_new_name = capitilize(newname);
        int updated = 0;
        for (int i = 0; i < trainCount; i++)
        {
            for (int j = 0; j < wagonCount; j++)
            {
                if (string.IsNullOrEmpty(name[i, j])) continue;
                if (is_encrypted[i, j])
                {
                    decrypt($"{Convert.ToChar(65 + j)}{i + 1}");
                    if (name[i, j].Contains(cap_old_name)) updated++;
                    name[i, j] = name[i, j].Replace(cap_old_name, cap_new_name);
                    encrypt($"{Convert.ToChar(65 + j)}{i + 1}", false);
                }
                else
                {
                    if (name[i, j].Contains(cap_old_name)) updated++;
                    name[i, j] = name[i, j].Replace(cap_old_name, cap_new_name);
                }
            }
        }
        if (updated == 0) message = $"Material {cap_old_name} was not found in the fleet plan (0 wagons updated).";
        else message = $"Successfully replaced all occurrences of {cap_old_name} with {cap_new_name} ({updated} wagons updated).";
    }
    static void Main(string[] args)
    {
        Console.Clear();
        check_plan_file();
        while (true)
        {
            Console.Clear();
            display_menu();
            writeAt(message, 0, 5 + trainCount * 2);
            writeAt("> ", 3, 3 + trainCount * 2);
            string input = Console.ReadLine();
            if (input == null)
            {
                update_plan_file();
                return;
            }
            message = "";
            if (input.Split('(').Length == 1)
            {
                message = "You have entered an invalid input. Please try again.";
                continue;
            }
            else if (!(input.Contains(')')))
            {
                message = "Please check that close the parantheses.";
                continue;
            }
            string function = input.Split('(')[0].Trim().ToLowerInvariant();
            input = input.Replace(")", "").Split('(')[1].Trim().Replace(", ", ",").Replace(" ,", ",");
            string[] inputs = input.ToLowerInvariant().Split(',');
            try
            {
                switch (function)
                {
                    case "seedetails":
                        if (inputs.Length == 1 && inputs[0] != "") seeDetails(inputs[0]);
                        else message = "Missing input!";
                        break;
                    case "loadwagon":
                        if (inputs.Length == 1) message = "Missing load info!";
                        else if (inputs.Length == 2 && int.TryParse(inputs[1], out int converted_input))
                            loadWagon(inputs[0], weight: converted_input);
                        else if (inputs.Length == 2)
                            loadWagon(inputs[0], inputs[1]);
                        else if (inputs.Length == 3)
                            loadWagon(inputs[0], inputs[1], Convert.ToInt32(inputs[2]));
                        else message = "Missing load info!";
                        break;
                    case "unloadwagon":
                        if (inputs.Length == 1 && inputs[0] != "") unloadWagon(inputs[0]);
                        else message = "Missing input!";
                        break;
                    case "unloadall":
                        if (inputs.Length == 1 && inputs[0] == "") unloadAll();
                        else message = "Missing input!";
                        break;
                    case "addtrain":
                        if (inputs.Length == 2) add_train(Convert.ToInt32(inputs[0]), inputs[1]);
                        else message = "Missing input!";
                        break;
                    case "addwagons":
                        if (inputs.Length == 2) add_wagons(Convert.ToChar(inputs[0].ToUpperInvariant()), inputs[1]);
                        else message = "Missing input!";
                        break;
                    case "removetrain":
                        if (inputs.Length == 1 && inputs[0] != "") remove_train(Convert.ToInt32(inputs[0]));
                        else message = "Missing input!";
                        break;
                    case "removewagons":
                        if (inputs.Length == 1 && inputs[0] != "") remove_wagons(Convert.ToChar(inputs[0].ToUpperInvariant()));
                        else message = "Missing input!";
                        break;
                    case "copywagon":
                        if (inputs.Length == 2 && copy_wagon(inputs[0], inputs[1])) message = "Destination wagon is already occupied!";
                        else if (inputs.Length != 2) message = "Missing input!";
                        break;
                    case "movewagon":
                        if (inputs.Length == 2 && move_wagon(inputs[0], inputs[1])) message = "Destination wagon is already occupied!";
                        else if (inputs.Length != 2) message = "Missing input!";
                        break;
                    case "copytrain":
                        if (inputs.Length == 2) copy_train(Convert.ToInt32(inputs[0]), Convert.ToInt32(inputs[1]));
                        else message = "Missing input!";
                        break;
                    case "movetrain":
                        if (inputs.Length == 2) move_train(Convert.ToInt32(inputs[0]), Convert.ToInt32(inputs[1]));
                        else message = "Missing input!";
                        break;
                    case "combinematerials":
                        if (inputs.Length == 3) combine_materials(inputs[0], inputs[1], inputs[2]);
                        else message = "Missing input!";
                        break;
                    case "splitmaterials":
                        if (inputs.Length == 3) split_materials(inputs[0], inputs[1], inputs[2]);
                        else message = "Missing input!";
                        break;
                    case "encrypt":
                        if (inputs.Length == 1 && inputs[0] != "") encrypt(inputs[0], false);
                        else message = "Missing input!";
                        break;
                    case "decrypt":
                        if (inputs.Length == 1 && inputs[0] != "") decrypt(inputs[0]);
                        else message = "Missing input!";
                        break;
                    case "totalweightmaterial":
                        if (inputs.Length == 1 && inputs[0] != "") total_weight_material(inputs[0]);
                        else message = "Missing input!";
                        break;
                    case "replacenames":
                        if (inputs.Length == 2) replace_names(inputs[0], inputs[1]);
                        else message = "Missing input!";
                        break;
                    case "exit":
                        if (inputs.Length == 1 && inputs[0] == "")
                        {
                            update_plan_file();
                            return;
                        }
                        message = "Missing input!";
                        break;
                    default:
                        message = "You have entered an invalid function name.";
                        break;
                }
            }
            catch (IndexOutOfRangeException)
            {
                message = "Out of bounds exeption!";
            }
            catch (ArgumentOutOfRangeException)
            {
                message = "Missing input!";
            }
            catch (FormatException)
            {
                message = "Wrong input type.";
            }
            update_plan_file();
        }
    }
}