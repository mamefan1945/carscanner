package com.google.crypto.tink.mac.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import defpackage.jr0;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyFullMac implements Mac {
    public static final byte[] d = {0};
    public final Mac a;
    public final OutputPrefixType b;
    public final byte[] c;

    public LegacyFullMac(Mac mac, OutputPrefixType outputPrefixType, byte[] bArr) {
        this.a = mac;
        this.b = outputPrefixType;
        this.c = bArr;
    }

    public static Mac create(LegacyProtoKey legacyProtoKey) throws GeneralSecurityException {
        byte[] byteArray;
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        Mac mac = (Mac) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), Mac.class).getPrimitive(serialization.getValue());
        OutputPrefixType outputPrefixType = serialization.getOutputPrefixType();
        int i = jr0.a[outputPrefixType.ordinal()];
        if (i == 1) {
            byteArray = OutputPrefixUtil.EMPTY_PREFIX.toByteArray();
        } else if (i == 2 || i == 3) {
            byteArray = OutputPrefixUtil.getLegacyOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        } else {
            if (i != 4) {
                p5.j("unknown output prefix type");
                return null;
            }
            byteArray = OutputPrefixUtil.getTinkOutputPrefix(legacyProtoKey.getIdRequirementOrNull().intValue()).toByteArray();
        }
        return new LegacyFullMac(mac, outputPrefixType, byteArray);
    }

    @Override // com.google.crypto.tink.Mac
    public byte[] computeMac(byte[] bArr) throws GeneralSecurityException {
        if (this.b.equals(OutputPrefixType.LEGACY)) {
            bArr = Bytes.concat(bArr, d);
        }
        return Bytes.concat(this.c, this.a.computeMac(bArr));
    }

    @Override // com.google.crypto.tink.Mac
    public void verifyMac(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr.length < 10) {
            p5.j("tag too short");
            return;
        }
        OutputPrefixType outputPrefixType = OutputPrefixType.LEGACY;
        OutputPrefixType outputPrefixType2 = this.b;
        if (outputPrefixType2.equals(outputPrefixType)) {
            bArr2 = Bytes.concat(bArr2, d);
        }
        byte[] bArr3 = new byte[0];
        if (!outputPrefixType2.equals(OutputPrefixType.RAW)) {
            byte[] bArrCopyOf = Arrays.copyOf(bArr, 5);
            bArr = Arrays.copyOfRange(bArr, 5, bArr.length);
            bArr3 = bArrCopyOf;
        }
        if (Arrays.equals(this.c, bArr3)) {
            this.a.verifyMac(bArr, bArr2);
        } else {
            p5.j("wrong prefix");
        }
    }
}
