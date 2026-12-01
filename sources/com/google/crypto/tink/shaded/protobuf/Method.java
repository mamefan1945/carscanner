package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Method extends GeneratedMessageLite<Method, Builder> implements MethodOrBuilder {
    private static final Method DEFAULT_INSTANCE;
    public static final int NAME_FIELD_NUMBER = 1;
    public static final int OPTIONS_FIELD_NUMBER = 6;
    private static volatile Parser<Method> PARSER = null;
    public static final int REQUEST_STREAMING_FIELD_NUMBER = 3;
    public static final int REQUEST_TYPE_URL_FIELD_NUMBER = 2;
    public static final int RESPONSE_STREAMING_FIELD_NUMBER = 5;
    public static final int RESPONSE_TYPE_URL_FIELD_NUMBER = 4;
    public static final int SYNTAX_FIELD_NUMBER = 7;
    private boolean requestStreaming_;
    private boolean responseStreaming_;
    private int syntax_;
    private String name_ = "";
    private String requestTypeUrl_ = "";
    private String responseTypeUrl_ = "";
    private Internal.ProtobufList<Option> options_ = GeneratedMessageLite.emptyProtobufList();

    static {
        Method method = new Method();
        DEFAULT_INSTANCE = method;
        GeneratedMessageLite.registerDefaultInstance(Method.class, method);
    }

    private Method() {
    }

    public static Method getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static Method parseDelimitedFrom(InputStream inputStream) {
        return (Method) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Method parseFrom(ByteBuffer byteBuffer) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<Method> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    public final void A(boolean z) {
        this.requestStreaming_ = z;
    }

    public final void B(String str) {
        str.getClass();
        this.requestTypeUrl_ = str;
    }

    public final void C(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.requestTypeUrl_ = byteString.toStringUtf8();
    }

    public final void D(boolean z) {
        this.responseStreaming_ = z;
    }

    public final void E(String str) {
        str.getClass();
        this.responseTypeUrl_ = str;
    }

    public final void F(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.responseTypeUrl_ = byteString.toStringUtf8();
    }

    public final void G(Syntax syntax) {
        this.syntax_ = syntax.getNumber();
    }

    public final void H(int i) {
        this.syntax_ = i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = v2.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new Method();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0007\u0000\u0000\u0001\u0007\u0007\u0000\u0001\u0000\u0001Ȉ\u0002Ȉ\u0003\u0007\u0004Ȉ\u0005\u0007\u0006\u001b\u0007\f", new Object[]{"name_", "requestTypeUrl_", "requestStreaming_", "responseTypeUrl_", "responseStreaming_", "options_", Option.class, "syntax_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<Method> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (Method.class) {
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

    public boolean getRequestStreaming() {
        return this.requestStreaming_;
    }

    public String getRequestTypeUrl() {
        return this.requestTypeUrl_;
    }

    public ByteString getRequestTypeUrlBytes() {
        return ByteString.copyFromUtf8(this.requestTypeUrl_);
    }

    public boolean getResponseStreaming() {
        return this.responseStreaming_;
    }

    public String getResponseTypeUrl() {
        return this.responseTypeUrl_;
    }

    public ByteString getResponseTypeUrlBytes() {
        return ByteString.copyFromUtf8(this.responseTypeUrl_);
    }

    public Syntax getSyntax() {
        Syntax syntaxForNumber = Syntax.forNumber(this.syntax_);
        return syntaxForNumber == null ? Syntax.UNRECOGNIZED : syntaxForNumber;
    }

    public int getSyntaxValue() {
        return this.syntax_;
    }

    public final void l(Iterable iterable) {
        v();
        AbstractMessageLite.addAll(iterable, this.options_);
    }

    public final void m(int i, Option option) {
        option.getClass();
        v();
        this.options_.add(i, option);
    }

    public final void n(Option option) {
        option.getClass();
        v();
        this.options_.add(option);
    }

    public final void o() {
        this.name_ = getDefaultInstance().getName();
    }

    public final void p() {
        this.options_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void q() {
        this.requestStreaming_ = false;
    }

    public final void r() {
        this.requestTypeUrl_ = getDefaultInstance().getRequestTypeUrl();
    }

    public final void s() {
        this.responseStreaming_ = false;
    }

    public final void t() {
        this.responseTypeUrl_ = getDefaultInstance().getResponseTypeUrl();
    }

    public final void u() {
        this.syntax_ = 0;
    }

    public final void v() {
        Internal.ProtobufList<Option> protobufList = this.options_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.options_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void w(int i) {
        v();
        this.options_.remove(i);
    }

    public final void x(String str) {
        str.getClass();
        this.name_ = str;
    }

    public final void y(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.name_ = byteString.toStringUtf8();
    }

    public final void z(int i, Option option) {
        option.getClass();
        v();
        this.options_.set(i, option);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<Method, Builder> implements MethodOrBuilder {
        private Builder() {
            super(Method.DEFAULT_INSTANCE);
        }

        public Builder addAllOptions(Iterable<? extends Option> iterable) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.l(iterable);
            return this;
        }

        public Builder addOptions(Option.Builder builder) {
            copyOnWrite();
            Method method = (Method) this.instance;
            Option optionBuild = builder.build();
            int i = Method.NAME_FIELD_NUMBER;
            method.n(optionBuild);
            return this;
        }

        public Builder clearName() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.o();
            return this;
        }

        public Builder clearOptions() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.p();
            return this;
        }

        public Builder clearRequestStreaming() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.q();
            return this;
        }

        public Builder clearRequestTypeUrl() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.r();
            return this;
        }

        public Builder clearResponseStreaming() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.s();
            return this;
        }

        public Builder clearResponseTypeUrl() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.t();
            return this;
        }

        public Builder clearSyntax() {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.u();
            return this;
        }

        public String getName() {
            return ((Method) this.instance).getName();
        }

        public ByteString getNameBytes() {
            return ((Method) this.instance).getNameBytes();
        }

        public Option getOptions(int i) {
            return ((Method) this.instance).getOptions(i);
        }

        public int getOptionsCount() {
            return ((Method) this.instance).getOptionsCount();
        }

        public List<Option> getOptionsList() {
            return Collections.unmodifiableList(((Method) this.instance).getOptionsList());
        }

        public boolean getRequestStreaming() {
            return ((Method) this.instance).getRequestStreaming();
        }

        public String getRequestTypeUrl() {
            return ((Method) this.instance).getRequestTypeUrl();
        }

        public ByteString getRequestTypeUrlBytes() {
            return ((Method) this.instance).getRequestTypeUrlBytes();
        }

        public boolean getResponseStreaming() {
            return ((Method) this.instance).getResponseStreaming();
        }

        public String getResponseTypeUrl() {
            return ((Method) this.instance).getResponseTypeUrl();
        }

        public ByteString getResponseTypeUrlBytes() {
            return ((Method) this.instance).getResponseTypeUrlBytes();
        }

        public Syntax getSyntax() {
            return ((Method) this.instance).getSyntax();
        }

        public int getSyntaxValue() {
            return ((Method) this.instance).getSyntaxValue();
        }

        public Builder removeOptions(int i) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i2 = Method.NAME_FIELD_NUMBER;
            method.w(i);
            return this;
        }

        public Builder setName(String str) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.x(str);
            return this;
        }

        public Builder setNameBytes(ByteString byteString) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.y(byteString);
            return this;
        }

        public Builder setOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Method method = (Method) this.instance;
            Option optionBuild = builder.build();
            int i2 = Method.NAME_FIELD_NUMBER;
            method.z(i, optionBuild);
            return this;
        }

        public Builder setRequestStreaming(boolean z) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.A(z);
            return this;
        }

        public Builder setRequestTypeUrl(String str) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.B(str);
            return this;
        }

        public Builder setRequestTypeUrlBytes(ByteString byteString) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.C(byteString);
            return this;
        }

        public Builder setResponseStreaming(boolean z) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.D(z);
            return this;
        }

        public Builder setResponseTypeUrl(String str) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.E(str);
            return this;
        }

        public Builder setResponseTypeUrlBytes(ByteString byteString) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.F(byteString);
            return this;
        }

        public Builder setSyntax(Syntax syntax) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.G(syntax);
            return this;
        }

        public Builder setSyntaxValue(int i) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i2 = Method.NAME_FIELD_NUMBER;
            method.H(i);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        public Builder addOptions(int i, Option option) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i2 = Method.NAME_FIELD_NUMBER;
            method.m(i, option);
            return this;
        }

        public Builder setOptions(int i, Option option) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i2 = Method.NAME_FIELD_NUMBER;
            method.z(i, option);
            return this;
        }

        public Builder addOptions(Option option) {
            copyOnWrite();
            Method method = (Method) this.instance;
            int i = Method.NAME_FIELD_NUMBER;
            method.n(option);
            return this;
        }

        public Builder addOptions(int i, Option.Builder builder) {
            copyOnWrite();
            Method method = (Method) this.instance;
            Option optionBuild = builder.build();
            int i2 = Method.NAME_FIELD_NUMBER;
            method.m(i, optionBuild);
            return this;
        }
    }

    public static Builder newBuilder(Method method) {
        return DEFAULT_INSTANCE.createBuilder(method);
    }

    public static Method parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Method parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static Method parseFrom(ByteString byteString) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static Method parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static Method parseFrom(byte[] bArr) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static Method parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static Method parseFrom(InputStream inputStream) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static Method parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static Method parseFrom(CodedInputStream codedInputStream) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static Method parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (Method) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
