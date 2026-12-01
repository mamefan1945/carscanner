package com.google.crypto.tink.daead;

import com.google.crypto.tink.internal.TinkBugException;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PredefinedDeterministicAeadParameters {
    public static final AesSivParameters AES256_SIV = (AesSivParameters) TinkBugException.exceptionIsBug(new t31((byte) 15));

    private PredefinedDeterministicAeadParameters() {
    }
}
