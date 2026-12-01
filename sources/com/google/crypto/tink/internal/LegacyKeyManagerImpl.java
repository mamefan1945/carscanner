package com.google.crypto.tink.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.shaded.protobuf.MessageLite;
import com.google.crypto.tink.shaded.protobuf.Parser;
import defpackage.lr0;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LegacyKeyManagerImpl<P> implements KeyManager<P> {
    public final String a;
    public final Class b;
    public final KeyData.KeyMaterialType c;
    public final Parser d;

    public LegacyKeyManagerImpl(String str, Class cls, KeyData.KeyMaterialType keyMaterialType, Parser parser) {
        this.d = parser;
        this.a = str;
        this.b = cls;
        this.c = keyMaterialType;
    }

    public static <P> KeyManager<P> create(String str, Class<P> cls, KeyData.KeyMaterialType keyMaterialType, Parser<? extends MessageLite> parser) {
        return new LegacyKeyManagerImpl(str, cls, keyMaterialType, parser);
    }

    public static <P> PrivateKeyManager<P> createPrivateKeyManager(String str, Class<P> cls, Parser<? extends MessageLite> parser) {
        return new lr0(str, cls, KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, parser);
    }

    public final boolean doesSupport(String str) {
        return str.equals(getKeyType());
    }

    @Override // com.google.crypto.tink.KeyManager
    public final String getKeyType() {
        return this.a;
    }

    @Override // com.google.crypto.tink.KeyManager
    public P getPrimitive(ByteString byteString) {
        return (P) MutablePrimitiveRegistry.globalInstance().getPrimitive(MutableSerializationRegistry.globalInstance().parseKey(ProtoKeySerialization.create(this.a, byteString, this.c, OutputPrefixType.RAW, null), InsecureSecretKeyAccess.get()), this.b);
    }

    @Override // com.google.crypto.tink.KeyManager
    public final Class<P> getPrimitiveClass() {
        return this.b;
    }

    public int getVersion() {
        return 0;
    }

    @Override // com.google.crypto.tink.KeyManager
    public final MessageLite newKey(ByteString byteString) throws GeneralSecurityException {
        try {
            return (MessageLite) this.d.parseFrom(newKeyData(byteString).getValue(), ExtensionRegistryLite.getEmptyRegistry());
        } catch (InvalidProtocolBufferException unused) {
            p5.j("Unexpectedly failed to parse key");
            return null;
        }
    }

    @Override // com.google.crypto.tink.KeyManager
    public final KeyData newKeyData(ByteString byteString) {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) MutableSerializationRegistry.globalInstance().serializeKey(MutableKeyCreationRegistry.globalInstance().createKey(MutableSerializationRegistry.globalInstance().parseParameters(ProtoParametersSerialization.checkedCreate(KeyTemplate.newBuilder().setTypeUrl(this.a).setValue(byteString).setOutputPrefixType(OutputPrefixType.RAW).build())), null), ProtoKeySerialization.class, InsecureSecretKeyAccess.get());
        return KeyData.newBuilder().setTypeUrl(protoKeySerialization.getTypeUrl()).setValue(protoKeySerialization.getValue()).setKeyMaterialType(protoKeySerialization.getKeyMaterialType()).build();
    }

    @Override // com.google.crypto.tink.KeyManager
    public final MessageLite newKey(MessageLite messageLite) {
        return newKey(messageLite.toByteString());
    }

    public final P getPrimitive(MessageLite messageLite) {
        return getPrimitive(messageLite.toByteString());
    }
}
