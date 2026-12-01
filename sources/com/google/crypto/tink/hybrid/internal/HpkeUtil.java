package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.internal.Util;
import defpackage.aj0;
import defpackage.jj1;
import defpackage.p11;
import defpackage.p5;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeUtil {
    public static final byte[] a;
    public static final byte[] b;
    public static final byte[] c;
    public static final byte[] BASE_MODE = intToByteArray(1, 0);
    public static final byte[] AUTH_MODE = intToByteArray(1, 2);
    public static final byte[] X25519_HKDF_SHA256_KEM_ID = intToByteArray(2, 32);
    public static final byte[] P256_HKDF_SHA256_KEM_ID = intToByteArray(2, 16);
    public static final byte[] P384_HKDF_SHA384_KEM_ID = intToByteArray(2, 17);
    public static final byte[] P521_HKDF_SHA512_KEM_ID = intToByteArray(2, 18);
    public static final byte[] HKDF_SHA256_KDF_ID = intToByteArray(2, 1);
    public static final byte[] HKDF_SHA384_KDF_ID = intToByteArray(2, 2);
    public static final byte[] HKDF_SHA512_KDF_ID = intToByteArray(2, 3);
    public static final byte[] AES_128_GCM_AEAD_ID = intToByteArray(2, 1);
    public static final byte[] AES_256_GCM_AEAD_ID = intToByteArray(2, 2);
    public static final byte[] CHACHA20_POLY1305_AEAD_ID = intToByteArray(2, 3);
    public static final byte[] EMPTY_SALT = new byte[0];

    static {
        Charset charset = Util.UTF_8;
        a = "KEM".getBytes(charset);
        b = "HPKE".getBytes(charset);
        c = "HPKE-v1".getBytes(charset);
    }

    private HpkeUtil() {
    }

    public static int a(aj0 aj0Var) throws GeneralSecurityException {
        if (aj0Var == aj0.DHKEM_X25519_HKDF_SHA256 || aj0Var == aj0.DHKEM_P256_HKDF_SHA256) {
            return 32;
        }
        if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            return 48;
        }
        if (aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            return 66;
        }
        p5.j("Unrecognized HPKE KEM identifier");
        return 0;
    }

    public static byte[] intToByteArray(int i, int i2) {
        if (i > 4 || i < 0) {
            jj1.h("capacity must be between 0 and 4");
            return null;
        }
        if (i2 < 0 || (i < 4 && i2 >= (1 << (i * 8)))) {
            jj1.h("value too large");
            return null;
        }
        byte[] bArr = new byte[i];
        for (int i3 = 0; i3 < i; i3++) {
            bArr[i3] = (byte) ((i2 >> (((i - i3) - 1) * 8)) & p11.ACTION_MASK);
        }
        return bArr;
    }
}
