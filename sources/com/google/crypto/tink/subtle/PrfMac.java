package com.google.crypto.tink.subtle;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.AesCmacParameters;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.prf.Prf;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Arrays;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public class PrfMac implements Mac {
    public static final byte[] e = {0};
    public final Prf a;
    public final int b;
    public final byte[] c;
    public final byte[] d;

    private PrfMac(HmacKey hmacKey) {
        this.a = new PrfHmacJce("HMAC" + hmacKey.getParameters().getHashType(), new SecretKeySpec(hmacKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), "HMAC"));
        this.b = hmacKey.getParameters().getCryptographicTagSizeBytes();
        this.c = hmacKey.getOutputPrefix().toByteArray();
        if (hmacKey.getParameters().getVariant().equals(HmacParameters.Variant.LEGACY)) {
            this.d = Arrays.copyOf(e, 1);
        } else {
            this.d = new byte[0];
        }
    }

    public static Mac create(AesCmacKey aesCmacKey) {
        return new PrfMac(aesCmacKey);
    }

    @Override // com.google.crypto.tink.Mac
    public byte[] computeMac(byte[] bArr) {
        byte[] bArr2 = this.d;
        int length = bArr2.length;
        int i = this.b;
        Prf prf = this.a;
        byte[] bArr3 = this.c;
        return length > 0 ? Bytes.concat(bArr3, prf.compute(Bytes.concat(bArr, bArr2), i)) : Bytes.concat(bArr3, prf.compute(bArr, i));
    }

    @Override // com.google.crypto.tink.Mac
    public void verifyMac(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (Bytes.equal(computeMac(bArr2), bArr)) {
            return;
        }
        p5.j("invalid MAC");
    }

    public static Mac create(HmacKey hmacKey) {
        return new PrfMac(hmacKey);
    }

    private PrfMac(AesCmacKey aesCmacKey) {
        this.a = new PrfAesCmac(aesCmacKey.getAesKey().toByteArray(InsecureSecretKeyAccess.get()));
        this.b = aesCmacKey.getParameters().getCryptographicTagSizeBytes();
        this.c = aesCmacKey.getOutputPrefix().toByteArray();
        if (aesCmacKey.getParameters().getVariant().equals(AesCmacParameters.Variant.LEGACY)) {
            this.d = Arrays.copyOf(e, 1);
        } else {
            this.d = new byte[0];
        }
    }

    public PrfMac(Prf prf, int i) throws InvalidAlgorithmParameterException {
        this.a = prf;
        this.b = i;
        this.c = new byte[0];
        this.d = new byte[0];
        if (i >= 10) {
            prf.compute(new byte[0], i);
            return;
        }
        throw new InvalidAlgorithmParameterException("tag size too small, need at least 10 bytes");
    }
}
