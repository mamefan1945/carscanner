package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EnumValue extends GeneratedMessageLite<EnumValue, Builder> implements EnumValueOrBuilder {
    private static final EnumValue DEFAULT_INSTANCE;
    public static final int NAME_FIELD_NUMBER = 1;
    public static final int NUMBER_FIELD_NUMBER = 2;
    public static final int OPTIONS_FIELD_NUMBER = 3;
    private static volatile Parser<EnumValue> PARSER;
    private int number_;
    private String name_ = "";
    private Internal.ProtobufList<Option> options_ = GeneratedMessageLite.emptyProtobufList();

    static {
        EnumValue enumValue = new EnumValue();
        DEFAULT_INSTANCE = enumValue;
        GeneratedMessageLite.registerDefaultInstance(EnumValue.class, enumValue);
    }

    private EnumValue() {
    }

    public static EnumValue getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static EnumValue parseDelimitedFrom(InputStream inputStream) {
        return (EnumValue) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static EnumValue parseFrom(ByteBuffer byteBuffer) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<EnumValue> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = o1.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new EnumValue();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0003\u0000\u0000\u0001\u0003\u0003\u0000\u0001\u0000\u0001Ȉ\u0002\u0004\u0003\u001b", new Object[]{"name_", "number_", "options_", Option.class});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<EnumValue> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (EnumValue.class) {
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

    public int getNumber() {
        return this.number_;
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

    public final void l(Iterable iterable) {
        r();
        AbstractMessageLite.addAll(iterable, this.options_);
    }

    public final void m(int i, Option option) {
        option.getClass();
        r();
        this.options_.add(i, option);
    }

    public final void n(Option option) {
        option.getClass();
        r();
        this.options_.add(option);
    }

    public final void o() {
        this.name_ = getDefaultInstance().getName();
    }

    public final void p() {
        this.number_ = 0;
    }

    public final void q() {
        this.options_ = GeneratedMessageLite.emptyProtobufList();
    }

    public final void r() {
        Internal.ProtobufList<Option> protobufList = this.options_;
        if (protobufList.isModifiable()) {
            return;
        }
        this.options_ = GeneratedMessageLite.mutableCopy(protobufList);
    }

    public final void s(int i) {
        r();
        this.options_.remove(i);
    }

    public final void t(String str) {
        str.getClass();
        this.name_ = str;
    }

    public final void u(ByteString byteString) {
        AbstractMessageLite.checkByteStringIsUtf8(byteString);
        this.name_ = byteString.toStringUtf8();
    }

    public final void v(int i) {
        this.number_ = i;
    }

    public final void w(int i, Option option) {
        option.getClass();
        r();
        this.options_.set(i, option);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<EnumValue, Builder> implements EnumValueOrBuilder {
        private Builder() {
            super(EnumValue.DEFAULT_INSTANCE);
        }

        public Builder addAllOptions(Iterable<? extends Option> iterable) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.l(iterable);
            return this;
        }

        public Builder addOptions(Option.Builder builder) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            Option optionBuild = builder.build();
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.n(optionBuild);
            return this;
        }

        public Builder clearName() {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.o();
            return this;
        }

        public Builder clearNumber() {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.p();
            return this;
        }

        public Builder clearOptions() {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.q();
            return this;
        }

        public String getName() {
            return ((EnumValue) this.instance).getName();
        }

        public ByteString getNameBytes() {
            return ((EnumValue) this.instance).getNameBytes();
        }

        public int getNumber() {
            return ((EnumValue) this.instance).getNumber();
        }

        public Option getOptions(int i) {
            return ((EnumValue) this.instance).getOptions(i);
        }

        public int getOptionsCount() {
            return ((EnumValue) this.instance).getOptionsCount();
        }

        public List<Option> getOptionsList() {
            return Collections.unmodifiableList(((EnumValue) this.instance).getOptionsList());
        }

        public Builder removeOptions(int i) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.s(i);
            return this;
        }

        public Builder setName(String str) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.t(str);
            return this;
        }

        public Builder setNameBytes(ByteString byteString) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.u(byteString);
            return this;
        }

        public Builder setNumber(int i) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.v(i);
            return this;
        }

        public Builder setOptions(int i, Option.Builder builder) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            Option optionBuild = builder.build();
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.w(i, optionBuild);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        public Builder addOptions(int i, Option option) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.m(i, option);
            return this;
        }

        public Builder setOptions(int i, Option option) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.w(i, option);
            return this;
        }

        public Builder addOptions(Option option) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            int i = EnumValue.NAME_FIELD_NUMBER;
            enumValue.n(option);
            return this;
        }

        public Builder addOptions(int i, Option.Builder builder) {
            copyOnWrite();
            EnumValue enumValue = (EnumValue) this.instance;
            Option optionBuild = builder.build();
            int i2 = EnumValue.NAME_FIELD_NUMBER;
            enumValue.m(i, optionBuild);
            return this;
        }
    }

    public static Builder newBuilder(EnumValue enumValue) {
        return DEFAULT_INSTANCE.createBuilder(enumValue);
    }

    public static EnumValue parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static EnumValue parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static EnumValue parseFrom(ByteString byteString) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static EnumValue parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static EnumValue parseFrom(byte[] bArr) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static EnumValue parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static EnumValue parseFrom(InputStream inputStream) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static EnumValue parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static EnumValue parseFrom(CodedInputStream codedInputStream) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static EnumValue parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (EnumValue) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
