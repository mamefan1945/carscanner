package com.google.crypto.tink.keyderivation.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.MutableKeyDerivationRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationKey;
import com.google.crypto.tink.subtle.prf.StreamingPrf;
import com.google.errorprone.annotations.Immutable;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class PrfBasedKeyDeriver implements KeyDeriver {
    public final StreamingPrf a;
    public final PrfBasedKeyDerivationKey b;

    public PrfBasedKeyDeriver(StreamingPrf streamingPrf, PrfBasedKeyDerivationKey prfBasedKeyDerivationKey) {
        this.a = streamingPrf;
        this.b = prfBasedKeyDerivationKey;
    }

    public static KeyDeriver create(PrfBasedKeyDerivationKey prfBasedKeyDerivationKey) {
        PrfBasedKeyDeriver prfBasedKeyDeriver = new PrfBasedKeyDeriver((StreamingPrf) MutablePrimitiveRegistry.globalInstance().getPrimitive(prfBasedKeyDerivationKey.getPrfKey(), StreamingPrf.class), prfBasedKeyDerivationKey);
        prfBasedKeyDeriver.deriveKey(new byte[]{1});
        return prfBasedKeyDeriver;
    }

    public Key deriveKey(byte[] bArr) {
        InputStream inputStreamComputePrf = this.a.computePrf(bArr);
        MutableKeyDerivationRegistry mutableKeyDerivationRegistryGlobalInstance = MutableKeyDerivationRegistry.globalInstance();
        PrfBasedKeyDerivationKey prfBasedKeyDerivationKey = this.b;
        return mutableKeyDerivationRegistryGlobalInstance.createKeyFromRandomness(prfBasedKeyDerivationKey.getParameters().getDerivedKeyParameters(), inputStreamComputePrf, prfBasedKeyDerivationKey.getIdRequirementOrNull(), InsecureSecretKeyAccess.get());
    }
}
