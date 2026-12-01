package com.google.crypto.tink.prf;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import java.security.GeneralSecurityException;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class AesCmacPrfKey extends PrfKey {
    public final AesCmacPrfParameters a;
    public final SecretBytes b;

    public AesCmacPrfKey(AesCmacPrfParameters aesCmacPrfParameters, SecretBytes secretBytes) {
        this.a = aesCmacPrfParameters;
        this.b = secretBytes;
    }

    public static AesCmacPrfKey create(AesCmacPrfParameters aesCmacPrfParameters, SecretBytes secretBytes) throws GeneralSecurityException {
        if (aesCmacPrfParameters.getKeySizeBytes() == secretBytes.size()) {
            return new AesCmacPrfKey(aesCmacPrfParameters, secretBytes);
        }
        p5.j("Key size mismatch");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof AesCmacPrfKey)) {
            return false;
        }
        AesCmacPrfKey aesCmacPrfKey = (AesCmacPrfKey) key;
        return aesCmacPrfKey.a.equals(this.a) && aesCmacPrfKey.b.equalsSecretBytes(this.b);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return null;
    }

    public SecretBytes getKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.prf.PrfKey, com.google.crypto.tink.Key
    public AesCmacPrfParameters getParameters() {
        return this.a;
    }
}
