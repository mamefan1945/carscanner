package com.bumptech.glide.util.pool;

import defpackage.cy1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class StateVerifier {
    private StateVerifier() {
    }

    public static StateVerifier newInstance() {
        return new cy1();
    }

    public abstract void a(boolean z);

    public abstract void throwIfRecycled();
}
