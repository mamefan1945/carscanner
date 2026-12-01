package com.google.crypto.tink.prf;

import defpackage.b2;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacPrfParameters extends PrfParameters {
    public final int a;

    public AesCmacPrfParameters(int i) {
        this.a = i;
    }

    public static AesCmacPrfParameters create(int i) throws InvalidAlgorithmParameterException {
        if (i == 16 || i == 32) {
            return new AesCmacPrfParameters(i);
        }
        throw new InvalidAlgorithmParameterException(String.format("Invalid key size %d; only 128-bit and 256-bit are supported", Integer.valueOf(i * 8)));
    }

    public final boolean equals(Object obj) {
        return (obj instanceof AesCmacPrfParameters) && ((AesCmacPrfParameters) obj).getKeySizeBytes() == getKeySizeBytes();
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return false;
    }

    public final int hashCode() {
        return Objects.hash(AesCmacPrfParameters.class, Integer.valueOf(this.a));
    }

    public final String toString() {
        return b2.r(new StringBuilder("AesCmac PRF Parameters ("), "-byte key)", this.a);
    }
}
