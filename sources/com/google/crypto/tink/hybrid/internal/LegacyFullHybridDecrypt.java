package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.HybridDecrypt;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.errorprone.annotations.Immutable;
import defpackage.hr0;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyFullHybridDecrypt implements HybridDecrypt {
    public final HybridDecrypt a;
    public final byte[] b;

    public LegacyFullHybridDecrypt(HybridDecrypt hybridDecrypt, byte[] bArr) {
        this.a = hybridDecrypt;
        this.b = bArr;
    }

    public static HybridDecrypt create(LegacyProtoKey legacyProtoKey) throws GeneralSecurityException {
        byte[] byteArray;
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        HybridDecrypt hybridDecrypt = (HybridDecrypt) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), HybridDecrypt.class).getPrimitive(serialization.getValue());
        OutputPrefixType outputPrefixType = serialization.getOutputPrefixType();
        int i = hr0.a[outputPrefixType.ordinal()];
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
        return new LegacyFullHybridDecrypt(hybridDecrypt, byteArray);
    }

    @Override // com.google.crypto.tink.HybridDecrypt
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        HybridDecrypt hybridDecrypt = this.a;
        if (length == 0) {
            return hybridDecrypt.decrypt(bArr, bArr2);
        }
        if (Util.isPrefix(bArr3, bArr)) {
            return hybridDecrypt.decrypt(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        }
        p5.j("Invalid ciphertext (output prefix mismatch)");
        return null;
    }
}
