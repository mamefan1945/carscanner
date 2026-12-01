package com.google.crypto.tink.proto;

import com.google.crypto.tink.shaded.protobuf.AbstractMessageLite;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.CodedInputStream;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite;
import com.google.crypto.tink.shaded.protobuf.MessageLite;
import com.google.crypto.tink.shaded.protobuf.Parser;
import defpackage.kq0;
import defpackage.xc1;
import java.io.InputStream;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PrfBasedDeriverKey extends GeneratedMessageLite<PrfBasedDeriverKey, Builder> implements PrfBasedDeriverKeyOrBuilder {
    private static final PrfBasedDeriverKey DEFAULT_INSTANCE;
    public static final int PARAMS_FIELD_NUMBER = 3;
    private static volatile Parser<PrfBasedDeriverKey> PARSER = null;
    public static final int PRF_KEY_FIELD_NUMBER = 2;
    public static final int VERSION_FIELD_NUMBER = 1;
    private int bitField0_;
    private PrfBasedDeriverParams params_;
    private KeyData prfKey_;
    private int version_;

    static {
        PrfBasedDeriverKey prfBasedDeriverKey = new PrfBasedDeriverKey();
        DEFAULT_INSTANCE = prfBasedDeriverKey;
        GeneratedMessageLite.registerDefaultInstance(PrfBasedDeriverKey.class, prfBasedDeriverKey);
    }

    private PrfBasedDeriverKey() {
    }

    public static PrfBasedDeriverKey getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static PrfBasedDeriverKey parseDelimitedFrom(InputStream inputStream) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static PrfBasedDeriverKey parseFrom(ByteBuffer byteBuffer) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<PrfBasedDeriverKey> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = xc1.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new PrfBasedDeriverKey();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0000\u0001\u000b\u0002ဉ\u0000\u0003ဉ\u0001", new Object[]{"bitField0_", "version_", "prfKey_", "params_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<PrfBasedDeriverKey> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (PrfBasedDeriverKey.class) {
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

    public KeyData getPrfKey() {
        KeyData keyData = this.prfKey_;
        return keyData == null ? KeyData.getDefaultInstance() : keyData;
    }

    public int getVersion() {
        return this.version_;
    }

    public boolean hasParams() {
        return (this.bitField0_ & 2) != 0;
    }

    public boolean hasPrfKey() {
        return (this.bitField0_ & 1) != 0;
    }

    public final void l() {
        this.params_ = null;
        this.bitField0_ &= -3;
    }

    public final void m() {
        this.prfKey_ = null;
        this.bitField0_ &= -2;
    }

    public final void n() {
        this.version_ = 0;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder newBuilderForType() {
        return newBuilderForType();
    }

    public final void o(PrfBasedDeriverParams prfBasedDeriverParams) {
        prfBasedDeriverParams.getClass();
        PrfBasedDeriverParams prfBasedDeriverParams2 = this.params_;
        if (prfBasedDeriverParams2 == null || prfBasedDeriverParams2 == PrfBasedDeriverParams.getDefaultInstance()) {
            this.params_ = prfBasedDeriverParams;
        } else {
            this.params_ = PrfBasedDeriverParams.newBuilder(this.params_).mergeFrom(prfBasedDeriverParams).buildPartial();
        }
        this.bitField0_ |= 2;
    }

    public final void p(KeyData keyData) {
        keyData.getClass();
        KeyData keyData2 = this.prfKey_;
        if (keyData2 == null || keyData2 == KeyData.getDefaultInstance()) {
            this.prfKey_ = keyData;
        } else {
            this.prfKey_ = KeyData.newBuilder(this.prfKey_).mergeFrom(keyData).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    public final void q(PrfBasedDeriverParams prfBasedDeriverParams) {
        prfBasedDeriverParams.getClass();
        this.params_ = prfBasedDeriverParams;
        this.bitField0_ |= 2;
    }

    public final void r(KeyData keyData) {
        keyData.getClass();
        this.prfKey_ = keyData;
        this.bitField0_ |= 1;
    }

    public final void s(int i) {
        this.version_ = i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder toBuilder() {
        return toBuilder();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<PrfBasedDeriverKey, Builder> implements PrfBasedDeriverKeyOrBuilder {
        private Builder() {
            super(PrfBasedDeriverKey.DEFAULT_INSTANCE);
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
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.l();
            return this;
        }

        public Builder clearPrfKey() {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.m();
            return this;
        }

        public Builder clearVersion() {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.n();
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
            return ((PrfBasedDeriverKey) this.instance).getParams();
        }

        public KeyData getPrfKey() {
            return ((PrfBasedDeriverKey) this.instance).getPrfKey();
        }

        public int getVersion() {
            return ((PrfBasedDeriverKey) this.instance).getVersion();
        }

        public boolean hasParams() {
            return ((PrfBasedDeriverKey) this.instance).hasParams();
        }

        public boolean hasPrfKey() {
            return ((PrfBasedDeriverKey) this.instance).hasPrfKey();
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
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.o(prfBasedDeriverParams);
            return this;
        }

        public Builder mergePrfKey(KeyData keyData) {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.p(keyData);
            return this;
        }

        public Builder setParams(PrfBasedDeriverParams.Builder builder) {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            PrfBasedDeriverParams prfBasedDeriverParamsBuild = builder.build();
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.q(prfBasedDeriverParamsBuild);
            return this;
        }

        public Builder setPrfKey(KeyData.Builder builder) {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            KeyData keyDataBuild = builder.build();
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.r(keyDataBuild);
            return this;
        }

        public Builder setVersion(int i) {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i2 = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.s(i);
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
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.q(prfBasedDeriverParams);
            return this;
        }

        public Builder setPrfKey(KeyData keyData) {
            copyOnWrite();
            PrfBasedDeriverKey prfBasedDeriverKey = (PrfBasedDeriverKey) this.instance;
            int i = PrfBasedDeriverKey.VERSION_FIELD_NUMBER;
            prfBasedDeriverKey.r(keyData);
            return this;
        }
    }

    public static Builder newBuilder(PrfBasedDeriverKey prfBasedDeriverKey) {
        return DEFAULT_INSTANCE.createBuilder(prfBasedDeriverKey);
    }

    public static PrfBasedDeriverKey parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static PrfBasedDeriverKey parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static PrfBasedDeriverKey parseFrom(ByteString byteString) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static PrfBasedDeriverKey parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static PrfBasedDeriverKey parseFrom(byte[] bArr) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static PrfBasedDeriverKey parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static PrfBasedDeriverKey parseFrom(InputStream inputStream) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static PrfBasedDeriverKey parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static PrfBasedDeriverKey parseFrom(CodedInputStream codedInputStream) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static PrfBasedDeriverKey parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (PrfBasedDeriverKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
