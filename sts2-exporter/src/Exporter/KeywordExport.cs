using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using BaseLib.Utils.Patching;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes;

namespace STS2Export.Exporter;

public class KeywordExport: ItemExport, IImageExport {    
    [JsonInclude][JsonPropertyName("id")]
    public string ID;
    [JsonInclude][JsonPropertyName("name")]
    public string Title;
    [JsonInclude][JsonPropertyName("description")]
    public string Description;
    [JsonInclude][JsonPropertyName("type")]
    public string Type = "Keyword";
    private Func<IHoverTip> func;
    private DynamicVar dynamicVar;
    [JsonIgnore]
    private readonly Texture2D icon;
    [JsonInclude][JsonPropertyName("hasIcon")]
    public bool HasIcon => icon is not null;

    public KeywordExport(HoverTip hoverTip) {
        Assembly = hoverTip.GetType().Assembly;
        Title = hoverTip.Title;
        Description = StripBBCodeTags(hoverTip.Description.Replace("98765", "N"), "colorless");;
        ID = hoverTip.Id;
        icon = hoverTip.Icon;
    }

    public KeywordExport(HoverTip hoverTip, object obj) : this(hoverTip, obj.GetType()) {}
    public KeywordExport(HoverTip hoverTip, Type type) : this(hoverTip) {
        Assembly = type.Assembly;
    }


    public KeywordExport(CardKeyword cardKeyword) : this((HoverTip)HoverTipFactory.FromKeyword(cardKeyword), typeof(CardKeyword)) {}
    public KeywordExport(CardKeyword cardKeyword, Type type) : this((HoverTip)HoverTipFactory.FromKeyword(cardKeyword), type) {}

    public KeywordExport(PowerModel power) : this(power.DumbHoverTip, power) { 
        icon = power.BigIcon;
        Type = power.Type == MegaCrit.Sts2.Core.Entities.Powers.PowerType.None ? "Power" : power.Type.ToString();
    }

    public KeywordExport(OrbModel orb) : this(orb.DumbHoverTip, orb) { 
        Type = "Orb";
    }

    public static KeywordExport FromDynamicVar(Type type)
    {
        var dyn = (DynamicVar)Activator.CreateInstance(type, 98765m);
        var tipGetter = DynamicVarExtensions.DynamicVarTips.Get(dyn);
        if (tipGetter == null) return null;
        return new((HoverTip)tipGetter(dyn), type);
    }

    public KeywordExport(Func<IHoverTip> func, DynamicVar dynamicVar)
    {
        this.func = func;
        this.dynamicVar = dynamicVar;
    }

    public ViewportManager.DrawRequest[] ExportImg(ExportConfig config) => HasIcon ? [new((Vector2I)icon.GetSize(), $"keywords/{ID}", node => node.DrawTexture(icon, Vector2.Zero))] : [];
    
    public static List<KeywordExport> FindAll() => [
        ..Enum.GetValues<CardKeyword>().Select(static e => new KeywordExport(e)),
        ..GetCustomEnums.GetEnumsOfType<CardKeyword>().Select(static e => new KeywordExport((CardKeyword)e.GetValue(null), e.DeclaringType)),
        ..Enum.GetValues<StaticHoverTip>().Where(static e => !e.ToString().EndsWith("Dynamic")).Select(static e => new KeywordExport((HoverTip)HoverTipFactory.Static(e))),
        ..GetCustomEnums.GetEnumsOfType<StaticHoverTip>().Select(static e => new KeywordExport((HoverTip)HoverTipFactory.Static((StaticHoverTip)e.GetValue(null)), e.DeclaringType)),
        ..ModelDb.AllPowers.Select(static p => new KeywordExport(p)),
        ..OrbModel._validOrbs.Select(static o => new KeywordExport(ModelDb.GetById<OrbModel>(o))),
        ..CustomOrbModel.RegisteredOrbs.Select(static o => new KeywordExport(o)),
        ..ModManager.Mods.Where(m => m.assemblies != null).SelectMany(static m => m.assemblies.SelectMany(m => m.GetTypes()).Where(t => t.IsAssignableTo(typeof(DynamicVar)) && t.GetConstructors().Any(c => c.GetParameters() is ParameterInfo[] parameters && parameters.Length == 1 && parameters[0].ParameterType == typeof(decimal) && !c.ContainsGenericParameters)).Select(static v => FromDynamicVar(v)).Where(i => i != null)),
    ];
}

[HarmonyPatch(typeof(GenEnumValues), nameof(GenEnumValues.FindAndGenerate))]
public class GetCustomEnums {
    private static readonly Dictionary<Type, List<FieldInfo>> Enums = [];

    public static List<FieldInfo> GetEnumsOfType<T>() => Enums.TryGetValue(typeof(T), out var list) ? list : [];

    static void Store(FieldInfo field) {
        if (field.DeclaringType == null) return;
        if (!Enums.TryGetValue(field.FieldType, out var list)) {
            list = [];
            Enums[field.FieldType] = list;
        }
        list.Add(field);
    }

    static List<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) => new InstructionPatcher(instructions)
        .Match(new InstructionMatcher()
            .call(AccessTools.Method(typeof(CustomEnums), nameof(CustomEnums.GenerateKey), [typeof(FieldInfo)]))
        )
        .Step(1)
        .Insert([
            CodeInstruction.LoadLocal(10),
            CodeInstruction.Call(typeof(GetCustomEnums), nameof(Store)),
        ]);
}