// DAY2 PART1
// Dictionary<char, Dictionary<char, int>> distances = new()
// {
//     {'r', new(){
//         {'r',6},{'v',5},{'b',4},{'g',3},{'y',2},{'o',1}
//     }},
//     {'o', new(){
//         {'o',6},{'r',5},{'v',4},{'b',3},{'g',2},{'y',1}
//     }},
//     {'y', new(){
//         {'y',6},{'o',5},{'r',4},{'v',3},{'b',2},{'g',1}
//     }},
//     {'g', new(){
//         {'g',6},{'y',5},{'o',4},{'r',3},{'v',2},{'b',1}
//     }},
//     {'b', new(){
//         {'b',6},{'g',5},{'y',4},{'o',3},{'r',2},{'v',1}
//     }},
//     {'v', new(){
//         {'v',6},{'b',5},{'g',4},{'y',3},{'o',2},{'r',1}
//     }},
// };



// string objective = "ryvgrvvyoovvoyygyrvogorovroogoyoryyyrgvovrvoyovgovovorygvggooogrryvygrvggrgroyvvgvoyororooyroorroygvvrrryyyvgvvooyvvyvgrgogoorrvvgvyvooyvgrvovoygrryroovoogvrgyyogrryyyoovvoyyyyyvyovvooyvvoyggyoooryyryoyoyryygrovoovrooyrgogorovvrovgrvyoorvoyyovyoyroorrrvgvogyyoovoovgryrgoogovrgvoyvvoorvoovvrgyroogrovoyooyvrvgryorgyoogyvgrryggrggrvovovvroygovgyvororvgrgyroorvgvyrgvoorryroyoygovovygoorryyoooggoooyoygvgvrgooovoyovoryvrorrorgygyrgogyrgggyyooovvygoyogvvoogrgoorrovvovovggvroyrvgvvvooyvovrooyroorvyyyyoygoyooogyogvvoygyrvrrroyrvoooooryovvyryovoyvgvrroooyvvvgyrgoooyooogrrorvroyyvroyvogvyvyorovooyroyrogoooryryyrrogogrgorrgrovyoyovvvvygovovovvrogggvvovrogoyvvorooyyryvoyvvrgooyvvvygrvrggvrorogvvovoorvyyvoogrgoroorvoorgvyryorvgggvyyogogyooovgrvvoovyyrrryryyroovyryvryovrgrorvrvvogoovoryoyoyrvvoorgyogvvvgogyrrvgrrvoogyrgggorvoorovrvyovyroroyoygyoyroyovyyvogoyygryvorgroyyygryvryrgrygvggvggryyyoovvyovyyygyorvvyyyorvgrrvrvyrvooooryooooogogvyrgvvggyrogovorryvvoyoorrvryyyrooroooogrogryvvvgggr";
// // string objective = "vrvbvg";
// int sum = 0;

// char current = 'r';
// for (int i = 0; i < objective.Length; i++)
// {
//     var dict = distances[current];

//     var distance = dict[objective[i]];

//     sum += distance;

//     current = objective[i];
// }

// Console.WriteLine(sum);

//part 2
Dictionary<char, Dictionary<char, int>> distances = new()
{
    {'r', new(){
        {'r',6},{'v',5},{'b',4},{'g',3},{'y',2},{'o',1}
    }},
    {'o', new(){
        {'o',6},{'r',5},{'v',4},{'b',3},{'g',2},{'y',1}
    }},
    {'y', new(){
        {'y',6},{'o',5},{'r',4},{'v',3},{'b',2},{'g',1}
    }},
    {'g', new(){
        {'g',6},{'y',5},{'o',4},{'r',3},{'v',2},{'b',1}
    }},
    {'b', new(){
        {'b',6},{'g',5},{'y',4},{'o',3},{'r',2},{'v',1}
    }},
    {'v', new(){
        {'v',6},{'b',5},{'g',4},{'y',3},{'o',2},{'r',1}
    }},
};



string path = "ryvgovvyoovvoyygyrvogorovroogoyoryyyrgvovrvoyovgovovorygvggooogrryvygrvggrgroyvvgvoyororooyroorroygvvrrryyyvgvvooyvvyvgrgogoorrvvgvyvooyvgrvovoygrryroovoogvrgyyogrryyyoovvoyyyyyvyovvooyvvoyggyoooryyryoyoyryygrovoovrooyrgogorovvrovgrvyoorvoyyovyoyroorrrvgvogyyoovoovgryrgoogovrgvoyvvoorvoovvrgyroogrovoyooyvrvgryorgyoogyvgrryggrggrvovovvroygovgyvororvgrgyroorvgvyrgvoorryroyoygovovygoorryyoooggoooyoygvgvrgooovoyovoryvrorrorgygyrgogyrgggyyooovvygoyogvvoogrgoorrovvovovggvroyrvgvvvooyvovrooyroorvyyyyoygoyooogyogvvoygyrvrrroyrvoooooryovvyryovoyvgvrroooyvvvgyrgoooyooogrrorvroyyvroyvogvyvyorovooyroyrogoooryryyrrogogrgorrgrovyoyovvvvygovovovvrogggvvovrogoyvvorooyyryvoyvvrgooyvvvygrvrggvrorogvvovoorvyyvoogrgoroorvoorgvyryorvgggvyyogogyooovgrvvoovyyrrryryyroovyryvryovrgrorvrvvogoovoryoyoyrvvoorgyogvvvgogyrrvgrrvoogyrgggorvoorovrvyovyroroyoygyoyroyovyyvogoyygryvorgroyyygryvryrgrygvggvggryyyoovvyovyyygyorvvyyyorvgrrvrvyrvooooryooooogogvyrgvvggyrogovorryvvoyoorrvryyyrooroooogrogryvvvgggr";
var pathArr = path.ToCharArray();

int sum = 0;

char current = 'r';


int c = 0;

char[] order = ['r', 'v', 'b', 'g', 'y', 'o'];
int orderc = 0;

while (c < pathArr.Length)
{
    if (pathArr[c] == order[orderc])
    {
        c++;
        continue;
    }

    int found = 0;
    for (int i = c; i < pathArr.Length; i++)
    {
        if (pathArr[i] == order[orderc])
        {
            found = i;
        }
    }

    if (found != 0)
    {
        var temp = pathArr[found];

        pathArr[found] = pathArr[c];
        pathArr[c] = temp;
        c++;
        continue;
    }
    else
    {
        orderc++;
    }

}

Console.WriteLine(string.Join("", pathArr));


for (int i = 0; i < pathArr.Length; i++)
{
    var dict = distances[current];

    var distance = dict[pathArr[i]];

    sum += distance;

    current = pathArr[i];
}

Console.WriteLine(sum);



