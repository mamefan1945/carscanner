package com.google.crypto.tink.daead.internal;

import com.google.crypto.tink.DeterministicAead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import defpackage.gr0;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LegacyFullDeterministicAead implements DeterministicAead {
    public final DeterministicAead a;
    public final OutputPrefixType b;
    public final byte[] c;

    public LegacyFullDeterministicAead(DeterministicAead deterministicAead, OutputPrefixType outputPrefixType, byte[] bArr) {
        this.a = deterministicAead;
        this.b = outputPrefixType;
        this.c = bArr;
    }

    public static DeterministicAead create(LegacyProtoKey legacyProtoKey) throws GeneralSecurityException {
        byte[] byteArray;
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        DeterministicAead deterministicAead = (DeterministicAead) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), DeterministicAead.class).getPrimitive(serialization.getValue());
        OutputPrefixType outputPrefixType = serialization.getOutputPrefixType();
        int i = gr0.a[outputPrefixType.ordinal()];
        if (i == 1) {
            byteArray = OutputPrefixUtil.EMPTY_PREFIX.toByteArray();
        } else if (i == 2 || i == 3) {
            byteArray = OutputPrefixUtil.getLegacyOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        } else {
            if (i != 4) {
                throw new GeneralSecurityException("unknown output prefix type " + outputPrefixType.getNumber());
            }
            byteArray = OutputPrefixUtil.getTinkOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        }
        return new LegacyFullDeterministicAead(deterministicAead, outputPrefixType, byteArray);
    }

    @Override // com.google.crypto.tink.DeterministicAead
    public byte[] decryptDeterministically(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        OutputPrefixType outputPrefixType = this.b;
        OutputPrefixType outputPrefixType2 = OutputPrefixType.RAW;
        DeterministicAead deterministicAead = this.a;
        if (outputPrefixType == outputPrefixType2) {
            return deterministicAead.decryptDeterministically(bArr, bArr2);
        }
        if (Util.isPrefix(this.c, bArr)) {
            return deterministicAead.decryptDeterministically(Arrays.copyOfRange(bArr, 5, bArr.length), bArr2);
        }
        p5.j("wrong prefix");
        return null;
    }

    @Override // com.google.crypto.tink.DeterministicAead
    public byte[] encryptDeterministically(byte[] bArr, byte[] bArr2) {
        OutputPrefixType outputPrefixType = this.b;
        OutputPrefixType outputPrefixType2 = OutputPrefixType.RAW;
        DeterministicAead deterministicAead = this.a;
        return outputPrefixType == outputPrefixType2 ? deterministicAead.encryptDeterministically(bArr, bArr2) : Bytes.concat(this.c, deterministicAead.encryptDeterministically(bArr, bArr2));
    }
}
