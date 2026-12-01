package com.google.crypto.tink.subtle.prf;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.prf.HkdfPrfKey;
import com.google.crypto.tink.prf.HkdfPrfParameters;
import com.google.crypto.tink.subtle.Enums;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.ci0;
import defpackage.di0;
import defpackage.gi0;
import java.io.InputStream;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public class HkdfStreamingPrf implements StreamingPrf {
    public static final EnumTypeProtoConverter d = EnumTypeProtoConverter.builder().add(Enums.HashType.SHA1, HkdfPrfParameters.HashType.SHA1).add(Enums.HashType.SHA224, HkdfPrfParameters.HashType.SHA224).add(Enums.HashType.SHA256, HkdfPrfParameters.HashType.SHA256).add(Enums.HashType.SHA384, HkdfPrfParameters.HashType.SHA384).add(Enums.HashType.SHA512, HkdfPrfParameters.HashType.SHA512).build();
    public final Enums.HashType a;
    public final byte[] b;
    public final byte[] c;

    public HkdfStreamingPrf(Enums.HashType hashType, byte[] bArr, byte[] bArr2) {
        this.a = hashType;
        this.b = Arrays.copyOf(bArr, bArr.length);
        this.c = Arrays.copyOf(bArr2, bArr2.length);
    }

    public static String a(Enums.HashType hashType) throws GeneralSecurityException {
        int i = ci0.a[hashType.ordinal()];
        if (i == 1) {
            return "HmacSha1";
        }
        if (i == 2) {
            return "HmacSha256";
        }
        if (i == 3) {
            return "HmacSha384";
        }
        if (i == 4) {
            return "HmacSha512";
        }
        gi0.h(hashType, "No getJavaxHmacName for given hash ", " known");
        return null;
    }

    public static StreamingPrf create(HkdfPrfKey hkdfPrfKey) {
        Bytes salt = hkdfPrfKey.getParameters().getSalt();
        return new HkdfStreamingPrf((Enums.HashType) d.toProtoEnum(hkdfPrfKey.getParameters().getHashType()), hkdfPrfKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), salt == null ? new byte[0] : salt.toByteArray());
    }

    @Override // com.google.crypto.tink.subtle.prf.StreamingPrf
    public InputStream computePrf(byte[] bArr) {
        return new di0(this, bArr);
    }
}
