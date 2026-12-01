package com.google.android.gms.maps;

import defpackage.wl2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends wl2 {
    public final /* synthetic */ GoogleMap.OnInfoWindowCloseListener c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g(GoogleMap.OnInfoWindowCloseListener onInfoWindowCloseListener) {
        super("com.google.android.gms.maps.internal.IOnInfoWindowCloseListener", (byte) 2);
        this.c = onInfoWindowCloseListener;
    }
}
