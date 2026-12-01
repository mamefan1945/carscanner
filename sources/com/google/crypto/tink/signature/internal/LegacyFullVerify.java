package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.kr0;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyFullVerify implements PublicKeyVerify {
    public final PublicKeyVerify a;
    public final byte[] b;
    public final byte[] c;

    public LegacyFullVerify(PublicKeyVerify publicKeyVerify, byte[] bArr, byte[] bArr2) {
        this.a = publicKeyVerify;
        this.b = bArr;
        this.c = bArr2;
    }

    public static byte[] a(ProtoKeySerialization protoKeySerialization) throws GeneralSecurityException {
        int i = kr0.a[protoKeySerialization.getOutputPrefixType().ordinal()];
        if (i == 1 || i == 2) {
            return OutputPrefixUtil.getLegacyOutputPrefix(protoKeySerialization.getIdRequirementOrNull().intValue()).toByteArray();
        }
        if (i == 3) {
            return OutputPrefixUtil.getTinkOutputPrefix(protoKeySerialization.getIdRequirementOrNull().intValue()).toByteArray();
        }
        if (i == 4) {
            return OutputPrefixUtil.EMPTY_PREFIX.toByteArray();
        }
        p5.j("unknown output prefix type");
        return null;
    }

    public static PublicKeyVerify create(LegacyProtoKey legacyProtoKey) {
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        return new LegacyFullVerify((PublicKeyVerify) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), PublicKeyVerify.class).getPrimitive(serialization.getValue()), a(serialization), serialization.getOutputPrefixType().equals(OutputPrefixType.LEGACY) ? new byte[]{0} : new byte[0]);
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        PublicKeyVerify publicKeyVerify = this.a;
        byte[] bArr4 = this.c;
        if (length == 0 && bArr4.length == 0) {
            publicKeyVerify.verify(bArr, bArr2);
        } else {
            if (!Util.isPrefix(bArr3, bArr)) {
                p5.j("Invalid signature (output prefix mismatch)");
                return;
            }
            if (bArr4.length != 0) {
                bArr2 = Bytes.concat(bArr2, bArr4);
            }
            publicKeyVerify.verify(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        }
    }
}
