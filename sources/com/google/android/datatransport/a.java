package com.google.android.datatransport;

import defpackage.id;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends EventContext.Builder {
    public String a;
    public byte[] b;
    public byte[] c;

    @Override // com.google.android.datatransport.EventContext.Builder
    public final EventContext build() {
        return new id(this.a, this.b, this.c);
    }

    @Override // com.google.android.datatransport.EventContext.Builder
    public final EventContext.Builder setExperimentIdsClear(byte[] bArr) {
        this.b = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.EventContext.Builder
    public final EventContext.Builder setExperimentIdsEncrypted(byte[] bArr) {
        this.c = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.EventContext.Builder
    public final EventContext.Builder setPseudonymousId(String str) {
        this.a = str;
        return this;
    }
}
