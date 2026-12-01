package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import defpackage.kq0;
import defpackage.my1;
import defpackage.p5;
import java.nio.BufferUnderflowException;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KmsEnvelopeAead implements Aead {
    public static final byte[] d = new byte[0];
    public static final Set e;
    public final String a;
    public final Parameters b;
    public final Aead c;

    static {
        HashSet hashSet = new HashSet();
        hashSet.add(AeadConfig.AES_GCM_TYPE_URL);
        hashSet.add(AeadConfig.CHACHA20_POLY1305_TYPE_URL);
        hashSet.add(AeadConfig.XCHACHA20_POLY1305_TYPE_URL);
        hashSet.add(AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL);
        hashSet.add(AeadConfig.AES_GCM_SIV_TYPE_URL);
        hashSet.add(AeadConfig.AES_EAX_TYPE_URL);
        e = Collections.unmodifiableSet(hashSet);
    }

    @Deprecated
    public KmsEnvelopeAead(KeyTemplate keyTemplate, Aead aead) {
        if (!isSupportedDekKeyType(keyTemplate.getTypeUrl())) {
            my1.j(keyTemplate.getTypeUrl(), "Unsupported DEK key type: ", ". Only Tink AEAD key types are supported.");
            throw null;
        }
        this.a = keyTemplate.getTypeUrl();
        this.b = TinkProtoParametersFormat.parse(KeyTemplate.newBuilder(keyTemplate).setOutputPrefixType(OutputPrefixType.RAW).build().toByteArray());
        this.c = aead;
    }

    public static Aead create(AeadParameters aeadParameters, Aead aead) throws GeneralSecurityException {
        try {
            return new KmsEnvelopeAead(KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(aeadParameters), ExtensionRegistryLite.getEmptyRegistry()), aead);
        } catch (InvalidProtocolBufferException e2) {
            throw new GeneralSecurityException(e2);
        }
    }

    public static boolean isSupportedDekKeyType(String str) {
        return e.contains(str);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        try {
            ByteBuffer byteBufferWrap = ByteBuffer.wrap(bArr);
            int i = byteBufferWrap.getInt();
            if (i <= 0 || i > 4096 || i > bArr.length - 4) {
                throw new GeneralSecurityException("length of encrypted DEK too large");
            }
            byte[] bArr3 = new byte[i];
            byteBufferWrap.get(bArr3, 0, i);
            byte[] bArr4 = new byte[byteBufferWrap.remaining()];
            byteBufferWrap.get(bArr4, 0, byteBufferWrap.remaining());
            return ((Aead) MutablePrimitiveRegistry.globalInstance().getPrimitive(MutableSerializationRegistry.globalInstance().parseKey(ProtoKeySerialization.create(this.a, ByteString.copyFrom(this.c.decrypt(bArr3, d)), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, null), InsecureSecretKeyAccess.get()), Aead.class)).decrypt(bArr4, bArr2);
        } catch (IndexOutOfBoundsException e2) {
            e = e2;
            kq0.m("invalid ciphertext", e);
            return null;
        } catch (NegativeArraySizeException e3) {
            e = e3;
            kq0.m("invalid ciphertext", e);
            return null;
        } catch (BufferUnderflowException e4) {
            e = e4;
            kq0.m("invalid ciphertext", e);
            return null;
        }
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        Key keyCreateKey = MutableKeyCreationRegistry.globalInstance().createKey(this.b, null);
        byte[] bArrEncrypt = this.c.encrypt(((ProtoKeySerialization) MutableSerializationRegistry.globalInstance().serializeKey(keyCreateKey, ProtoKeySerialization.class, InsecureSecretKeyAccess.get())).getValue().toByteArray(), d);
        if (bArrEncrypt.length <= 4096) {
            byte[] bArrEncrypt2 = ((Aead) MutablePrimitiveRegistry.globalInstance().getPrimitive(keyCreateKey, Aead.class)).encrypt(bArr, bArr2);
            return ByteBuffer.allocate(bArrEncrypt.length + 4 + bArrEncrypt2.length).putInt(bArrEncrypt.length).put(bArrEncrypt).put(bArrEncrypt2).array();
        }
        p5.j("length of encrypted DEK too large");
        return null;
    }
}
