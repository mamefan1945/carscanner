package com.google.crypto.tink.config.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final enum b extends TinkFipsUtil.AlgorithmFipsCompatibility {
    public b() {
        super("ALGORITHM_REQUIRES_BORINGCRYPTO", 1);
    }

    @Override // com.google.crypto.tink.config.internal.TinkFipsUtil.AlgorithmFipsCompatibility
    public final boolean isCompatible() {
        return !TinkFipsUtil.useOnlyFips() || TinkFipsUtil.fipsModuleAvailable();
    }
}
