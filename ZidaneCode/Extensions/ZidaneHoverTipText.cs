using System.Collections.Generic;
using System.Globalization;
using Godot;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneHoverTipText
{
    public const string CritChanceToken = "%CRIT_CHANCE%";
    public const string CritDamageToken = "%CRIT_DAMAGE%";
    public const string MaxGilToken = "%MAX_GIL%";


    private static readonly StringName TextProperty = "text";

    public sealed class TextTarget
    {
        public required GodotObject TextNode { get; init; }
        public required string Template { get; init; }
    }

    public static List<TextTarget> CollectTargets(Node root)
    {
        List<TextTarget> targets = [];
        Collect(root, targets);
        return targets;
    }

    public static void Render(
        List<TextTarget> targets,
        decimal critChance,
        decimal critDamage,
        int maxGil)
    {
        foreach (var target in targets)
        {
            if (!GodotObject.IsInstanceValid(target.TextNode))
                continue;

            string text = target.Template
                .Replace(
                    CritChanceToken,
                    critChance.ToString(
                        "0.#",
                        CultureInfo.InvariantCulture))
                .Replace(
                    CritDamageToken,
                    critDamage.ToString(
                        "0.#",
                        CultureInfo.InvariantCulture))
                .Replace(
                    MaxGilToken,
                    maxGil.ToString(
                        CultureInfo.InvariantCulture));

            target.TextNode.Set(TextProperty, text);
        }
    }

    private static void Collect(
        Node root,
        List<TextTarget> targets)
    {
        var value = root.Get(TextProperty);

        if (value.VariantType == Variant.Type.String)
        {
            string text = value.AsString();

            if (text.Contains(CritChanceToken) ||
                text.Contains(CritDamageToken) ||
                text.Contains(MaxGilToken))
            {
                targets.Add(new TextTarget
                {
                    TextNode = root,
                    Template = text
                });
            }
        }

        foreach (var child in root.GetChildren())
            Collect(child, targets);
    }
}