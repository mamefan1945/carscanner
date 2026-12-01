package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Type extends GeneratedMessageLite<Type, Builder> implements MessageLiteOrBuilder {
    private static final Type DEFAULT_INSTANCE;
    public static final int EDITION_FIELD_NUMBER = 7;
    public static final int FIELDS_FIELD_NUMBER = 2;
    public static final int NAME_FIELD_NUMBER = 1;
    public static final int ONEOFS_FIELD_NUMBER = 3;
    public static final int OPTIONS_FIELD_NUMBER = 4;
    private static volatile Parser<Type> PARSER = null;
    public static final int SOURCE_CONTEXT_FIELD_NUMBER = 5;
    public static final int SYNTAX_FIELD_NUMBER = 6;
    private int bitField0_;
    private SourceContext sourceContext_;
    private int syntax_;
    private String name_ = "";
    private Internal.ProtobufList<u1> fields_ = GeneratedMessageLite.emptyProtobufList();
    private Internal.ProtobufList<String> oneofs_ = GeneratedMessageLite.emptyProtobufList();
    private Internal.ProtobufList<Option> options_ = GeneratedMessageLite.emptyProtobufList();
    private String edition_ = "";

    static {
        Type type = new Type();
        DEFAULT_INSTANCE = type;
        GeneratedMessageLite.registerDefaultInstance(Type.class, type);
    }

    private Type() {
    }

    public static Type getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static Type parseDelimitedFrom(InputStream inputStream) {
        return (Type) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Type parseFrom(ByteBuffer byteBuffer) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<Type> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    public final void A() {
        Internal.ProtobufList<Option> protobufList = this.options_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.options_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void B(SourceContext sourceContext) {
        sourceContext.getClass();
        SourceContext sourceContext2 = this.sourceContext_;
        if (sourceContext2 == null || sourceContext2 == SourceContext.getDefaultInstance()) {
            this.sourceContext_ = sourceContext;
        } else {
            this.sourceContext_ = SourceContext.newBuilder(this.sourceContext_).mergeFrom(sourceContext).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    public final void C(int i) {
        Internal.ProtobufList<u1> protobufList = this.fields_;
        if (!protobufList.isModifiable()) {
            this.fields_ = GeneratedMessageLite.mutableCopy(protobufList);
        }
        this.fields_.remove(i);
    }

    public final void D(int i) {
        A();
        this.options_.remove(i);
    }

    public final void E(String str) {
        str.getClass();
        this.edition_ = str;
    }

    public final void F(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.edition_ = byteString.toStringUtf8();
    }

    public final void G(String str) {
        str.getClass();
        this.name_ = str;
    }

    public final void H(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.name_ = byteString.toStringUtf8();
    }

    public final void I(int i, String str) {
        str.getClass();
        z();
        this.oneofs_.set(i, str);
    }

    public final void J(int i, Option option) {
        option.getClass();
        A();
        this.options_.set(i, option);
    }

    public final void K(SourceContext sourceContext) {
        sourceContext.getClass();
        this.sourceContext_ = sourceContext;
        this.bitField0_ |= 1;
    }

    public final void L(Syntax syntax) {
        this.syntax_ = syntax.getNumber();
    }

    public final void M(int i) {
        this.syntax_ = i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = n3.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new Type();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0007\u0000\u0001\u0001\u0007\u0007\u0000\u0003\u0000\u0001Ȉ\u0002\u001b\u0003Ț\u0004\u001b\u0005ဉ\u0000\u0006\f\u0007Ȉ", new Object[]{"bitField0_", "name_", "fields_", u1.class, "oneofs_", "options_", Option.class, "sourceContext_", "syntax_", "edition_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<Type> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (Type.class) {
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

    public int getFieldsCount() {
        return this.fields_.size();
    }

    public String getName() {
        return this.name_;
    }

    public ByteString getNameBytes() {
        return ByteString.copyFromUtf8(this.name_);
    }

    public String getOneofs(int i) {
        return this.oneofs_.get(i);
    }

    public ByteString getOneofsBytes(int i) {
        return ByteString.copyFromUtf8(this.oneofs_.get(i));
    }

    public int getOneofsCount() {
        return this.oneofs_.size();
    }

    public List<String> getOneofsList() {
        return this.oneofs_;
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
        Internal.ProtobufList<u1> protobufList = this.fields_;
        if (!protobufList.isModifiable()) {
            this.fields_ = GeneratedMessageLite.mutableCopy(protobufList);
        }
        AbstractMessageLite.addAll(iterable, this.fields_);
    }

    public final void m(Iterable iterable) {
        z();
        AbstractMessageLite.addAll(iterable, this.oneofs_);
    }

    public final void n(Iterable iterable) {
        A();
        AbstractMessageLite.addAll(iterable, this.options_);
    }

    public final void o(String str) {
        str.getClass();
        z();
        this.oneofs_.add(str);
    }

    public final void p(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        z();
        this.oneofs_.add(byteString.toStringUtf8());
    }

    public final void q(int i, Option option) {
        option.getClass();
        A();
        this.options_.add(i, option);
    }

    public final void r(Option option) {
        option.getClass();
        A();
        this.options_.add(option);
    }

    public final void s() {
        this.edition_ = getDefaultInstance().getEdition();
    }

    public final void t() {
        this.fields_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void u() {
        this.name_ = getDefaultInstance().getName();
    }

    public final void v() {
        this.oneofs_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void w() {
        this.options_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void x() {
        this.sourceContext_ = null;
        this.bitField0_ &= -2;
    }

    public final void y() {
        this.syntax_ = 0;
    }

    public final void z() {
        Internal.ProtobufList<String> protobufList = this.oneofs_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.oneofs_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<Type, Builder> implements MessageLiteOrBuilder {
        private Builder() {
            super(Type.DEFAULT_INSTANCE);
        }

        public Builder addAllFields(Iterable<? extends u1> iterable) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.l(iterable);
            return this;
        }

        public Builder addAllOneofs(Iterable<String> iterable) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.m(iterable);
            return this;
        }

        public Builder addAllOptions(Iterable<? extends Option> iterable) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.n(iterable);
            return this;
        }

        public Builder addOneofs(String str) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.o(str);
            return this;
        }

        public Builder addOneofsBytes(ByteString byteString) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.p(byteString);
            return this;
        }

        public Builder addOptions(Option.Builder builder) {
            copyOnWrite();
            Type type = (Type) this.instance;
            Option optionBuild = builder.build();
            int i = Type.NAME_FIELD_NUMBER;
            type.r(optionBuild);
            return this;
        }

        public Builder clearEdition() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.s();
            return this;
        }

        public Builder clearFields() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.t();
            return this;
        }

        public Builder clearName() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.u();
            return this;
        }

        public Builder clearOneofs() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.v();
            return this;
        }

        public Builder clearOptions() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.w();
            return this;
        }

        public Builder clearSourceContext() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.x();
            return this;
        }

        public Builder clearSyntax() {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.y();
            return this;
        }

        public String getEdition() {
            return ((Type) this.instance).getEdition();
        }

        public ByteString getEditionBytes() {
            return ((Type) this.instance).getEditionBytes();
        }

        public int getFieldsCount() {
            return ((Type) this.instance).getFieldsCount();
        }

        public String getName() {
            return ((Type) this.instance).getName();
        }

        public ByteString getNameBytes() {
            return ((Type) this.instance).getNameBytes();
        }

        public String getOneofs(int i) {
            return ((Type) this.instance).getOneofs(i);
        }

        public ByteString getOneofsBytes(int i) {
            return ((Type) this.instance).getOneofsBytes(i);
        }

        public int getOneofsCount() {
            return ((Type) this.instance).getOneofsCount();
        }

        public List<String> getOneofsList() {
            return Collections.unmodifiableList(((Type) this.instance).getOneofsList());
        }

        public Option getOptions(int i) {
            return ((Type) this.instance).getOptions(i);
        }

        public int getOptionsCount() {
            return ((Type) this.instance).getOptionsCount();
        }

        public List<Option> getOptionsList() {
            return Collections.unmodifiableList(((Type) this.instance).getOptionsList());
        }

        public SourceContext getSourceContext() {
            return ((Type) this.instance).getSourceContext();
        }

        public Syntax getSyntax() {
            return ((Type) this.instance).getSyntax();
        }

        public int getSyntaxValue() {
            return ((Type) this.instance).getSyntaxValue();
        }

        public boolean hasSourceContext() {
            return ((Type) this.instance).hasSourceContext();
        }

        public Builder mergeSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.B(sourceContext);
            return this;
        }

        public Builder removeFields(int i) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.C(i);
            return this;
        }

        public Builder removeOptions(int i) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.D(i);
            return this;
        }

        public Builder setEdition(String str) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.E(str);
            return this;
        }

        public Builder setEditionBytes(ByteString byteString) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.F(byteString);
            return this;
        }

        public Builder setName(String str) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.G(str);
            return this;
        }

        public Builder setNameBytes(ByteString byteString) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.H(byteString);
            return this;
        }

        public Builder setOneofs(int i, String str) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.I(i, str);
            return this;
        }

        public Builder setOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Type type = (Type) this.instance;
            Option optionBuild = builder.build();
            int i2 = Type.NAME_FIELD_NUMBER;
            type.J(i, optionBuild);
            return this;
        }

        public Builder setSourceContext(SourceContext.Builder builder) {
            copyOnWrite();
            Type type = (Type) this.instance;
            SourceContext sourceContextBuild = builder.build();
            int i = Type.NAME_FIELD_NUMBER;
            type.K(sourceContextBuild);
            return this;
        }

        public Builder setSyntax(Syntax syntax) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.L(syntax);
            return this;
        }

        public Builder setSyntaxValue(int i) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.M(i);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        public Builder addOptions(int i, Option option) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.q(i, option);
            return this;
        }

        public Builder setOptions(int i, Option option) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i2 = Type.NAME_FIELD_NUMBER;
            type.J(i, option);
            return this;
        }

        public Builder setSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.K(sourceContext);
            return this;
        }

        public Builder addOptions(Option option) {
            copyOnWrite();
            Type type = (Type) this.instance;
            int i = Type.NAME_FIELD_NUMBER;
            type.r(option);
            return this;
        }

        public Builder addOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Type type = (Type) this.instance;
            Option optionBuild = builder.build();
            int i2 = Type.NAME_FIELD_NUMBER;
            type.q(i, optionBuild);
            return this;
        }
    }

    public static Builder newBuilder(Type type) {
        return DEFAULT_INSTANCE.createBuilder(type);
    }

    public static Type parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Type parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static Type parseFrom(ByteString byteString) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static Type parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static Type parseFrom(byte[] bArr) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static Type parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static Type parseFrom(InputStream inputStream) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Type parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Type parseFrom(CodedInputStream codedInputStream) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static Type parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Type) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
