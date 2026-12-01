package com.google.crypto.tink.proto;

import com.google.crypto.tink.shaded.protobuf.AbstractMessageLite;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.CodedInputStream;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite;
import com.google.crypto.tink.shaded.protobuf.MessageLite;
import com.google.crypto.tink.shaded.protobuf.Parser;
import defpackage.kq0;
import defpackage.ni2;
import java.io.InputStream;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class XAesGcmKey extends GeneratedMessageLite<XAesGcmKey, Builder> implements XAesGcmKeyOrBuilder {
    private static final XAesGcmKey DEFAULT_INSTANCE;
    public static final int KEY_VALUE_FIELD_NUMBER = 3;
    public static final int PARAMS_FIELD_NUMBER = 2;
    private static volatile Parser<XAesGcmKey> PARSER = null;
    public static final int VERSION_FIELD_NUMBER = 1;
    private int bitField0_;
    private ByteString keyValue_ = ByteString.EMPTY;
    private XAesGcmParams params_;
    private int version_;

    static {
        XAesGcmKey xAesGcmKey = new XAesGcmKey();
        DEFAULT_INSTANCE = xAesGcmKey;
        GeneratedMessageLite.registerDefaultInstance(XAesGcmKey.class, xAesGcmKey);
    }

    private XAesGcmKey() {
    }

    public static XAesGcmKey getDefaultInstance() {
        return DEFAULT_INSTANCE;
    }

    public static Builder newBuilder() {
        return DEFAULT_INSTANCE.createBuilder();
    }

    public static XAesGcmKey parseDelimitedFrom(InputStream inputStream) {
        return (XAesGcmKey) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static XAesGcmKey parseFrom(ByteBuffer byteBuffer) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
    }

    public static Parser<XAesGcmKey> parser() {
        return DEFAULT_INSTANCE.getParserForType();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
    public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
        Parser defaultInstanceBasedParser;
        int i = ni2.a[methodToInvoke.ordinal()];
        int i2 = 0;
        switch (i) {
            case 1:
                return new XAesGcmKey();
            case 2:
                return new Builder(i2);
            case 3:
                return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0000\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0000\u0001\u000b\u0002ဉ\u0000\u0003\n", new Object[]{"bitField0_", "version_", "params_", "keyValue_"});
            case 4:
                return DEFAULT_INSTANCE;
            case 5:
                Parser<XAesGcmKey> parser = PARSER;
                if (parser != null) {
                    return parser;
                }
                synchronized (XAesGcmKey.class) {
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

    public ByteString getKeyValue() {
        return this.keyValue_;
    }

    public XAesGcmParams getParams() {
        XAesGcmParams xAesGcmParams = this.params_;
        return xAesGcmParams == null ? XAesGcmParams.getDefaultInstance() : xAesGcmParams;
    }

    public int getVersion() {
        return this.version_;
    }

    public boolean hasParams() {
        return (this.bitField0_ & 1) != 0;
    }

    public final void l() {
        this.keyValue_ = getDefaultInstance().getKeyValue();
    }

    public final void m() {
        this.params_ = null;
        this.bitField0_ &= -2;
    }

    public final void n() {
        this.version_ = 0;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder newBuilderForType() {
        return newBuilderForType();
    }

    public final void o(XAesGcmParams xAesGcmParams) {
        xAesGcmParams.getClass();
        XAesGcmParams xAesGcmParams2 = this.params_;
        if (xAesGcmParams2 == null || xAesGcmParams2 == XAesGcmParams.getDefaultInstance()) {
            this.params_ = xAesGcmParams;
        } else {
            this.params_ = XAesGcmParams.newBuilder(this.params_).mergeFrom(xAesGcmParams).buildPartial();
        }
        this.bitField0_ |= 1;
    }

    public final void p(ByteString byteString) {
        byteString.getClass();
        this.keyValue_ = byteString;
    }

    public final void q(XAesGcmParams xAesGcmParams) {
        xAesGcmParams.getClass();
        this.params_ = xAesGcmParams;
        this.bitField0_ |= 1;
    }

    public final void r(int i) {
        this.version_ = i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite, com.google.crypto.tink.shaded.protobuf.MessageLite
    public /* bridge */ /* synthetic */ MessageLite.Builder toBuilder() {
        return toBuilder();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends GeneratedMessageLite.Builder<XAesGcmKey, Builder> implements XAesGcmKeyOrBuilder {
        private Builder() {
            super(XAesGcmKey.DEFAULT_INSTANCE);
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

        public Builder clearKeyValue() {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.l();
            return this;
        }

        public Builder clearParams() {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.m();
            return this;
        }

        public Builder clearVersion() {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.n();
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

        public ByteString getKeyValue() {
            return ((XAesGcmKey) this.instance).getKeyValue();
        }

        public XAesGcmParams getParams() {
            return ((XAesGcmKey) this.instance).getParams();
        }

        public int getVersion() {
            return ((XAesGcmKey) this.instance).getVersion();
        }

        public boolean hasParams() {
            return ((XAesGcmKey) this.instance).hasParams();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder internalMergeFrom(AbstractMessageLite abstractMessageLite) {
            return super.internalMergeFrom((GeneratedMessageLite) abstractMessageLite);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.AbstractMessageLite.Builder, com.google.crypto.tink.shaded.protobuf.MessageLite.Builder
        public final /* bridge */ /* synthetic */ AbstractMessageLite.Builder mergeFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return super.mergeFrom(codedInputStream, extensionRegistryLite);
        }

        public Builder mergeParams(XAesGcmParams xAesGcmParams) {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.o(xAesGcmParams);
            return this;
        }

        public Builder setKeyValue(ByteString byteString) {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.p(byteString);
            return this;
        }

        public Builder setParams(XAesGcmParams.Builder builder) {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            XAesGcmParams xAesGcmParamsBuild = builder.build();
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.q(xAesGcmParamsBuild);
            return this;
        }

        public Builder setVersion(int i) {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i2 = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.r(i);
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

        public Builder setParams(XAesGcmParams xAesGcmParams) {
            copyOnWrite();
            XAesGcmKey xAesGcmKey = (XAesGcmKey) this.instance;
            int i = XAesGcmKey.VERSION_FIELD_NUMBER;
            xAesGcmKey.q(xAesGcmParams);
            return this;
        }
    }

    public static Builder newBuilder(XAesGcmKey xAesGcmKey) {
        return DEFAULT_INSTANCE.createBuilder(xAesGcmKey);
    }

    public static XAesGcmKey parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static XAesGcmKey parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
    }

    public static XAesGcmKey parseFrom(ByteString byteString) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
    }

    public static XAesGcmKey parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
    }

    public static XAesGcmKey parseFrom(byte[] bArr) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
    }

    public static XAesGcmKey parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
    }

    public static XAesGcmKey parseFrom(InputStream inputStream) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
    }

    public static XAesGcmKey parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
    }

    public static XAesGcmKey parseFrom(CodedInputStream codedInputStream) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
    }

    public static XAesGcmKey parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        return (XAesGcmKey) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
    }
}
