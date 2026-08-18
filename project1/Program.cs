int notas = 5;

int sophia1 = 93;
int sophia2 = 87;
int sophia3 = 98;
int sophia4 = 95;
int sophia5 = 100;

int nicolas1 = 80;
int nicolas2 = 83;
int nicolas3 = 82;
int nicolas4 = 88;
int nicolas5 = 85;

int zahirah1 = 84;
int zahirah2 = 96;
int zahirah3 = 73;
int zahirah4 = 85;
int zahirah5 = 79;

int jeong1 = 90;
int jeong2 = 92;
int jeong3 = 98;
int jeong4 = 100;
int jeong5 = 97;

int sophiaTotal = sophia1 + sophia2 + sophia3 + sophia4 + sophia5;
int nicolasTotal = nicolas1 + nicolas2 + nicolas3 + nicolas4 + nicolas5;
int zahirahTotal = zahirah1 + zahirah2 + zahirah3 + zahirah4 + zahirah5;
int jeongTotal = jeong1 + jeong2 + jeong3 + jeong4 + jeong5;    

decimal sophiamedia = (decimal) sophiaTotal / notas;
decimal nicolasmedia = (decimal) nicolasTotal / notas;
decimal zahirahmedia = (decimal) zahirahTotal / notas;
decimal jeongmedia = (decimal) jeongTotal / notas;

Console.WriteLine("Estudante\t\tNota\n");
Console.WriteLine("Media de Sophia: \t\t" + sophiamedia + " A" );
Console.WriteLine("Media de Nicolas: \t\t" + nicolasmedia + " B" );
Console.WriteLine("Media de Zahirah: \t\t" + zahirahmedia + " B" );
Console.WriteLine("Media de Jeong: \t\t" + jeongmedia + " A " );
