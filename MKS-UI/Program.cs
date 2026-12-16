using Mono.Cecil;
using Mono.Cecil.Cil;
using static Mono.Cecil.Cil.OpCodes;
string w=args[0];
var resolver=new DefaultAssemblyResolver();
foreach(var dir in new[]{"KSP_x64_Data/Managed","GameData/000_USITools","GameData/UmbraSpaceIndustries/MKS","GameData/UmbraSpaceIndustries/LifeSupport",w+"/original"}) resolver.AddSearchDirectory(Path.GetFullPath(dir));
var rp=new ReaderParameters{AssemblyResolver=resolver};
var ksp=AssemblyDefinition.ReadAssembly("KSP_x64_Data/Managed/Assembly-CSharp.dll",rp).MainModule;
foreach(var t in ksp.GetTypes().Where(t=>t.Name=="ExperienceTrait")) Console.WriteLine(string.Join(",", t.Properties.Select(p=>p.Name)));
var lib=ksp.GetType("PartResourceLibrary");
var def=ksp.GetType("PartResourceDefinition");
var trait=ksp.GetTypes().Single(t=>t.Name=="ExperienceTrait");
foreach(var file in new[]{"KolonyTools","USITools"}){
var a=AssemblyDefinition.ReadAssembly(w+"/original/"+file+".dll",rp);
var mod=a.MainModule;
var dict=File.ReadAllLines(w+"/"+file+".tsv").Select(l=>l.Replace("\\n","\n").Split('\t')).ToDictionary(x=>x[0],x=>x[1]);
var seen=new HashSet<string>();
int hits=0,sites=0;
string Translate(string val){
 if(dict.TryGetValue(val,out var text)){seen.Add(val); hits++; return text;}
 return val;
}
void Attr(ICustomAttributeProvider obj){
 foreach(var ca in obj.CustomAttributes.Where(c=>c.AttributeType.Name.StartsWith("KSP")||c.AttributeType.Name.EndsWith("ParameterUI"))){
  var args0=ca.ConstructorArguments;
  for(int j=0;j<args0.Count;j++)if(args0[j].Value is string s&&dict.ContainsKey(s))args0[j]=new CustomAttributeArgument(args0[j].Type,Translate(s));
  foreach(var set in new[]{ca.Fields,ca.Properties})
   for(int j=0;j<set.Count;j++){
    var arg=set[j];
    if((arg.Name is "guiName" or "groupDisplayName" or "toolTip" or "guiActiveName" or "guiInactiveName")&&arg.Argument.Value is string str&&dict.ContainsKey(str))
     set[j]=new CustomAttributeNamedArgument(arg.Name,new CustomAttributeArgument(arg.Argument.Type,Translate(str)));
   }
 }
}
var oldTypes=mod.GetTypes().ToArray();
var helper=new TypeDefinition("LocalZh",file+"Display",TypeAttributes.Abstract|TypeAttributes.Sealed|TypeAttributes.NotPublic,mod.TypeSystem.Object);
mod.Types.Add(helper);
var strType=mod.TypeSystem.String;
MethodDefinition Fn(string id,TypeReference tt){
 var fn=new MethodDefinition(id,MethodAttributes.Static|MethodAttributes.Assembly,tt);
 fn.Parameters.Add(new ParameterDefinition(tt)); helper.Methods.Add(fn);return fn;
}
var res=Fn("ResourceLabel",strType);
var il=res.Body.GetILProcessor();
var miss=Instruction.Create(Pop);
var disp=mod.ImportReference(def.Properties.Single(p=>p.Name=="displayName").GetMethod);
il.Emit(Call,mod.ImportReference(lib.Properties.Single(p=>p.Name=="Instance").GetMethod));
il.Emit(Dup);il.Emit(Brfalse,miss);
il.Emit(Ldarg_0);il.Emit(Callvirt,mod.ImportReference(lib.Methods.Single(m=>m.Name=="GetDefinition"&&m.Parameters[0].ParameterType.FullName=="System.String")));
il.Emit(Dup);il.Emit(Brfalse,miss);il.Emit(Callvirt,disp);
il.Emit(Dup);il.Emit(Brfalse,miss);il.Emit(Ret);il.Append(miss);il.Emit(Ldarg_0);il.Emit(Ret);
var boost=Fn("EfficiencyLabel",strType);
var tagGen=boost.Body.GetILProcessor();
var equals=mod.GetMemberReferences().OfType<MethodReference>().First(r=>r.DeclaringType.FullName=="System.String"&&r.Name=="op_Equality");
foreach(var pair in new[]{("Workshop","车间"),("Smelter","冶炼炉"),("Crusher","粉碎机"),("Greenhouse","温室")}){
 var skip=Instruction.Create(Nop);
 tagGen.Emit(Ldarg_0);tagGen.Emit(Ldstr,pair.Item1);tagGen.Emit(Call,equals);tagGen.Emit(Brfalse,skip);
 tagGen.Emit(Ldstr,pair.Item2);tagGen.Emit(Ret);tagGen.Append(skip);
}
tagGen.Emit(Ldarg_0);tagGen.Emit(Ret);
MethodDefinition names=null;
if(file=="KolonyTools"){
 names=Fn("ProfessionLabels",new ArrayType(strType));var gen=names.Body.GetILProcessor();
 var dictNames=File.ReadAllLines(w+"/names.tsv").Select(l=>l.Split('\t')).ToDictionary(x=>x[0],x=>x[1]);
 var jobs=oldTypes.Single(t=>t.Name=="CustomAstronautComplexUI").Methods.Single(m=>m.Name=="Awake").Body.Instructions.Where(x=>x.OpCode==Ldstr && dictNames.ContainsKey((string)x.Operand)).Select(x=>dictNames[(string)x.Operand]).ToArray();
 if(jobs.Length!=13)throw new Exception(string.Join(",",jobs));
 Console.WriteLine(string.Join(",",jobs));
 foreach(int count in new[]{3,13}){
 var skip=Instruction.Create(Nop);gen.Emit(Ldarg_0);gen.Emit(Ldlen);gen.Emit(Conv_I4);gen.Emit(Ldc_I4,count);gen.Emit(Bne_Un,skip);
 gen.Emit(Ldc_I4,count);gen.Emit(Newarr,strType);
 for(int j=0;j<count;j++){gen.Emit(Dup);gen.Emit(Ldc_I4,j);gen.Emit(Ldstr,jobs[j]);gen.Emit(Stelem_Ref);}
 gen.Emit(Ret);gen.Append(skip);
 }
 gen.Emit(Ldarg_0);gen.Emit(Ret);
}
foreach(var ty in oldTypes){
 foreach(var f in ty.Fields)Attr(f);
 foreach(var m in ty.Methods){
 Attr(m);if(!m.HasBody)continue;
 string id=ty.Name+"."+m.Name;bool expand=false;
 foreach(var i in m.Body.Instructions.ToArray()){
  if(i.OpCode==Ldstr&&i.Operand is string v){
   if(id=="ModulePowerCoupler.Update"&&v=="s")i.Operand="";
   else if(m.Name!="get_Section" && !(m.IsConstructor && (v is "Deploy" or "Inflate")))i.Operand=Translate(v);
  }
  if(i.Operand is not MemberReference r)continue;
  if(id=="CustomAstronautComplexUI.dCheck"&&r.Name=="get_Title"&&r.DeclaringType?.Name=="ExperienceTrait"){
   i.Operand=mod.ImportReference(trait.Properties.Single(p=>p.Name=="TypeName").GetMethod);sites++;continue;
  }
  if((id=="OrbitalLogisticsGui_CreateTransfer.DrawWindowContents"||id=="OrbitalLogisticsGui_ReviewTransfer.DrawWindowContents")&&r.Name=="get_name"&&r.DeclaringType?.Name=="PartResourceDefinition"){
   i.Operand=disp;sites++;continue;
  }
  bool career=id=="CustomAstronautComplexUI.OnGUI"&&r.Name=="_recruitableKolonists"&&i.OpCode==Ldfld&&i.Next.OpCode==Ldc_I4_4;
  bool label=(r.Name=="get_ResourceName"&&(id is "KolonyInventory.Display" or "ManualLocalLogistics.displayAndRun" or "KolonizationMonitor.ShowPlanetaryLogistics"))
   ||(id=="OrbitalLogisticsGui_CreateTransfer.DrawWindowContents"&&r.DeclaringType?.Name=="OrbitalLogisticsResource"&&r.Name=="get_Name")
   ||(r.Name=="ResourceName"&&r.DeclaringType?.Name=="ResourceRatio"&&((id=="USI_SwappableBay.CheckResources"&&i.Next.OpCode==Stelem_Ref)||(id=="AbstractSwapOption.GetInfo"&&(i.Next.Operand as MemberReference)?.Name=="Append")||(id=="AbstractDeployModule.GetInfo"&&(i.Next.Operand as MemberReference)?.Name=="AppendFormat")));
  bool tag=(id=="MKSModule.GetInfo"&&r.Name=="get_Item"&&r.DeclaringType.FullName.Contains("System.String"))||
   (id=="USI_EfficiencyBoosterSwapOption.GetInfo"&&r.Name=="EfficiencyTag"&&(i.Next.Operand as MemberReference)?.Name!="IsNullOrEmpty");
  if(career||label||tag){m.Body.GetILProcessor().InsertAfter(i,Instruction.Create(Call,career?names:tag?boost:res));sites++;expand=true;}
 }
 if(expand)foreach(var op in m.Body.Instructions.Where(x=>x.OpCode.OperandType==OperandType.ShortInlineBrTarget)){
  var wide=op.OpCode.Name.Replace(".s","");
  op.OpCode=typeof(OpCodes).GetFields().Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)).Single(c=>c.Name==wide);
 }
 }
}
Console.WriteLine($"{file}: {hits} substitutions, {sites} sites. Missing: "+string.Join("|",dict.Keys.Except(seen)));
if(sites!=(file=="KolonyTools"?12:6))throw new Exception("Unexpected UI targets");
var path=w+"/stage/"+file+".dll";
a.Write(path);var check=AssemblyDefinition.ReadAssembly(path,rp);
foreach(var t in check.MainModule.GetTypes())foreach(var m in t.Methods.Where(mm=>mm.HasBody))foreach(var op in m.Body.Instructions)if(op.OpCode.OperandType is OperandType.InlineBrTarget or OperandType.ShortInlineBrTarget && op.Operand==null)throw new Exception("bad branch");
}




