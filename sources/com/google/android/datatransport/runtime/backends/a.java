package com.google.android.datatransport.runtime.backends;

import defpackage.cs;
import defpackage.ed;
import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends BackendRequest.Builder {
    public Iterable a;
    public byte[] b;

    @Override // com.google.android.datatransport.runtime.backends.BackendRequest.Builder
    public final BackendRequest build() {
        String str = this.a == null ? " events" : "";
        if (str.isEmpty()) {
            return new ed(this.a, this.b);
        }
        my1.k("Missing required properties:".concat(str));
        return null;
    }

    @Override // com.google.android.datatransport.runtime.backends.BackendRequest.Builder
    public final BackendRequest.Builder setEvents(Iterable iterable) {
        if (iterable != null) {
            this.a = iterable;
            return this;
        }
        cs.h("Null events");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.backends.BackendRequest.Builder
    public final BackendRequest.Builder setExtras(byte[] bArr) {
        this.b = bArr;
        return this;
    }
}
