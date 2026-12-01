package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyFullSign implements PublicKeySign {
    public final PublicKeySign a;
    public final byte[] b;
    public final byte[] c;

    public LegacyFullSign(PublicKeySign publicKeySign, byte[] bArr, byte[] bArr2) {
        this.a = publicKeySign;
        this.b = bArr;
        this.c = bArr2;
    }

    public static PublicKeySign create(LegacyProtoKey legacyProtoKey) {
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        return new LegacyFullSign((PublicKeySign) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), PublicKeySign.class).getPrimitive(serialization.getValue()), LegacyFullVerify.a(serialization), serialization.getOutputPrefixType().equals(OutputPrefixType.LEGACY) ? new byte[]{0} : new byte[0]);
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) {
        byte[] bArr2 = this.c;
        int length = bArr2.length;
        PublicKeySign publicKeySign = this.a;
        byte[] bArrSign = length == 0 ? publicKeySign.sign(bArr) : publicKeySign.sign(Bytes.concat(bArr, bArr2));
        byte[] bArr3 = this.b;
        return bArr3.length == 0 ? bArrSign : Bytes.concat(bArr3, bArrSign);
    }
}
