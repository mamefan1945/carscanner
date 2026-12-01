package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.ir0;
import defpackage.my1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyFullHybridEncrypt implements HybridEncrypt {
    public final HybridEncrypt a;
    public final byte[] b;

    public LegacyFullHybridEncrypt(HybridEncrypt hybridEncrypt, byte[] bArr) {
        this.a = hybridEncrypt;
        this.b = bArr;
    }

    public static HybridEncrypt create(LegacyProtoKey legacyProtoKey) throws GeneralSecurityException {
        byte[] byteArray;
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        HybridEncrypt hybridEncrypt = (HybridEncrypt) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), HybridEncrypt.class).getPrimitive(serialization.getValue());
        OutputPrefixType outputPrefixType = serialization.getOutputPrefixType();
        int i = ir0.a[outputPrefixType.ordinal()];
        if (i == 1) {
            byteArray = OutputPrefixUtil.EMPTY_PREFIX.toByteArray();
        } else if (i == 2 || i == 3) {
            byteArray = OutputPrefixUtil.getLegacyOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        } else {
            if (i != 4) {
                my1.i(outputPrefixType, "unknown output prefix type ");
                return null;
            }
            byteArray = OutputPrefixUtil.getTinkOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        }
        return new LegacyFullHybridEncrypt(hybridEncrypt, byteArray);
    }

    @Override // com.google.crypto.tink.HybridEncrypt
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        HybridEncrypt hybridEncrypt = this.a;
        return length == 0 ? hybridEncrypt.encrypt(bArr, bArr2) : Bytes.concat(bArr3, hybridEncrypt.encrypt(bArr, bArr2));
    }
}
