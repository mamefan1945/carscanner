package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Api extends GeneratedMessageLite<Api, Builder> implements ApiOrBuilder {
    private static final Api DEFAULT_INSTANCE;
    public static final int METHODS_FIELD_NUMBER = 2;
    public static final int MIXINS_FIELD_NUMBER = 6;
    public static final int NAME_FIELD_NUMBER = 1;
    public static final int OPTIONS_FIELD_NUMBER = 3;
    private static volatile Parser<Api> PARSER = null;
    public static final int SOURCE_CONTEXT_FIELD_NUMBER = 5;
    public static final int SYNTAX_FIELD_NUMBER = 7;
    public static final int VERSION_FIELD_NUMBER = 4;
    private int bitField0_;
    private SourceContext sourceContext_;
    private int syntax_;
    private String name_ = "";
    private Internal.ProtobufList<Method> methods_ = GeneratedMessageLite.emptyProtobufList();
    private Internal.ProtobufList<Option> options_ = GeneratedMessageLite.emptyProtobufList();
    private String version_ = "";
    private Internal.ProtobufList<Mixin> mixins_ = GeneratedMessageLite.emptyProtobufList();

    static {
        Api api = new Api();
        DEFAULT_INSTANCE = api;
        GeneratedMessageLite.registerDefaultInstance(Api.class, api);
    }

    private Api() {
    }

    public static Api getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static Api parseDelimitedFrom(InputStream inputStream) {
        return (Api) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Api parseFrom(ByteBuffer byteBuffer) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<Api> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    public final void A() {
        this.version_ = getDefaultInstance().getVersion();
    }

    public final void B() {
        Internal.ProtobufList<Method> protobufList = this.methods_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.methods_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void C() {
        Internal.ProtobufList<Mixin> protobufList = this.mixins_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.mixins_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void D() {
        Internal.ProtobufList<Option> protobufList = this.options_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.options_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void E(SourceContext sourceContext) {
        sourceContext.getClass();
        SourceContext sourceContext2 = this.sourceContext_;
        if (sourceContext2 == null || sourceContext2 == SourceContext.getDefaultInstance()) {
            this.sourceContext_ = sourceContext;
        } else {
            this.sourceContext_ = SourceContext.newBuilder(this.sourceContext_).mergeFrom(sourceContext).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    public final void F(int i) {
        B();
        this.methods_.remove(i);
    }

    public final void G(int i) {
        C();
        this.mixins_.remove(i);
    }

    public final void H(int i) {
        D();
        this.options_.remove(i);
    }

    public final void I(int i, Method method) {
        method.getClass();
        B();
        this.methods_.set(i, method);
    }

    public final void J(int i, Mixin mixin) {
        mixin.getClass();
        C();
        this.mixins_.set(i, mixin);
    }

    public final void K(String str) {
        str.getClass();
        this.name_ = str;
    }

    public final void L(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.name_ = byteString.toStringUtf8();
    }

    public final void M(int i, Option option) {
        option.getClass();
        D();
        this.options_.set(i, option);
    }

    public final void N(SourceContext sourceContext) {
        sourceContext.getClass();
        this.sourceContext_ = sourceContext;
        this.bitField0_ |= 1;
    }

    public final void O(Syntax syntax) {
        this.syntax_ = syntax.getNumber();
    }

    public final void P(int i) {
        this.syntax_ = i;
    }

    public final void Q(String str) {
        str.getClass();
        this.version_ = str;
    }

    public final void R(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.version_ = byteString.toStringUtf8();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = c.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new Api();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0007\u0000\u0001\u0001\u0007\u0007\u0000\u0003\u0000\u0001Ȉ\u0002\u001b\u0003\u001b\u0004Ȉ\u0005ဉ\u0000\u0006\u001b\u0007\f", new Object[]{"bitField0_", "name_", "methods_", Method.class, "options_", Option.class, "version_", "sourceContext_", "mixins_", Mixin.class, "syntax_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<Api> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (Api.class) {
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

    public Method getMethods(int i) {
        return this.methods_.get(i);
    }

    public int getMethodsCount() {
        return this.methods_.size();
    }

    public List<Method> getMethodsList() {
        return this.methods_;
    }

    public MethodOrBuilder getMethodsOrBuilder(int i) {
        return this.methods_.get(i);
    }

    public List<? extends MethodOrBuilder> getMethodsOrBuilderList() {
        return this.methods_;
    }

    public Mixin getMixins(int i) {
        return this.mixins_.get(i);
    }

    public int getMixinsCount() {
        return this.mixins_.size();
    }

    public List<Mixin> getMixinsList() {
        return this.mixins_;
    }

    public MixinOrBuilder getMixinsOrBuilder(int i) {
        return this.mixins_.get(i);
    }

    public List<? extends MixinOrBuilder> getMixinsOrBuilderList() {
        return this.mixins_;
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

    public String getVersion() {
        return this.version_;
    }

    public ByteString getVersionBytes() {
        return ByteString.copyFromUtf8(this.version_);
    }

    public boolean hasSourceContext() {
        return (this.bitField0_ & 1) != 0;
    }

    public final void l(Iterable iterable) {
        B();
        AbstractMessageLite.addAll(iterable, this.methods_);
    }

    public final void m(Iterable iterable) {
        C();
        AbstractMessageLite.addAll(iterable, this.mixins_);
    }

    public final void n(Iterable iterable) {
        D();
        AbstractMessageLite.addAll(iterable, this.options_);
    }

    public final void o(int i, Method method) {
        method.getClass();
        B();
        this.methods_.add(i, method);
    }

    public final void p(Method method) {
        method.getClass();
        B();
        this.methods_.add(method);
    }

    public final void q(int i, Mixin mixin) {
        mixin.getClass();
        C();
        this.mixins_.add(i, mixin);
    }

    public final void r(Mixin mixin) {
        mixin.getClass();
        C();
        this.mixins_.add(mixin);
    }

    public final void s(int i, Option option) {
        option.getClass();
        D();
        this.options_.add(i, option);
    }

    public final void t(Option option) {
        option.getClass();
        D();
        this.options_.add(option);
    }

    public final void u() {
        this.methods_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void v() {
        this.mixins_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void w() {
        this.name_ = getDefaultInstance().getName();
    }

    public final void x() {
        this.options_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void y() {
        this.sourceContext_ = null;
        this.bitField0_ &= -2;
    }

    public final void z() {
        this.syntax_ = 0;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<Api, Builder> implements ApiOrBuilder {
        private Builder() {
            super(Api.DEFAULT_INSTANCE);
        }

        public Builder addAllMethods(Iterable<? extends Method> iterable) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.l(iterable);
            return this;
        }

        public Builder addAllMixins(Iterable<? extends Mixin> iterable) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.m(iterable);
            return this;
        }

        public Builder addAllOptions(Iterable<? extends Option> iterable) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.n(iterable);
            return this;
        }

        public Builder addMethods(Method.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Method methodBuild = builder.build();
            int i = Api.NAME_FIELD_NUMBER;
            api.p(methodBuild);
            return this;
        }

        public Builder addMixins(Mixin.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Mixin mixinBuild = builder.build();
            int i = Api.NAME_FIELD_NUMBER;
            api.r(mixinBuild);
            return this;
        }

        public Builder addOptions(Option.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Option optionBuild = builder.build();
            int i = Api.NAME_FIELD_NUMBER;
            api.t(optionBuild);
            return this;
        }

        public Builder clearMethods() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.u();
            return this;
        }

        public Builder clearMixins() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.v();
            return this;
        }

        public Builder clearName() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.w();
            return this;
        }

        public Builder clearOptions() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.x();
            return this;
        }

        public Builder clearSourceContext() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.y();
            return this;
        }

        public Builder clearSyntax() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.z();
            return this;
        }

        public Builder clearVersion() {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.A();
            return this;
        }

        public Method getMethods(int i) {
            return ((Api) this.instance).getMethods(i);
        }

        public int getMethodsCount() {
            return ((Api) this.instance).getMethodsCount();
        }

        public List<Method> getMethodsList() {
            return Collections.unmodifiableList(((Api) this.instance).getMethodsList());
        }

        public Mixin getMixins(int i) {
            return ((Api) this.instance).getMixins(i);
        }

        public int getMixinsCount() {
            return ((Api) this.instance).getMixinsCount();
        }

        public List<Mixin> getMixinsList() {
            return Collections.unmodifiableList(((Api) this.instance).getMixinsList());
        }

        public String getName() {
            return ((Api) this.instance).getName();
        }

        public ByteString getNameBytes() {
            return ((Api) this.instance).getNameBytes();
        }

        public Option getOptions(int i) {
            return ((Api) this.instance).getOptions(i);
        }

        public int getOptionsCount() {
            return ((Api) this.instance).getOptionsCount();
        }

        public List<Option> getOptionsList() {
            return Collections.unmodifiableList(((Api) this.instance).getOptionsList());
        }

        public SourceContext getSourceContext() {
            return ((Api) this.instance).getSourceContext();
        }

        public Syntax getSyntax() {
            return ((Api) this.instance).getSyntax();
        }

        public int getSyntaxValue() {
            return ((Api) this.instance).getSyntaxValue();
        }

        public String getVersion() {
            return ((Api) this.instance).getVersion();
        }

        public ByteString getVersionBytes() {
            return ((Api) this.instance).getVersionBytes();
        }

        public boolean hasSourceContext() {
            return ((Api) this.instance).hasSourceContext();
        }

        public Builder mergeSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.E(sourceContext);
            return this;
        }

        public Builder removeMethods(int i) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.F(i);
            return this;
        }

        public Builder removeMixins(int i) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.G(i);
            return this;
        }

        public Builder removeOptions(int i) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.H(i);
            return this;
        }

        public Builder setMethods(int i, Method.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Method methodBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.I(i, methodBuild);
            return this;
        }

        public Builder setMixins(int i, Mixin.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Mixin mixinBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.J(i, mixinBuild);
            return this;
        }

        public Builder setName(String str) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.K(str);
            return this;
        }

        public Builder setNameBytes(ByteString byteString) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.L(byteString);
            return this;
        }

        public Builder setOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Option optionBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.M(i, optionBuild);
            return this;
        }

        public Builder setSourceContext(SourceContext.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            SourceContext sourceContextBuild = builder.build();
            int i = Api.NAME_FIELD_NUMBER;
            api.N(sourceContextBuild);
            return this;
        }

        public Builder setSyntax(Syntax syntax) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.O(syntax);
            return this;
        }

        public Builder setSyntaxValue(int i) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.P(i);
            return this;
        }

        public Builder setVersion(String str) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.Q(str);
            return this;
        }

        public Builder setVersionBytes(ByteString byteString) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.R(byteString);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        public Builder addMethods(int i, Method method) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.o(i, method);
            return this;
        }

        public Builder addMixins(int i, Mixin mixin) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.q(i, mixin);
            return this;
        }

        public Builder addOptions(int i, Option option) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.s(i, option);
            return this;
        }

        public Builder setMethods(int i, Method method) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.I(i, method);
            return this;
        }

        public Builder setMixins(int i, Mixin mixin) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.J(i, mixin);
            return this;
        }

        public Builder setOptions(int i, Option option) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i2 = Api.NAME_FIELD_NUMBER;
            api.M(i, option);
            return this;
        }

        public Builder setSourceContext(SourceContext sourceContext) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.N(sourceContext);
            return this;
        }

        public Builder addMethods(Method method) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.p(method);
            return this;
        }

        public Builder addMixins(Mixin mixin) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.r(mixin);
            return this;
        }

        public Builder addOptions(Option option) {
            copyOnWrite();
            Api api = (Api) this.instance;
            int i = Api.NAME_FIELD_NUMBER;
            api.t(option);
            return this;
        }

        public Builder addMethods(int i, Method.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Method methodBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.o(i, methodBuild);
            return this;
        }

        public Builder addMixins(int i, Mixin.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Mixin mixinBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.q(i, mixinBuild);
            return this;
        }

        public Builder addOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Api api = (Api) this.instance;
            Option optionBuild = builder.build();
            int i2 = Api.NAME_FIELD_NUMBER;
            api.s(i, optionBuild);
            return this;
        }
    }

    public static Builder newBuilder(Api api) {
        return DEFAULT_INSTANCE.createBuilder(api);
    }

    public static Api parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Api parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static Api parseFrom(ByteString byteString) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static Api parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static Api parseFrom(byte[] bArr) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static Api parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static Api parseFrom(InputStream inputStream) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Api parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Api parseFrom(CodedInputStream codedInputStream) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static Api parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Api) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
