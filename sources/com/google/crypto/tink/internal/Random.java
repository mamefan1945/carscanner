package com.google.crypto.tink.internal;

import defpackage.t4;
import java.security.GeneralSecurityException;
import java.security.SecureRandom;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Random {
    public static final t4 a = new t4(8);

    private Random() {
    }

    public static byte[] randBytes(int i) {
        byte[] bArr = new byte[i];
        ((SecureRandom) a.get()).nextBytes(bArr);
        return bArr;
    }

    public static final int randInt(int i) {
        return ((SecureRandom) a.get()).nextInt(i);
    }

    public static final void validateUsesConscrypt() throws GeneralSecurityException {
        t4 t4Var = a;
        if (ConscryptUtil.isConscryptProvider(((SecureRandom) t4Var.get()).getProvider())) {
            return;
        }
        throw new GeneralSecurityException("Requires GmsCore_OpenSSL, AndroidOpenSSL or Conscrypt to generate randomness, but got " + ((SecureRandom) t4Var.get()).getProvider().getName());
    }

    public static final int randInt() {
        return ((SecureRandom) a.get()).nextInt();
    }
}
