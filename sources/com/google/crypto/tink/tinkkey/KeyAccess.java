package com.google.crypto.tink.tinkkey;

import com.google.errorprone.annotations.Immutable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class KeyAccess {
    public final boolean a;

    public KeyAccess(boolean z) {
        this.a = z;
    }

    public static KeyAccess publicAccess() {
        return new KeyAccess(false);
    }

    public boolean canAccessSecret() {
        return this.a;
    }
}
