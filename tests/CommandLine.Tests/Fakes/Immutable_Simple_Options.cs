// Copyright 2005-2015 Giacomo Stelluti Scala & Contributors. All rights reserved. See License.md in the project root for license information.

using System.Collections.Generic;

namespace CommandLine.Tests.Fakes
{
    public class Immutable_Simple_Options
    {
        private readonly string stringValue;
        private readonly IEnumerable<int> intSequence;
        private readonly bool boolValue;
        private readonly long longValue;

        public Immutable_Simple_Options(string stringValue, IEnumerable<int> intSequence, bool boolValue, long longValue)
        {
            this.stringValue = stringValue;
            this.intSequence = intSequence;
            this.boolValue = boolValue;
            this.longValue = longValue;
        }

        [Option(HelpText = "Define a string value here.")]
        public string StringValue { get { return stringValue; } }

        [Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        public IEnumerable<int> IntSequence { get { return intSequence; } }

        [Option('x', HelpText = "Define a boolean or switch value here.")]
        public bool BoolValue { get { return boolValue; } }

        [Value(0)]
        public long LongValue { get { return longValue; } }
    }

    public class Immutable_Simple_Options_Invalid_Ctor_Args
    {
        private readonly string stringValue;
        private readonly IEnumerable<int> intSequence;
        private readonly bool boolValue;
        private readonly long longValue;

        public Immutable_Simple_Options_Invalid_Ctor_Args(string stringValue1, IEnumerable<int> intSequence2, bool boolValue, long longValue)
        {
            this.stringValue = stringValue1;
            this.intSequence = intSequence2;
            this.boolValue = boolValue;
            this.longValue = longValue;
        }

        [Option(HelpText = "Define a string value here.")]
        public string StringValue { get { return stringValue; } }

        [Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        public IEnumerable<int> IntSequence { get { return intSequence; } }

        [Option('x', HelpText = "Define a boolean or switch value here.")]
        public bool BoolValue { get { return boolValue; } }

        [Value(0)]
        public long LongValue { get { return longValue; } }
    }

    public class Immutable_Simple_Options_Read_Only
    {
        public Immutable_Simple_Options_Read_Only(string stringValue, IEnumerable<int> intSequence, bool boolValue, long longValue)
        {
            StringValue = stringValue;
            IntSequence = intSequence;
            BoolValue = boolValue;
            LongValue = longValue;
        }

        [Option(HelpText = "Define a string value here.")]
        public string StringValue { get; }

        [Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        public IEnumerable<int> IntSequence { get; }

        [Option('x', HelpText = "Define a boolean or switch value here.")]
        public bool BoolValue { get; }

        [Value(0)]
        public long LongValue { get; }
    }

    public class Immutable_Simple_Options_Private_Set
    {
        public Immutable_Simple_Options_Private_Set(string stringValue, IEnumerable<int> intSequence, bool boolValue, long longValue)
        {
            StringValue = stringValue;
            IntSequence = intSequence;
            BoolValue = boolValue;
            LongValue = longValue;
        }

        [Option(HelpText = "Define a string value here.")]
        public string StringValue { get; private set; }

        [Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        public IEnumerable<int> IntSequence { get; private set; }

        [Option('x', HelpText = "Define a boolean or switch value here.")]
        public bool BoolValue { get; private set; }

        [Value(0)]
        public long LongValue { get; private set; }
    }

#if NET5_0_OR_GREATER
    public class Immutable_Simple_Options_Init
    {
        public Immutable_Simple_Options_Init(string stringValue, IEnumerable<int> intSequence, bool boolValue, long longValue)
        {
            StringValue = stringValue;
            IntSequence = intSequence;
            BoolValue = boolValue;
            LongValue = longValue;
        }

        [Option(HelpText = "Define a string value here.")]
        public string StringValue { get; init; }

        [Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        public IEnumerable<int> IntSequence { get; init; }

        [Option('x', HelpText = "Define a boolean or switch value here.")]
        public bool BoolValue { get; init; }

        [Value(0)]
        public long LongValue { get; init; }
    }

    public record Immutable_Simple_Options_Record(
        [property: Option(HelpText = "Define a string value here.")]
        string StringValue,

        [property: Option('i', Min = 3, Max = 4, HelpText = "Define a int sequence here.")]
        IEnumerable<int> IntSequence,

        [property: Option('x', HelpText = "Define a boolean or switch value here.")]
        bool BoolValue,

        [property: Value(0)]
        long LongValue
    );
#endif
}
