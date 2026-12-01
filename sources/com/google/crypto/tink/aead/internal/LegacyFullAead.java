package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.subtle.Bytes;
import defpackage.fr0;
import defpackage.jj1;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LegacyFullAead implements Aead {
    public final Aead a;
    public final byte[] b;

    public LegacyFullAead(Aead aead, byte[] bArr) {
        this.a = aead;
        if (bArr.length == 0 || bArr.length == 5) {
            this.b = bArr;
        } else {
            jj1.h("identifier has an invalid length");
            throw null;
        }
    }

    public static Aead create(LegacyProtoKey legacyProtoKey) throws GeneralSecurityException {
        byte[] byteArray;
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        Aead aead = (Aead) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), Aead.class).getPrimitive(serialization.getValue());
        OutputPrefixType outputPrefixType = serialization.getOutputPrefixType();
        int i = fr0.a[outputPrefixType.ordinal()];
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
        return new LegacyFullAead(aead, byteArray);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        Aead aead = this.a;
        if (length == 0) {
            return aead.decrypt(bArr, bArr2);
        }
        if (Util.isPrefix(bArr3, bArr)) {
            return aead.decrypt(Arrays.copyOfRange(bArr, 5, bArr.length), bArr2);
        }
        p5.j("wrong prefix");
        return null;
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        byte[] bArr3 = this.b;
        int length = bArr3.length;
        Aead aead = this.a;
        return length == 0 ? aead.encrypt(bArr, bArr2) : Bytes.concat(bArr3, aead.encrypt(bArr, bArr2));
    }

    public static Aead create(Aead aead, com.google.crypto.tink.util.Bytes bytes) {
        return new LegacyFullAead(aead, bytes.toByteArray());
    }
}
