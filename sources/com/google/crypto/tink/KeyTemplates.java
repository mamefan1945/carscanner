package com.google.crypto.tink;

import com.google.crypto.tink.internal.MutableParametersRegistry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KeyTemplates {
    private KeyTemplates() {
    }

    public static KeyTemplate get(String str) {
        return KeyTemplate.createFrom(MutableParametersRegistry.globalInstance().get(str));
    }
}
