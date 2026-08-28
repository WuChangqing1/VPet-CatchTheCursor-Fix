using Mono.Cecil;

if (args.Length != 2)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("VPetApiPatcher <input.dll> <output.dll>");
    return 1;
}

string input = Path.GetFullPath(args[0]);
string output = Path.GetFullPath(args[1]);

if (!File.Exists(input))
{
    Console.Error.WriteLine($"Input DLL not found: {input}");
    return 2;
}

Console.WriteLine($"Input : {input}");
Console.WriteLine($"Output: {output}");
Console.WriteLine();

var readerParameters = new ReaderParameters
{
    InMemory = true,
    ReadSymbols = false
};

using var assembly = AssemblyDefinition.ReadAssembly(
    input,
    readerParameters
);

int patchedCount = 0;

foreach (ModuleDefinition module in assembly.Modules)
{
    foreach (MemberReference member in module.GetMemberReferences())
    {
        // 只修改 VPet 的 IController，避免误改 DLL 中其他同名成员
        if (member.DeclaringType.FullName != "VPet_Simulator.Core.IController")
            continue;

        if (member.Name == "get_RePostionActive")
        {
            Console.WriteLine($"PATCH GET:");
            Console.WriteLine($"  {member.FullName}");

            member.Name = "get_RePositionActive";
            patchedCount++;
        }
        else if (member.Name == "set_RePostionActive")
        {
            Console.WriteLine($"PATCH SET:");
            Console.WriteLine($"  {member.FullName}");

            member.Name = "set_RePositionActive";
            patchedCount++;
        }
    }
}

Console.WriteLine();
Console.WriteLine($"Patched member references: {patchedCount}");

if (patchedCount != 2)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine(
        $"ERROR: Expected exactly 2 references, but found {patchedCount}."
    );

    Console.Error.WriteLine(
        "The output DLL will NOT be written."
    );

    return 3;
}

Directory.CreateDirectory(
    Path.GetDirectoryName(output)!
);

assembly.Write(output);

Console.WriteLine();
Console.WriteLine("Patched DLL written successfully.");

return 0;