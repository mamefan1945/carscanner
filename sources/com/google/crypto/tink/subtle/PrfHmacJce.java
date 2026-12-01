package com.google.crypto.tink.subtle;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.prf.Prf;
import com.google.errorprone.annotations.Immutable;
import defpackage.bd1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.security.Key;
import java.security.NoSuchAlgorithmException;
import java.util.Arrays;
import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class PrfHmacJce implements Prf {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public final bd1 a;
    public final String b;
    public final Key c;
    public final byte d;

    public PrfHmacJce(String str, Key key) throws GeneralSecurityException {
        bd1 bd1Var = new bd1(this);
        this.a = bd1Var;
        if (!FIPS.isCompatible()) {
            p5.j("Can not use HMAC in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        this.b = str;
        this.c = key;
        if (key.getEncoded().length < 16) {
            throw new InvalidAlgorithmParameterException("key size too small, need at least 16 bytes");
        }
        str.getClass();
        switch (str) {
            case "HMACSHA1":
                this.d = (byte) 20;
                break;
            case "HMACSHA224":
                this.d = (byte) 28;
                break;
            case "HMACSHA256":
                this.d = (byte) 32;
                break;
            case "HMACSHA384":
                this.d = (byte) 48;
                break;
            case "HMACSHA512":
                this.d = (byte) 64;
                break;
            default:
                throw new NoSuchAlgorithmException("unknown Hmac algorithm: ".concat(str));
        }
        bd1Var.get();
    }

    public static Prf create(HmacPrfKey hmacPrfKey) {
        return new PrfHmacJce("HMAC" + hmacPrfKey.getParameters().getHashType(), new SecretKeySpec(hmacPrfKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), "HMAC"));
    }

    @Override // com.google.crypto.tink.prf.Prf
    public byte[] compute(byte[] bArr, int i) throws InvalidAlgorithmParameterException {
        if (i > this.d) {
            throw new InvalidAlgorithmParameterException("tag size too big");
        }
        bd1 bd1Var = this.a;
        ((Mac) bd1Var.get()).update(bArr);
        return Arrays.copyOf(((Mac) bd1Var.get()).doFinal(), i);
    }

    public int getMaxOutputLength() {
        return this.d;
    }
}
