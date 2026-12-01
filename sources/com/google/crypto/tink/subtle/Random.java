package com.google.crypto.tink.subtle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Random {
    private Random() {
    }

    public static byte[] randBytes(int i) {
        return com.google.crypto.tink.internal.Random.randBytes(i);
    }

    public static final int randInt(int i) {
        return com.google.crypto.tink.internal.Random.randInt(i);
    }

    public static final int randInt() {
        return com.google.crypto.tink.internal.Random.randInt();
    }
}
