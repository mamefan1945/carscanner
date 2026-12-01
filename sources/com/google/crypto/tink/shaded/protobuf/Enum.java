package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Enum extends GeneratedMessageLite<Enum, Builder> implements EnumOrBuilder {
    private static final Enum DEFAULT_INSTANCE;
    public static final int EDITION_FIELD_NUMBER = 6;
    public static final int ENUMVALUE_FIELD_NUMBER = 2;
    public static final int NAME_FIELD_NUMBER = 1;
    public static final int OPTIONS_FIELD_NUMBER = 3;
    private static volatile Parser<Enum> PARSER = null;
    public static final int SOURCE_CONTEXT_FIELD_NUMBER = 4;
    public static final int SYNTAX_FIELD_NUMBER = 5;
    private int bitField0_;
    private SourceContext sourceContext_;
    private int syntax_;
    private String name_ = "";
    private Internal.ProtobufList<EnumValue> enumvalue_ = GeneratedMessageLite.emptyProtobufList();
    private Internal.ProtobufList<Option> options_ = GeneratedMessageLite.emptyProtobufList();
    private String edition_ = "";

    static {
        Enum r0 = new Enum();
        DEFAULT_INSTANCE = r0;
        GeneratedMessageLite.registerDefaultInstance(Enum.class, r0);
    }

    private Enum() {
    }

    public static Enum getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static Enum parseDelimitedFrom(InputStream inputStream) {
        return (Enum) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Enum parseFrom(ByteBuffer byteBuffer) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<Enum> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    public final void A(int i) {
        x();
        this.enumvalue_.remove(i);
    }

    public final void B(int i) {
        y();
        this.options_.remove(i);
    }

    public final void C(String str) {
        str.getClass();
        this.edition_ = str;
    }

    public final void D(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.edition_ = byteString.toStringUtf8();
    }

    public final void E(int i, EnumValue enumValue) {
        enumValue.getClass();
        x();
        this.enumvalue_.set(i, enumValue);
    }

    public final void F(String str) {
        str.getClass();
        this.name_ = str;
    }

    public final void G(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.name_ = byteString.toStringUtf8();
    }

    public final void H(int i, Option option) {
        option.getClass();
        y();
        this.options_.set(i, option);
    }

    public final void I(SourceContext sourceContext) {
        sourceContext.getClass();
        this.sourceContext_ = sourceContext;
        this.bitField0_ |= 1;
    }

    public final void J(Syntax syntax) {
        this.syntax_ = syntax.getNumber();
    }

    public final void K(int i) {
        this.syntax_ = i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = n1.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new Enum();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0006\u0000\u0001\u0001\u0006\u0006\u0000\u0002\u0000\u0001Ȉ\u0002\u001b\u0003\u001b\u0004ဉ\u0000\u0005\f\u0006Ȉ", new Object[]{"bitField0_", "name_", "enumvalue_", EnumValue.class, "options_", Option.class, "sourceContext_", "syntax_", "edition_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<Enum> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (Enum.class) {
                    try {
                        defaultInstanceBasedParser = PARSER;
                        if (defaultInstanceBasedParser == null) {
                            defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                            PARSER = defaultInstanceBasedParser;
                        }
                    } catch (Throwable th) {
                        throw th;
                    }
                    break;
                }
                return defaultInstanceBasedParser;
            case 6:
                return (byte) 1;
            default:
                kq0.g();
            case 7:
                return null;
        }
    }

    public String getEdition() {
        return this.edition_;
    }

    public ByteString getEditionBytes() {
        return ByteString.copyFromUtf8(this.edition_);
    }

    public EnumValue getEnumvalue(int i) {
        return this.enumvalue_.get(i);
    }

    public int getEnumvalueCount() {
        return this.enumvalue_.size();
    }

    public List<EnumValue> getEnumvalueList() {
        return this.enumvalue_;
    }

    public EnumValueOrBuilder getEnumvalueOrBuilder(int i) {
        return this.enumvalue_.get(i);
    }

    public List<? extends EnumValueOrBuilder> getEnumvalueOrBuilderList() {
        return this.enumvalue_;
    }

    public String getName() {
        return this.name_;
    }

    public ByteString getNameBytes() {
        return ByteString.copyFromUtf8(this.name_);
    }

    public Option getOptions(int i) {
        return this.options_.get(i);
    }

    public int getOptionsCount() {
        return this.options_.size();
    }

    public List<Option> getOptionsList() {
        return this.options_;
    }

    public OptionOrBuilder getOptionsOrBuilder(int i) {
        return this.options_.get(i);
    }

    public List<? extends OptionOrBuilder> getOptionsOrBuilderList() {
        return this.options_;
    }

    public SourceContext getSourceContext() {
        SourceContext sourceContext = this.sourceContext_;
        return sourceContext == null ? SourceContext.getDefaultInstance() : sourceContext;
    }

    public Syntax getSyntax() {
        Syntax syntaxForNumber = Syntax.forNumber(this.syntax_);
        return syntaxForNumber == null ? Syntax.UNRECOGNIZED : syntaxForNumber;
    }

    public int getSyntaxValue() {
        return this.syntax_;
    }

    public boolean hasSourceContext() {
        return (this.bitField0_ & 1) != 0;
    }

    public final void l(Iterable iterable) {
        x();
        AbstractMessageLite.addAll(iterable, this.enumvalue_);
    }

    public final void m(Iterable iterable) {
        y();
        AbstractMessageLite.addAll(iterable, this.options_);
    }

    public final void n(int i, EnumValue enumValue) {
        enumValue.getClass();
        x();
        this.enumvalue_.add(i, enumValue);
    }

    public final void o(EnumValue enumValue) {
        enumValue.getClass();
        x();
        this.enumvalue_.add(enumValue);
    }

    public final void p(int i, Option option) {
        option.getClass();
        y();
        this.options_.add(i, option);
    }

    public final void q(Option option) {
        option.getClass();
        y();
        this.options_.add(option);
    }

    public final void r() {
        this.edition_ = getDefaultInstance().getEdition();
    }

    public final void s() {
        this.enumvalue_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void t() {
        this.name_ = getDefaultInstance().getName();
    }

    public final void u() {
        this.options_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void v() {
        this.sourceContext_ = null;
        this.bitField0_ &= -2;
    }

    public final void w() {
        this.syntax_ = 0;
    }

    public final void x() {
        Internal.ProtobufList<EnumValue> protobufList = this.enumvalue_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.enumvalue_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void y() {
        Internal.ProtobufList<Option> protobufList = this.options_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.options_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void z(SourceContext sourceContext) {
        sourceContext.getClass();
        SourceContext sourceContext2 = this.sourceContext_;
        if (sourceContext2 == null || sourceContext2 == SourceContext.getDefaultInstance()) {
            this.sourceContext_ = sourceContext;
        } else {
            this.sourceContext_ = SourceContext.newBuilder(this.sourceContext_).mergeFrom(sourceContext).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<Enum, Builder> implements EnumOrBuilder {
        private Builder() {
            super(Enum.DEFAULT_INSTANCE);
        }

        public Builder addAllEnumvalue(Iterable<? extends EnumValue> iterable) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.l(iterable);
            return this;
        }

        public Builder addAllOptions(Iterable<? extends Option> iterable) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.m(iterable);
            return this;
        }

        public Builder addEnumvalue(EnumValue.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            EnumValue enumValueBuild = builder.build();
            int i = Enum.NAME_FIELD_NUMBER;
            r0.o(enumValueBuild);
            return this;
        }

        public Builder addOptions(Option.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            Option optionBuild = builder.build();
            int i = Enum.NAME_FIELD_NUMBER;
            r0.q(optionBuild);
            return this;
        }

        public Builder clearEdition() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.r();
            return this;
        }

        public Builder clearEnumvalue() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.s();
            return this;
        }

        public Builder clearName() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.t();
            return this;
        }

        public Builder clearOptions() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.u();
            return this;
        }

        public Builder clearSourceContext() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.v();
            return this;
        }

        public Builder clearSyntax() {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.w();
            return this;
        }

        public String getEdition() {
            return ((Enum) this.instance).getEdition();
        }

        public ByteString getEditionBytes() {
            return ((Enum) this.instance).getEditionBytes();
        }

        public EnumValue getEnumvalue(int i) {
            return ((Enum) this.instance).getEnumvalue(i);
        }

        public int getEnumvalueCount() {
            return ((Enum) this.instance).getEnumvalueCount();
        }

        public List<EnumValue> getEnumvalueList() {
            return Collections.unmodifiableList(((Enum) this.instance).getEnumvalueList());
        }

        public String getName() {
            return ((Enum) this.instance).getName();
        }

        public ByteString getNameBytes() {
            return ((Enum) this.instance).getNameBytes();
        }

        public Option getOptions(int i) {
            return ((Enum) this.instance).getOptions(i);
        }

        public int getOptionsCount() {
            return ((Enum) this.instance).getOptionsCount();
        }

        public List<Option> getOptionsList() {
            return Collections.unmodifiableList(((Enum) this.instance).getOptionsList());
        }

        public SourceContext getSourceContext() {
            return ((Enum) this.instance).getSourceContext();
        }

        public Syntax getSyntax() {
            return ((Enum) this.instance).getSyntax();
        }

        public int getSyntaxValue() {
            return ((Enum) this.instance).getSyntaxValue();
        }

        public boolean hasSourceContext() {
            return ((Enum) this.instance).hasSourceContext();
        }

        public Builder mergeSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.z(sourceContext);
            return this;
        }

        public Builder removeEnumvalue(int i) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.A(i);
            return this;
        }

        public Builder removeOptions(int i) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.B(i);
            return this;
        }

        public Builder setEdition(String str) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.C(str);
            return this;
        }

        public Builder setEditionBytes(ByteString byteString) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.D(byteString);
            return this;
        }

        public Builder setEnumvalue(int i, EnumValue.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            EnumValue enumValueBuild = builder.build();
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.E(i, enumValueBuild);
            return this;
        }

        public Builder setName(String str) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.F(str);
            return this;
        }

        public Builder setNameBytes(ByteString byteString) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.G(byteString);
            return this;
        }

        public Builder setOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            Option optionBuild = builder.build();
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.H(i, optionBuild);
            return this;
        }

        public Builder setSourceContext(SourceContext.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            SourceContext sourceContextBuild = builder.build();
            int i = Enum.NAME_FIELD_NUMBER;
            r0.I(sourceContextBuild);
            return this;
        }

        public Builder setSyntax(Syntax syntax) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.J(syntax);
            return this;
        }

        public Builder setSyntaxValue(int i) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.K(i);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        public Builder addEnumvalue(int i, EnumValue enumValue) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.n(i, enumValue);
            return this;
        }

        public Builder addOptions(int i, Option option) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.p(i, option);
            return this;
        }

        public Builder setEnumvalue(int i, EnumValue enumValue) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.E(i, enumValue);
            return this;
        }

        public Builder setOptions(int i, Option option) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.H(i, option);
            return this;
        }

        public Builder setSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.I(sourceContext);
            return this;
        }

        public Builder addEnumvalue(EnumValue enumValue) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.o(enumValue);
            return this;
        }

        public Builder addOptions(Option option) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            int i = Enum.NAME_FIELD_NUMBER;
            r0.q(option);
            return this;
        }

        public Builder addEnumvalue(int i, EnumValue.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            EnumValue enumValueBuild = builder.build();
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.n(i, enumValueBuild);
            return this;
        }

        public Builder addOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Enum r0 = (Enum) this.instance;
            Option optionBuild = builder.build();
            int i2 = Enum.NAME_FIELD_NUMBER;
            r0.p(i, optionBuild);
            return this;
        }
    }

    public static Builder newBuilder(Enum r1) {
        return DEFAULT_INSTANCE.createBuilder(r1);
    }

    public static Enum parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Enum parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static Enum parseFrom(ByteString byteString) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static Enum parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static Enum parseFrom(byte[] bArr) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static Enum parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static Enum parseFrom(InputStream inputStream) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Enum parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Enum parseFrom(CodedInputStream codedInputStream) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static Enum parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Enum) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
