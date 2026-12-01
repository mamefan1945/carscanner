package com.google.crypto.tink.proto;

import com.google.crypto.tink.shaded.protobuf.AbstractMessageLite;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.CodedInputStream;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite;
import com.google.crypto.tink.shaded.protobuf.MessageLite;
import com.google.crypto.tink.shaded.protobuf.Parser;
import defpackage.kq0;
import defpackage.yc1;
import java.io.InputStream;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PrfBasedDeriverKeyFormat extends GeneratedMessageLite<PrfBasedDeriverKeyFormat, Builder> implements PrfBasedDeriverKeyFormatOrBuilder {
    private static final PrfBasedDeriverKeyFormat DEFAULT_INSTANCE;
    public static final int PARAMS_FIELD_NUMBER = 2;
    private static volatile Parser<PrfBasedDeriverKeyFormat> PARSER = null;
    public static final int PRF_KEY_TEMPLATE_FIELD_NUMBER = 1;
    private int bitField0_;
    private PrfBasedDeriverParams params_;
    private KeyTemplate prfKeyTemplate_;

    static {
        PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = new PrfBasedDeriverKeyFormat();
        DEFAULT_INSTANCE = prfBasedDeriverKeyFormat;
        GeneratedMessageLite.registerDefaultInstance(PrfBasedDeriverKeyFormat.class, prfBasedDeriverKeyFormat);
    }

    private PrfBasedDeriverKeyFormat() {
    }

    public static PrfBasedDeriverKeyFormat getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static PrfBasedDeriverKeyFormat parseDelimitedFrom(InputStream inputStream) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(ByteBuffer byteBuffer) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<PrfBasedDeriverKeyFormat> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = yc1.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new PrfBasedDeriverKeyFormat();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001ဉ\u0000\u0002ဉ\u0001", new Object[]{"bitField0_", "prfKeyTemplate_", "params_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<PrfBasedDeriverKeyFormat> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (PrfBasedDeriverKeyFormat.class) {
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

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLiteOrBuilder
    public final /* bridge */ /* synthetic */ MessageLite getDefaultInstanceForType() {
        return getDefaultInstanceForType();
    }

    public PrfBasedDeriverParams getParams() {
        PrfBasedDeriverParams prfBasedDeriverParams = this.params_;
        return prfBasedDeriverParams == null ? PrfBasedDeriverParams.getDefaultInstance() : prfBasedDeriverParams;
    }

    public KeyTemplate getPrfKeyTemplate() {
        KeyTemplate keyTemplate = this.prfKeyTemplate_;
        return keyTemplate == null ? KeyTemplate.getDefaultInstance() : keyTemplate;
    }

    public boolean hasParams() {
        return (this.bitField0_ & 2) != 0;
    }

    public boolean hasPrfKeyTemplate() {
        return (this.bitField0_ & 1) != 0;
    }

    public final void l() {
        this.params_ = null;
        this.bitField0_ &= -3;
    }

    public final void m() {
        this.prfKeyTemplate_ = null;
        this.bitField0_ &= -2;
    }

    public final void n(PrfBasedDeriverParams prfBasedDeriverParams) {
        prfBasedDeriverParams.getClass();
        PrfBasedDeriverParams prfBasedDeriverParams2 = this.params_;
        if (prfBasedDeriverParams2 == null || prfBasedDeriverParams2 == PrfBasedDeriverParams.getDefaultInstance()) {
            this.params_ = prfBasedDeriverParams;
        } else {
            this.params_ = PrfBasedDeriverParams.newBuilder(this.params_).mergeFrom(prfBasedDeriverParams).buildPartial();
        }
        this.bitField0_ |= 2;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder newBuilderForType() {
        return newBuilderForType();
    }

    public final void o(KeyTemplate keyTemplate) {
        keyTemplate.getClass();
        KeyTemplate keyTemplate2 = this.prfKeyTemplate_;
        if (keyTemplate2 == null || keyTemplate2 == KeyTemplate.getDefaultInstance()) {
            this.prfKeyTemplate_ = keyTemplate;
        } else {
            this.prfKeyTemplate_ = KeyTemplate.newBuilder(this.prfKeyTemplate_).mergeFrom(keyTemplate).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    public final void p(PrfBasedDeriverParams prfBasedDeriverParams) {
        prfBasedDeriverParams.getClass();
        this.params_ = prfBasedDeriverParams;
        this.bitField0_ |= 2;
    }

    public final void q(KeyTemplate keyTemplate) {
        keyTemplate.getClass();
        this.prfKeyTemplate_ = keyTemplate;
        this.bitField0_ |= 1;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder toBuilder() {
        return toBuilder();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<PrfBasedDeriverKeyFormat, Builder> implements PrfBasedDeriverKeyFormatOrBuilder {
        private Builder() {
            super(PrfBasedDeriverKeyFormat.DEFAULT_INSTANCE);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite build() {
            return build();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite buildPartial() {
            return super.buildPartial();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder
        /* JADX INFO: renamed from: clear */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo69clear() {
            return mo69clear();
        }

        public Builder clearParams() {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.l();
            return this;
        }

        public Builder clearPrfKeyTemplate() {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.m();
            return this;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: clone */
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder mo36clone() {
            return super.mo36clone();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLiteOrBuilder
        public final /* bridge */ /* synthetic */ MessageLite getDefaultInstanceForType() {
            return super.getDefaultInstanceForType();
        }

        public PrfBasedDeriverParams getParams() {
            return ((PrfBasedDeriverKeyFormat) this.instance).getParams();
        }

        public KeyTemplate getPrfKeyTemplate() {
            return ((PrfBasedDeriverKeyFormat) this.instance).getPrfKeyTemplate();
        }

        public boolean hasParams() {
            return ((PrfBasedDeriverKeyFormat) this.instance).hasParams();
        }

        public boolean hasPrfKeyTemplate() {
            return ((PrfBasedDeriverKeyFormat) this.instance).hasPrfKeyTemplate();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder internalMergeFrom(AbstractMessageLite abstractMessageLite) {
            return super.internalMergeFrom((GeneratedMessageLite) abstractMessageLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder mergeFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return super.mergeFrom(codedInputStream, extensionRegistryLite);
        }

        public Builder mergeParams(PrfBasedDeriverParams prfBasedDeriverParams) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.n(prfBasedDeriverParams);
            return this;
        }

        public Builder mergePrfKeyTemplate(KeyTemplate keyTemplate) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.o(keyTemplate);
            return this;
        }

        public Builder setParams(PrfBasedDeriverParams.Builder builder) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            PrfBasedDeriverParams prfBasedDeriverParamsBuild = builder.build();
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.p(prfBasedDeriverParamsBuild);
            return this;
        }

        public Builder setPrfKeyTemplate(KeyTemplate.Builder builder) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            KeyTemplate keyTemplateBuild = builder.build();
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.q(keyTemplateBuild);
            return this;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: clone */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo36clone() {
            return super.mo36clone();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder mo37mergeFrom(byte[] bArr, int i, int i2) {
            return super.mo37mergeFrom(bArr, i, i2);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: clone */
        public final /* bridge */ /* synthetic */ Object mo36clone() {
            return super.mo36clone();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder mo38mergeFrom(byte[] bArr, int i, int i2, ExtensionRegistryLite extensionRegistryLite) {
            return super.mo38mergeFrom(bArr, i, i2, extensionRegistryLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo39mergeFrom(ByteString byteString) {
            return super.mo39mergeFrom(byteString);
        }

        public /* synthetic */ Builder(int i) {
            this();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite.Builder mergeFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return super.mergeFrom(byteString, extensionRegistryLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo40mergeFrom(CodedInputStream codedInputStream) {
            return super.mo40mergeFrom(codedInputStream);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite.Builder mergeFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return super.mergeFrom(codedInputStream, extensionRegistryLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite.Builder mergeFrom(MessageLite messageLite) {
            return super.mergeFrom(messageLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo41mergeFrom(InputStream inputStream) {
            return super.mo41mergeFrom(inputStream);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo42mergeFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return super.mo42mergeFrom(inputStream, extensionRegistryLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ MessageLite.Builder mergeFrom(byte[] bArr) {
            return super.mergeFrom(bArr);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo37mergeFrom(byte[] bArr, int i, int i2) {
            return super.mo37mergeFrom(bArr, i, i2);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo38mergeFrom(byte[] bArr, int i, int i2, ExtensionRegistryLite extensionRegistryLite) {
            return super.mo38mergeFrom(bArr, i, i2, extensionRegistryLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        /* JADX INFO: renamed from: mergeFrom */
        public final /* bridge */ /* synthetic */ MessageLite.Builder mo43mergeFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return super.mo43mergeFrom(bArr, extensionRegistryLite);
        }

        public Builder setParams(PrfBasedDeriverParams prfBasedDeriverParams) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.p(prfBasedDeriverParams);
            return this;
        }

        public Builder setPrfKeyTemplate(KeyTemplate keyTemplate) {
            copyOnWrite();
            PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat = (PrfBasedDeriverKeyFormat) this.instance;
            int i = PrfBasedDeriverKeyFormat.PRF_KEY_TEMPLATE_FIELD_NUMBER;
            prfBasedDeriverKeyFormat.q(keyTemplate);
            return this;
        }
    }

    public static Builder newBuilder(PrfBasedDeriverKeyFormat prfBasedDeriverKeyFormat) {
        return DEFAULT_INSTANCE.createBuilder(prfBasedDeriverKeyFormat);
    }

    public static PrfBasedDeriverKeyFormat parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(ByteString byteString) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(byte[] bArr) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(InputStream inputStream) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(CodedInputStream codedInputStream) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static PrfBasedDeriverKeyFormat parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKeyFormat) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
