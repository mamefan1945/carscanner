package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.hybrid.HpkePrivateKey;
import com.google.crypto.tink.util.Bytes;
import defpackage.aj0;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeKemKeyFactory {
    private HpkeKemKeyFactory() {
    }

    public static HpkeKemPrivateKey createPrivate(HpkePrivateKey hpkePrivateKey) throws GeneralSecurityException {
        aj0 aj0Var = hpkePrivateKey.a.getParameters().a;
        if (aj0Var == aj0.DHKEM_X25519_HKDF_SHA256 || aj0Var == aj0.DHKEM_P256_HKDF_SHA256 || aj0Var == aj0.DHKEM_P384_HKDF_SHA384 || aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            return new HpkeKemPrivateKey(Bytes.copyFrom(hpkePrivateKey.getPrivateKeyBytes().toByteArray(InsecureSecretKeyAccess.get())), hpkePrivateKey.getPublicKey().getPublicKeyBytes());
        }
        p5.j("Unrecognized HPKE KEM identifier");
        return null;
    }
}
